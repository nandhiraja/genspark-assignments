using NotificationSystem.Models;

namespace NotificationSystem.Interface{ 

    internal interface INotification
    {
        public Notification SendNotification(string from, string to ,string message);
    }

}