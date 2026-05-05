using NotificationSystem.Models;

    


namespace NotificationSystem.Service
{
    internal class UserService

    {   
        static List<User> _userData =new List<User>();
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
            _userData.Add(newUser);
            Console.WriteLine("\nAccount created Successfully\n\n");
            return newUser;

        }

        public User? GetUserEmail(string userEmail)
        {
            foreach(var user in _userData)
            {
                if(user.Email == userEmail)
                {
                    return user;
                    
                }
            }
            return null;
        }
        public User? GetUserPhone(string userPhoneNumber)
        {
            foreach(var user in _userData)
            {
                if(user.PhoneNumber == userPhoneNumber)
                {
                    return user;
                    
                }
            }
            return null;
        }


    }
}
