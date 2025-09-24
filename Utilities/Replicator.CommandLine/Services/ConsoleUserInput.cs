using System.Text;
using Replicator.CommandLine.Contracts;
using Replicator.CommandLine.Dto;

namespace Replicator.CommandLine.Services;

public class ConsoleUserInput : IUserInput
{
    public string GetUsername()
    {
        return Console.ReadLine() ?? string.Empty;
    }

    public PasswordInputResult GetPassword(bool allowReset = false)
    {
        var password = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return new PasswordInputResult { Password = password.ToString(), ResetRequested = false };
            }
            else if (allowReset && key.Key == ConsoleKey.R && (key.Modifiers & ConsoleModifiers.Alt) != 0)
            {
                Console.WriteLine();
                return new PasswordInputResult { ResetRequested = true };
            }
            else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Remove(password.Length - 1, 1);
                Console.Write("\b \b");
            }
            else if (key.Key != ConsoleKey.Backspace && key.KeyChar != '\0')
            {
                password.Append(key.KeyChar);
                Console.Write("*");
            }
        }
    }
}