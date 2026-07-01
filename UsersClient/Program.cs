using Grpc.Core;
using Grpc.Net.Client;
using UsersService;

namespace UsersClient;

class Program
{
    private static UserService.UserServiceClient _client;

    static async Task Main(string[] args)
    {
        using var channel = GrpcChannel.ForAddress("http://localhost:7152");
        _client = new UserService.UserServiceClient(channel);

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("--- Тестирование gRPC Error Handling --- \n");
        await CallGrpcService(async () => await _client.CreateUserAsync(new CreateUserRequest { Email = "bad_email_zone" }));
        await CallGrpcService(async () => await _client.CreateUserAsync(new CreateUserRequest { Email = "duplicate@test.com" }));
        await CallGrpcService(async () => await _client.DeleteUserAsync(new DeleteUserRequest { UserId = 404, IsSuperAdmin = false }));
        await CallGrpcService(async () => await _client.DeleteUserAsync(new DeleteUserRequest { UserId = 777, IsSuperAdmin = false }));
        await CallGrpcService(async () => {
            var res = await _client.DeleteUserAsync(new DeleteUserRequest { UserId = 777, IsSuperAdmin = true });
            Console.WriteLine($"[УСПЕХ] Ответ сервера: {res.Message}");
        });

        Console.WriteLine("\nТестирование завершено. Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
    private static async Task CallGrpcService(Func<Task> grpcAction)
    {
        try
        {
            await grpcAction();
        }
        catch (RpcException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Ошибка gRPC] Код: {ex.StatusCode}. Описание: {ex.Status.Detail}");
            Console.ResetColor();
            switch (ex.StatusCode)
            {
                case StatusCode.InvalidArgument:
                    Console.WriteLine("Действие: Пожалуйста, проверьте вводимые данные. Желаете ввести email заново? (y/n)");
                    HandleUserChoice(() => Console.WriteLine("-> Перенаправление на форму ввода..."));
                    break;

                case StatusCode.NotFound:
                    Console.WriteLine("Действие: Пользователь не найден. Хотите создать нового пользователя с такими параметрами? (y/n)");
                    HandleUserChoice(() => Console.WriteLine("-> Вызов метода CreateUser()..."));
                    break;

                case StatusCode.AlreadyExists:
                    Console.WriteLine("Действие: Такой пользователь уже зарегистрирован. Восстановить пароль или войти? (y/n)");
                    HandleUserChoice(() => Console.WriteLine("-> Перенаправление на страницу авторизации..."));
                    break;

                case StatusCode.PermissionDenied:
                    Console.WriteLine("Действие: Доступ заблокирован. Запросить повышение прав у супер-администратора? (y/n)");
                    HandleUserChoice(() => Console.WriteLine("-> Отправка запроса прав администраторам..."));
                    break;

                default:
                    Console.WriteLine("Произошла непредвиденная ошибка. Обратитесь в техподдержку.");
                    break;
            }
            Console.WriteLine(new string('-', 50));
        }
    }

    private static void HandleUserChoice(Action confirmedAction)
    {
        var key = Console.ReadKey(intercept: true).Key;
        if (key == ConsoleKey.Y)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            confirmedAction();
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("-> Действие отменено пользователем.");
        }
    }

}
