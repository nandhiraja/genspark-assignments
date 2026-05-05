using System.Data.Common;
using NotificationSystem.Interface;
using NotificationSystem.Models;
using NotificationSystem.Service;

namespace UnderstandingOOPSApp
{
    internal class Program
    {              
        static Dictionary<User,List<Notification>> _dataBase =  new Dictionary<User, List<Notification>>();
        UserService _userService = new UserService();

        public Program()
        {

        }

        public void Run(){
            while(true){
                Console.WriteLine("========================== Welcome ================================");
                Console.WriteLine("\n\n1.Register New Account\n2.Login\n3.Exit");
                string UserInput =  Console.ReadLine()??"";
                if(UserInput == "1")
                {
                    User newUser = _userService.AddUser();
                    _dataBase.Add(newUser,new List<Notification>());
                    
                }
                else if(UserInput =="2")
                {
                    Console.WriteLine("Please enter your Email id: ");
                    string userEmail = Console.ReadLine()??"";
                    if (userEmail != "")
                    {
                        ProcessNotification(userEmail);

                    }
                }
                else if (UserInput == "3")
                {
                    return;
                } 
                else
                {
                    Console.WriteLine("Please enter a Valid Option");
                }


            }

        }



        void ProcessNotification(string userEmail)
        {   
            User? currentUser = _userService.GetUserEmail(userEmail);
            if (currentUser == null)
            {
                Console.WriteLine($"Sorry User Not found... Email : {userEmail}");
                return;
            }
            Console.WriteLine("******************* Notification Mode *******************************");

            Console.WriteLine("\n\nPlease enter notification mode\n1.Email\n2.SMS\n3.Both Email & SMS\n4.Exit");
            string userPreferMode = Console.ReadLine()??"";
            if(userPreferMode == "1")
            {   
                Console.WriteLine($"Email send,\nFrom: {userEmail} \nTo: ");
                User? receiver = _userService.GetUserEmail(Console.ReadLine()??"");
                if (receiver == null)
                {
                    Console.WriteLine($"Receiver Not found... |  Receiver{receiver}");
                    return;    
                }
                Console.WriteLine("Please enter the Message send via Email : ");
                string userMessage = Console.ReadLine()??"";
                INotification emailNotificationService = new EmailNotificationService();

                Notification email = emailNotificationService.SendNotification(currentUser.Email,receiver.Email,userMessage);
                _dataBase[currentUser].Add(email);

            }
           if(userPreferMode == "2")
            {   
                Console.WriteLine($"SMS send,\nFrom: {currentUser.PhoneNumber} \nTo: ");
                User? receiver = _userService.GetUserPhone(Console.ReadLine()??"");
                if (receiver== null)
                {
                    Console.WriteLine($"Receiver Not found... |  Receiver {receiver}");
                    return;    
                }
                Console.WriteLine("Please enter the Message send via SMS : ");
                string userMessage = Console.ReadLine()??"";
                INotification SMSNotificationService = new SMSNotificationService();

                Notification sms = SMSNotificationService.SendNotification(currentUser.PhoneNumber,receiver.PhoneNumber,userMessage);
                
                _dataBase[currentUser].Add(sms);

            }
            else if(userPreferMode =="3")
            {
                
                Console.WriteLine($"Message send,\nFrom: {currentUser.PhoneNumber} & {currentUser.Email} \nTo: Any one Email/PhoneNo ");

                string userInput = Console.ReadLine()??"";
                if (userInput == "")
                {
                    Console.WriteLine("Enter Valid Input...");
                }
                User? receiver;
                if (userInput.Contains("@"))
                {
                   receiver = _userService.GetUserEmail(userInput);

                }
                else
                {
                    receiver = _userService.GetUserPhone(userInput);
                }
                if(receiver == null)
                {
                    Console.WriteLine($"Receiver Not found... |  Receiver {receiver}");
                    return;    
                }

                
                Console.WriteLine("Please enter the Message : ");
                string userMessage = Console.ReadLine()??"";
                INotification SMSNotificationService = new SMSNotificationService();
                INotification emailNotificationService = new EmailNotificationService();

                Notification email = emailNotificationService.SendNotification(currentUser.Email,receiver.Email,userMessage);
                Notification sms = SMSNotificationService.SendNotification(currentUser.PhoneNumber,receiver.PhoneNumber,userMessage);
                
                _dataBase[currentUser].Add(email);
                _dataBase[currentUser].Add(sms);

            }
            else if(userPreferMode =="4")
            {
                return;
            }




        }
        static void Main(string[] args)
        {
            new Program().Run();
        }
    }
}
