namespace NotificationSystem.Models{
 internal class User
    {
        public  string UserName {get; set;}   = string.Empty;
        public  string Email {get; set;} = string.Empty;
        public  string PhoneNumber {get; set;} = string.Empty;
    
        public User()
        {
            
        }
        public User(string name, string email, string phoneNo)
        {
            this.UserName = name;
            this.Email = email;
            this.PhoneNumber = phoneNo;
        }
    
    }   
}