using Grpc.Core;
using UsersService;
using UsersServer.Exceptions;

namespace UsersServer.Sercices;

public class UserServiceImpl : UserService.UserServiceBase
{
    public override Task<UserResponse> CreateUser(CreateUserRequest request, ServerCallContext context)
    {
        if (!request.Email.Contains("@"))
        {
            throw new InvalidEmailException(request.Email);
        }
        if (request.Email == "duplicate@test.com")
        {
            throw new UserAlreadyExistsException(request.Email);
        }

        return Task.FromResult(new UserResponse { Id = 101, Email = request.Email });
    }

    public override Task<DeleteUserResponse> DeleteUser(DeleteUserRequest request, ServerCallContext context)
    {
        if (request.UserId == 404)
        {
            throw new UserNotFoundException(request.UserId);
        }
        if (request.UserId == 777 && !request.IsSuperAdmin)
        {
            throw new DeleteAdminDeniedException();
        }

        return Task.FromResult(new DeleteUserResponse { Message = $"Пользователь {request.UserId} успешно удален." });
    }
}
