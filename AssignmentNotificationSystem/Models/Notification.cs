namespace NotificationSystem.Models
{
    public enum NotificationType {
        Email,SMS
    }
    internal class Notification
    {   
        public  string From {get; set;}  = string.Empty;
        public  string To {get; set;} =string.Empty;
        public string Message {get; set;} = string.Empty;
        public DateTime SendDate {get;set;}
        public NotificationType NotificationMethod {get; set;} 
        
        public Notification()
        {
            this.SendDate = DateTime.Now;
        }
        public Notification(string from, string to, string message)
        {
            this.From = from;
            this.To =to;
            this.Message = message;
            this.SendDate = DateTime.Now;
        }


    }


}