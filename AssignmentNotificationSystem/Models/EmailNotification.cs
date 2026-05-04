namespace NotificationSystem.Models
{
    internal class EmailNotification:Notification
    {
        public EmailNotification()
        {
            notificationMethod = NotificationType.Email;
        }
    }
}