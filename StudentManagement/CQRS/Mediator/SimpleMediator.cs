using StudentManagement.CQRS.Interfaces;

namespace StudentManagement.CQRS.Mediator
{
    // A small mediator that resolves handlers from IServiceProvider
    public class SimpleMediator : IMediator
    {
        private readonly IServiceProvider _provider;
        public SimpleMediator(IServiceProvider provider)
        {
            _provider = provider;
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = _provider.GetService(handlerType);
            if (handler == null)
                throw new InvalidOperationException($"Handler for {request.GetType().Name} not registered.");

            var handleMethod = handlerType.GetMethod("Handle")!;
            var task = (Task)handleMethod.Invoke(handler, new object[] { request, cancellationToken })!;
            await task.ConfigureAwait(false);

            // Get Result property from Task<TResponse>
            var resultProperty = task.GetType().GetProperty("Result")!;
            return (TResponse)resultProperty.GetValue(task)!;
        }
    }
}
