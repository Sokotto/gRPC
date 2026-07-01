using Grpc.Core;
using Grpc.Core.Interceptors;
using UsersServer.Exceptions;

namespace UsersServer.Interceptors;

public class ErrorHandlingInterceptor : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (DomainException ex)
        {
            var status = new Status(ex.StatusCode, ex.Message);
            throw new RpcException(status);
        }
        catch (Exception ex)
        {
            throw new RpcException(new Status(StatusCode.Internal, "Внутренняя ошибка сервера."));
        }
    }
}