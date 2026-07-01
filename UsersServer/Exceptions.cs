using Grpc.Core;

namespace UsersServer.Exceptions;

public abstract class DomainException : Exception
{
    public abstract StatusCode StatusCode { get; }
    protected DomainException(string message) : base(message) { }
}

public class InvalidEmailException : DomainException
{
    public override StatusCode StatusCode => StatusCode.InvalidArgument;
    public InvalidEmailException(string email) : base($"Некорректный формат email: {email}") { }
}

public class UserNotFoundException : DomainException
{
    public override StatusCode StatusCode => StatusCode.NotFound;
    public UserNotFoundException(int userId) : base($"Пользователь с ID {userId} не найден.") { }
}

public class UserAlreadyExistsException : DomainException
{
    public override StatusCode StatusCode => StatusCode.AlreadyExists;
    public UserAlreadyExistsException(string email) : base($"Пользователь с email {email} уже существует.") { }
}

public class DeleteAdminDeniedException : DomainException
{
    public override StatusCode StatusCode => StatusCode.PermissionDenied;
    public DeleteAdminDeniedException() : base("Попытка удалить администратора отклонена. Недостаточно прав (требуется Super Admin).") { }
}
