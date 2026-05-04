namespace NotificationSystem.Models{
 internal class User
    {
        public  string userName {get; set;}   = string.Empty;
        public  string email {get; set;} = string.Empty;
        public  string phoneNumber {get; set;} = string.Empty;
    
        public User()
        {
            
        }
        public User(string name, string email, string phoneNo)
        {
            this.userName = name;
            this.email = email;
            this.phoneNumber = phoneNo;
        }
    
    }   
}