using System;
namespace Entities.NonDbModels
{
    public enum OrderStatus
    {
        Completed,
        Processing,
        InProgress,
        Ready,
        Void,
        Offline
    }

    public enum DisplayOrderStatus
    {
        Processing,
        InProgress,
        Ready,
    }
}

