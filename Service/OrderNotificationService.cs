using Microsoft.AspNetCore.SignalR;
using Service.Contracts;

public class OrderNotificationService : IOrderNotificationService
{
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderNotificationService(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task CreateOrderNotification(string userId, object orderData)
    {
        await _hubContext.Clients.Group($"user_{userId}")
            .SendAsync("Order Has Been Created", orderData);
    }

    public async Task UpdateOrderNotification(string userId, object orderData)
    {
        await _hubContext.Clients.Group($"user_{userId}")
            .SendAsync("Order Updated", orderData);
    }

    public async Task OrderStatusNotification(string userId, string orderId, string newStatus)
    {
        await _hubContext.Clients.Group($"user_{userId}")
            .SendAsync("Order Status Changed", new { orderId, newStatus });
    }

    #region Send to ALL Users
    public async Task NotifyAllUsersOrderCreated(object orderData)
    {
        await _hubContext.Clients.All
            .SendAsync("OrderCreated", orderData);
    }

    public async Task NotifyAllUsersOrderUpdated(object orderData)
    {
        await _hubContext.Clients.All
            .SendAsync("OrderUpdated", orderData);
    }

    public async Task NotifyAllUsersOrderStatusChanged(string orderId, string newStatus)
    {
        await _hubContext.Clients.All
            .SendAsync("OrderStatusChanged", new { orderId, newStatus });
    }

    public async Task NotifyAllUsers(string message)
    {
        await _hubContext.Clients.All
            .SendAsync("Notification", message);
    }
    #endregion
}