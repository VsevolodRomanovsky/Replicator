using Moq;
using MediatR;
using Replicator.CommandLine.Contracts;
using Replicator.CommandLine.Dto;
using Replicator.CommandLine.Services;
using Replicator.Dtos.Authorization;
using Replicator.Handlers.Authorization.Command.UpdateUserPassword;
using Replicator.Handlers.Authorization.Queries;
using Common.Base.OperationReport;

namespace ReplicatorDatabase.Tests;
//Что тут происходит: Сценарий аутентификации пользователя.
/*
 1. Прежде чем пользователь в первый раз введет новый пароль, должно появиться сообщение «Сообщение: Введите новый пароль». 
 1.1. Пользователь вводит новый пароль. 
 2. Если новый пароль равен старому паролю, отобразится сообщение «Ошибка: Новый пароль не отличается от старого». 
 2.1. Показ интерфейса, шаг 1. Повторная попытка пользователя, шаг 1.1. (и повторять до совпадения) 
 3. Если новый пароль не равен старому, выводится сообщение «Сообщение: Повторите новый пароль». 
 3.1. Пользователь еще раз вводит новый пароль. 
 4. В случае успеха отображается сообщение «Сообщение: Пароль успешно изменен». 
 5. Если не удалось и пароли не равны, отобразится сообщение «Ошибка: Пароли не совпадают». 
 5.1. Шаг отображения интерфейса 3. Пользователь повторяет шаг 3.1. (и повторяется до совпадения) 
 6.Если пользователь вводит Alt+R в любой точке, то происходит сброс к первой точке.
 */
public class AuthenticationTests
{
    //имитирует LoginUserQuery для возврата пользователя с ChangePasswordOnLogon = true и
    //UpdateUserPasswordCommand для имитации успешного обновления пароля.
    private readonly Mock<IMediator> _mockMediator;
    //использует SetupSequence для имитации последовательности пользовательских вводов для GetPassword ,
    //отражая поток ввода начального пароля, нового пароля и подтверждения пароля, включая запросы на сброс   
    private readonly Mock<IUserInput> _mockUserInput;
    //собирает все сообщения (информационные и об ошибках) в список кортежей для проверки точной последовательности и типа отображаемых сообщений.
    private readonly Mock<IOperationReportHandler> _mockReportHandler;
    private readonly Authentication _authentication;
    
    public AuthenticationTests()
    {
        _mockMediator = new Mock<IMediator>();
        _mockUserInput = new Mock<IUserInput>();
        _mockReportHandler = new Mock<IOperationReportHandler>();
        _authentication = new Authentication(_mockMediator.Object, _mockUserInput.Object, _mockReportHandler.Object);
    }
    /*
     Пункт 1 : Проверяет, что «Сообщение: Введите новый пароль» отображается перед вводом пользователем нового пароля.
     Пункт 1.1 : Имитирует ввод пользователем нового пароля («newPass»).
     Пункт 3 : Проверяет, что отображается сообщение «Сообщение: Повторите новый пароль», поскольку новый пароль отличается от старого.
     Пункт 3.1 : Имитирует подтверждение пользователем нового пароля.
     Пункт 4 : Проверяет, что в случае успеха отображается сообщение «Сообщение: Пароль успешно изменено».
     */
    [Fact]
    public async Task AuthenticateUserAsync_SuccessfulPasswordChangeOnFirstAttempt()
    {
        // Arrange
        var username = "testuser";
        var oldPassword = "oldPass";
        var newPassword = "newPass";
        var user = new ReplUserDto { Logonid = username, IsRunner = true, Status = 0, ChangePasswordOnLogon = true, Userid = new Guid("0196ca57-4625-7fa4-b526-defa369368e3") };

        _mockUserInput.Setup(x => x.GetUsername()).Returns(username);
        _mockUserInput.SetupSequence(x => x.GetPassword(It.IsAny<bool>()))
            .Returns(new PasswordInputResult { Password = oldPassword, ResetRequested = false }) // Начальный пароль для входа
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }) // Новый пароль
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }); // Повторение нового пароля

        _mockMediator.Setup(x => x.Send(It.Is<LoginUserQuery>(q => q.LogonId == username && q.Password == oldPassword), default))
            .ReturnsAsync(user);
        _mockMediator.Setup(x => x.Send(It.Is<UpdateUserPasswordCommand>(c => c.Userid == user.Userid && c.Password == newPassword), default))
            .Returns(Task.CompletedTask);

        var messages = new List<(string Type, string Message)>();
        _mockReportHandler.Setup(x => x.OnInformation(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Info", msg)));
        _mockReportHandler.Setup(x => x.OnError(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Error", msg)));

        // Act
        var result = await _authentication.AuthenticateUserAsync();

        // Assert
        Assert.True(result);
        Assert.Equal(new[]
        {
            ("Info", "Введите логин:"),
            ("Info", "Введите пароль:"),
            ("Info", "Необходимо сменить пароль по умолчанию:"),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Повторите новый пароль"),
            ("Info", "Сообщение: Пароль успешно изменен")
        }, messages);
        _mockMediator.Verify(x => x.Send(It.IsAny<LoginUserQuery>(), default), Times.Once());
        _mockMediator.Verify(x => x.Send(It.IsAny<UpdateUserPasswordCommand>(), default), Times.Once());
    }

    /*
        Пункт 1 : Отображает «Сообщение: Введите новый пароль».
        Пункт 1.1 : Пользователь вводит новый пароль, который совпадает со старым паролем(«oldPass»).
        Пункт 2 : Проверяет, что «Ошибка: Новый пароль не отличается от старого». отображается.
        Пункт 2.1 : Возвращается к «Сообщение: Введите новый пароль», пользователь вводит другой пароль(«newPass»), подтверждает его и добивается успеха.
        Пункты 3 и 3.1 : Отображает «Сообщение: Повторите новый пароль» и подтверждает новый пароль.
        Пункт 4 : Отображает «Сообщение: Пароль успешно изменена». 
    */
    [Fact]
    public async Task AuthenticateUserAsync_NewPasswordSameAsOld_ThenCorrected()
    {
        // Arrange
        var username = "testuser";
        var oldPassword = "oldPass";
        var newPassword = "newPass";
        var user = new ReplUserDto { Logonid = username, IsRunner = true, Status = 0, ChangePasswordOnLogon = true, Userid = new Guid("0196ca57-4625-7fa4-b526-defa369368e3") };

        _mockUserInput.Setup(x => x.GetUsername()).Returns(username);
        _mockUserInput.SetupSequence(x => x.GetPassword(It.IsAny<bool>()))
            .Returns(new PasswordInputResult { Password = oldPassword, ResetRequested = false }) // Начальный пароль для входа
            .Returns(new PasswordInputResult { Password = oldPassword, ResetRequested = false }) // Новый пароль не отличается от старого
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }) // Новый пароль отличается от старого
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }); // Подтверждение пароля

        _mockMediator.Setup(x => x.Send(It.Is<LoginUserQuery>(q => q.LogonId == username && q.Password == oldPassword), default))
            .ReturnsAsync(user);
        _mockMediator.Setup(x => x.Send(It.Is<UpdateUserPasswordCommand>(c => c.Userid == user.Userid && c.Password == newPassword), default))
            .Returns(Task.CompletedTask);

        var messages = new List<(string Type, string Message)>();
        _mockReportHandler.Setup(x => x.OnInformation(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Info", msg)));
        _mockReportHandler.Setup(x => x.OnError(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Error", msg)));

        // Act
        var result = await _authentication.AuthenticateUserAsync();

        // Assert
        Assert.True(result);
        Assert.Equal(new[]
        {
            ("Info", "Введите логин:"),
            ("Info", "Введите пароль:"),
            ("Info", "Необходимо сменить пароль по умолчанию:"),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Error", "Ошибка: Новый пароль не отличается от старого."),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Повторите новый пароль"),
            ("Info", "Сообщение: Пароль успешно изменен")
        }, messages);
        _mockMediator.Verify(x => x.Send(It.IsAny<LoginUserQuery>(), default), Times.Once());
        _mockMediator.Verify(x => x.Send(It.IsAny<UpdateUserPasswordCommand>(), default), Times.Once());
    }
    
    /*
        Пункты 1 и 1.1 : Отображается «Сообщение: Введите новый пароль», пользователь вводит «newPass».
        Пункты 3 и 3.1 : Отображается «Сообщение: Повторите новый пароль», пользователь вводит неверный пароль («wrongConfirm»).
        Пункт 5 : Проверяет, что «Ошибка: Пароли не соответствует». отображается.
        Пункт 5.1 : Возвращается к «Сообщение: Введите новый пароль», пользователь повторно вводит «newPass» и подтверждает его правильно.
        Пункт 4 : Отображает «Сообщение: Пароль успешно изменена».
     */
    [Fact]
    public async Task AuthenticateUserAsync_ConfirmationDoesNotMatch_ThenCorrected()
    {
        // Arrange
        var username = "testuser";
        var oldPassword = "oldPass";
        var newPassword = "newPass";
        var wrongConfirm = "wrongConfirm";
        var user = new ReplUserDto { Logonid = username, IsRunner = true, Status = 0, ChangePasswordOnLogon = true, Userid = new Guid("0196ca57-4625-7fa4-b526-defa369368e3") };

        _mockUserInput.Setup(x => x.GetUsername()).Returns(username);
        _mockUserInput.SetupSequence(x => x.GetPassword(It.IsAny<bool>()))
            .Returns(new PasswordInputResult { Password = oldPassword, ResetRequested = false }) // Введите пароль
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }) // Новый пароль
            .Returns(new PasswordInputResult { Password = wrongConfirm, ResetRequested = false }) // Пароли не совпадают.
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }) // Повторите новый пароль
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }); // Пароль успешно изменен

        _mockMediator.Setup(x => x.Send(It.Is<LoginUserQuery>(q => q.LogonId == username && q.Password == oldPassword), default))
            .ReturnsAsync(user);
        _mockMediator.Setup(x => x.Send(It.Is<UpdateUserPasswordCommand>(c => c.Userid == user.Userid && c.Password == newPassword), default))
            .Returns(Task.CompletedTask);

        var messages = new List<(string Type, string Message)>();
        _mockReportHandler.Setup(x => x.OnInformation(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Info", msg)));
        _mockReportHandler.Setup(x => x.OnError(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Error", msg)));

        // Act
        var result = await _authentication.AuthenticateUserAsync();

        // Assert
        Assert.True(result);
        Assert.Equal(new[]
        {
            ("Info", "Введите логин:"),
            ("Info", "Введите пароль:"),
            ("Info", "Необходимо сменить пароль по умолчанию:"),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Повторите новый пароль"),
            ("Error", "Ошибка: Пароли не совпадают."),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Повторите новый пароль"),
            ("Info", "Сообщение: Пароль успешно изменен")
        }, messages);
        _mockMediator.Verify(x => x.Send(It.IsAny<LoginUserQuery>(), default), Times.Once());
        _mockMediator.Verify(x => x.Send(It.IsAny<UpdateUserPasswordCommand>(), default), Times.Once());
    }
    
    /*
        Пункт 1 : Отображает «Сообщение: Введите новый пароль».
        Пункт 6 : Имитирует нажатие пользователем сочетания клавиш Alt+R (ResetRequested = true), сбрасывая процесс.
        Пункты 1 и 1.1 : Возвращаемся к «Сообщение: Введите новый пароль», пользователь вводит «newPass».
        Пункты 3 и 3.1 : Отображается «Сообщение: Повторите новый пароль», пользователь подтверждает «newPass».
        Пункт 4 : Отображает «Сообщение: Пароль успешно изменена».
     */
    [Fact]
    public async Task AuthenticateUserAsync_ResetDuringNewPassword_ThenSuccess()
    {
        // Arrange
        const string username = "testuser";
        const string oldPassword = "oldPass";
        const string newPassword = "newPass";
        var user = new ReplUserDto { Logonid = username, IsRunner = true, Status = 0, ChangePasswordOnLogon = true, Userid = new Guid("0196ca57-4625-7fa4-b526-defa369368e3") };

        _mockUserInput.Setup(x => x.GetUsername()).Returns(username);
        _mockUserInput.SetupSequence(x => x.GetPassword(It.IsAny<bool>()))
            .Returns(new PasswordInputResult { Password = oldPassword, ResetRequested = false }) // Старый пароль (как-бы ошибся)
            .Returns(new PasswordInputResult { Password = null, ResetRequested = true }) // Имииацмя Alt+R
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }) // Введите новый пароль
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }); // Повторите новый пароль

        _mockMediator.Setup(x => x.Send(It.Is<LoginUserQuery>(q => q.LogonId == username && q.Password == oldPassword), default))
            .ReturnsAsync(user);
        _mockMediator.Setup(x => x.Send(It.Is<UpdateUserPasswordCommand>(c => c.Userid == user.Userid && c.Password == newPassword), default))
            .Returns(Task.CompletedTask);

        var messages = new List<(string Type, string Message)>();
        _mockReportHandler.Setup(x => x.OnInformation(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Info", msg)));
        _mockReportHandler.Setup(x => x.OnError(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Error", msg)));

        // Act
        var result = await _authentication.AuthenticateUserAsync();

        // Assert
        Assert.True(result);
        Assert.Equal(new[]
        {
            ("Info", "Введите логин:"),
            ("Info", "Введите пароль:"),
            ("Info", "Необходимо сменить пароль по умолчанию:"),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Повторите новый пароль"),
            ("Info", "Сообщение: Пароль успешно изменен")
        }, messages);
        _mockMediator.Verify(x => x.Send(It.IsAny<LoginUserQuery>(), default), Times.Once());
        _mockMediator.Verify(x => x.Send(It.IsAny<UpdateUserPasswordCommand>(), default), Times.Once());
    }
    
    /*
        Пункты 1 и 1.1 : Отображается «Сообщение: Введите новый пароль», пользователь вводит «newPass».
        Пункт 3 : Отображает «Сообщение: Повторите новый пароль».
        Пункт 6 : Имитирует Alt+R во время подтверждения (ResetRequested = true), сбрасывая процесс.
        Пункты 1 и 1.1 : Возвращаемся к «Сообщение: Введите новый пароль», пользователь вводит «newPass».
        Пункты 3 и 3.1 : Отображается «Сообщение: Повторите новый пароль», пользователь подтверждает «newPass».
        Пункт 4 : Отображает «Сообщение: Пароль успешно изменена».
     */
    [Fact]
    public async Task AuthenticateUserAsync_ResetDuringConfirmation_ThenSuccess()
    {
        // Arrange
        var username = "testuser";
        var oldPassword = "oldPass";
        var newPassword = "newPass";
        var user = new ReplUserDto { Logonid = username, IsRunner = true, Status = 0, ChangePasswordOnLogon = true, Userid = new Guid("0196ca57-4625-7fa4-b526-defa369368e3") };

        _mockUserInput.Setup(x => x.GetUsername()).Returns(username);
        _mockUserInput.SetupSequence(x => x.GetPassword(It.IsAny<bool>()))
            .Returns(new PasswordInputResult { Password = oldPassword, ResetRequested = false })
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }) 
            .Returns(new PasswordInputResult { Password = null, ResetRequested = true }) 
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false }) 
            .Returns(new PasswordInputResult { Password = newPassword, ResetRequested = false });

        _mockMediator.Setup(x => x.Send(It.Is<LoginUserQuery>(q => q.LogonId == username && q.Password == oldPassword), default))
            .ReturnsAsync(user);
        _mockMediator.Setup(x => x.Send(It.Is<UpdateUserPasswordCommand>(c => c.Userid == user.Userid && c.Password == newPassword), default))
            .Returns(Task.CompletedTask);

        var messages = new List<(string Type, string Message)>();
        _mockReportHandler.Setup(x => x.OnInformation(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Info", msg)));
        _mockReportHandler.Setup(x => x.OnError(It.IsAny<string>())).Callback<string>(msg => messages.Add(("Error", msg)));

        // Act
        var result = await _authentication.AuthenticateUserAsync();

        // Assert
        Assert.True(result);
        Assert.Equal(new[]
        {
            ("Info", "Введите логин:"),
            ("Info", "Введите пароль:"),
            ("Info", "Необходимо сменить пароль по умолчанию:"),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Повторите новый пароль"),
            ("Info", "Сообщение: Введите новый пароль"),
            ("Info", "Сообщение: Повторите новый пароль"),
            ("Info", "Сообщение: Пароль успешно изменен")
        }, messages);
        _mockMediator.Verify(x => x.Send(It.IsAny<LoginUserQuery>(), default), Times.Once());
        _mockMediator.Verify(x => x.Send(It.IsAny<UpdateUserPasswordCommand>(), default), Times.Once());
    }
}

