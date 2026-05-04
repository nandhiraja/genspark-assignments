namespace NotificationSystem.Models
{
    public enum NotificationType {
        Email,SMS
    }
    internal class Notification
    {   
        public  string from {get; set;}  = string.Empty;
        public  string to {get; set;} =string.Empty;
        public string message {get; set;} = string.Empty;
        public DateTime sendDate {get;set;}
        public NotificationType notificationMethod; 
        
        public Notification()
        {
            this.sendDate = DateTime.Now;
        }
        public Notification(string from, string to, string message)
        {
            this.from = from;
            this.to =to;
            this.message = message;
            this.sendDate = DateTime.Now;
        }


    }


}