namespace NotificationSystem.Models
{
    internal class SMSNotification : Notification
    {
        public SMSNotification()
        {
            notificationMethod = NotificationType.SMS;
        }    
    }
}