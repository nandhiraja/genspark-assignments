namespace NotificationSystem.Models
{
    internal class EmailNotification:Notification
    {
        public EmailNotification()
        {
            NotificationMethod = NotificationType.Email;
        }
    }
}