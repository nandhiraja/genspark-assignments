using NotificationSystem.Models;

    


namespace NotificationSystem.Service
{
    internal class UserService

    {   
        static List<User> UserData =new List<User>();
        public User AddUser()
        {   
            Console.WriteLine("\nWelcome to Account Register Process");
            Console.WriteLine("Please enter your full name: ");
            string userName = Console.ReadLine()??"";
            Console.WriteLine("Please enter your Email Id: ");
            string userEmail = Console.ReadLine()??"";
            Console.WriteLine("Please enter your PhoneNo: ");
            string userPhoneNo = Console.ReadLine()??"";

            User newUser = new User(userName,userEmail,userPhoneNo);
            UserData.Add(newUser);
            Console.WriteLine("\nAccount created Successfully\n\n");
            return newUser;
            
        }

        public User GetUserEmail(string userEmail)
        {
            foreach(var user in UserData)
            {
                if(user.email == userEmail)
                {
                    return user;
                    
                }
            }
            return null;
        }
        public User GetUserPhone(string userPhoneNumber)
        {
            foreach(var user in UserData)
            {
                if(user.phoneNumber == userPhoneNumber)
                {
                    return user;
                    
                }
            }
            return null;
        }


    }
}
