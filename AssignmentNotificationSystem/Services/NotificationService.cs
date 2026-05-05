using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using NotificationSystem.Interface;
using NotificationSystem.Models;
namespace NotificationSystem.Service
{
    
    internal class EmailNotificationService : INotification
    {   
        public EmailNotificationService()
        {
            
        }
        public Notification SendNotification (string fromEmail , string toEmail , string message)
        {   
            Notification newNotification = new EmailNotification();
            Console.WriteLine("\n======================Email send Successfully============================\n");

            Console.WriteLine($"From: {fromEmail}\nTo: {toEmail} \n----------------------------------------------------------------------\nBody: {message}\n\n______________________________________\nSend Date : {newNotification.SendDate}");
            Console.WriteLine("\n=========================================================================\n");

            return newNotification;
        }

       
    }


    internal class SMSNotificationService :INotification

    {

        public SMSNotificationService()
        {
            
        }
         public Notification SendNotification (string senderPhoneNo , string receiverPhoneNo , string message)
        {
            Notification newNotification = new SMSNotification();
            Console.WriteLine("\n======================SMS send Successfully============================\n");
            Console.WriteLine($"From: {senderPhoneNo}\nTo: {receiverPhoneNo} \n----------------------------------------------------------------------\nSMS Message: \n{message}\n\n______________________________________\nSend Date : {newNotification.SendDate}");
            Console.WriteLine("\n=========================================================================\n");

            return newNotification;
            
        }

    }

}