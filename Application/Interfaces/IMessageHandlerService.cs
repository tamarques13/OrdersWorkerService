namespace OrdersWorkerService.Application.Interfaces
{
    public interface IMessageHandlerService<in TMessage>
    {
        Task HandleAsync(TMessage message, CancellationToken cancellationToken);
    }
}