using MediatR;
using Replicator.CommandLine.Contracts;
using Replicator.Dtos.Authorization;
using Replicator.Handlers.Authorization.Command.UpdateUserPassword;
using Replicator.Handlers.Authorization.Queries;
using Common.Base.OperationReport;

namespace Replicator.CommandLine.Services;

public class Authentication : IAuthentication
{
    private readonly IMediator _mediator;
    private readonly IUserInput _userInput;
    private readonly IOperationReportHandler _reportHandler;
    private bool _isLoggedIn;
    private string? _loggedInUser;
    private ReplUserDto? _user;

    public Authentication(IMediator mediator, IUserInput userInput, IOperationReportHandler reportHandler)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _userInput = userInput ?? throw new ArgumentNullException(nameof(userInput));
        _reportHandler = reportHandler ?? throw new ArgumentNullException(nameof(reportHandler));
    }

    public async Task<bool> AuthenticateUserAsync()
    {
        if (_isLoggedIn)
        {
            return true;
        }

        _reportHandler.OnInformation("Введите логин:");
        var username = _userInput.GetUsername();
        _reportHandler.OnInformation("Введите пароль:");
        var passwordResult = _userInput.GetPassword(false);
        var password = passwordResult.Password;

        if (password != null)
        {
            var loginQuery = new LoginUserQuery { LogonId = username, Password = password };
            _user = await _mediator.Send(loginQuery);
        }

        _isLoggedIn = !string.IsNullOrEmpty(_user?.Logonid);

        if (!_isLoggedIn)
        {
            _reportHandler.OnError("Неправильные логин или пароль.");
            return false;
        }

        if (_user != null && (!_user.IsRunner || _user.Status != 0))
        {
            _reportHandler.OnError("Нет прав на выполнение этой операции.");
            _isLoggedIn = false;
            return false;
        }

        if (_user is { ChangePasswordOnLogon: true })
        {
            _reportHandler.OnInformation("Необходимо сменить пароль по умолчанию:");
            if (password != null && !await ChangePasswordAsync(password))
            {
                _reportHandler.OnError("Не удалось сменить пароль. Аутентификация не выполнена.");
                _isLoggedIn = false;
                return false;
            }
        }

        _loggedInUser = username;
        return true;
    }

    private async Task<bool> ChangePasswordAsync(string oldPassword)
    {
        while (true)
        {
            _reportHandler.OnInformation("Сообщение: Введите новый пароль");
            var newPasswordResult = _userInput.GetPassword(true);
            if (newPasswordResult.ResetRequested)
            {
                continue;
            }
            var newPassword = newPasswordResult.Password;
            if (newPassword == oldPassword)
            {
                _reportHandler.OnError("Ошибка: Новый пароль не отличается от старого.");
                continue;
            }

            _reportHandler.OnInformation("Сообщение: Повторите новый пароль");
            var confirmPasswordResult = _userInput.GetPassword(true);
            if (confirmPasswordResult.ResetRequested)
            {
                continue;
            }
            var confirmPassword = confirmPasswordResult.Password;
            if (newPassword != confirmPassword)
            {
                _reportHandler.OnError("Ошибка: Пароли не совпадают.");
                continue;
            }

            if (_user != null)
            {
                var updatePasswordCommand = new UpdateUserPasswordCommand
                {
                    Userid = _user.Userid,
                    Password = newPassword ?? throw new InvalidOperationException()
                };
                await _mediator.Send(updatePasswordCommand);
            }

            _reportHandler.OnInformation("Сообщение: Пароль успешно изменен");
            if (_user != null) _user.ChangePasswordOnLogon = false;
            return true;
        }
    }
}