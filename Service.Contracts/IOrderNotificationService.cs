namespace Service.Contracts
{
    public interface IOrderNotificationService
    {
        Task CreateOrderNotification(string userId, object orderData);
        Task UpdateOrderNotification(string userId, object orderData);
        Task OrderStatusNotification(string userId, string orderId, string newStatus);
        Task NotifyAllUsers(string message);
        Task NotifyAllUsersOrderCreated(object orderData);
        Task NotifyAllUsersOrderUpdated(object orderData);
        Task NotifyAllUsersOrderStatusChanged(string orderId, string newStatus);
    
    }
}