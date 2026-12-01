using AutoMapper;
using BusinessLayer.Utilities;
using FirebaseAdmin.Messaging;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public class NotificationManager
    {

        public static NotificationDto GetNotifications(string userid, int index)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var result = ctx.Notifications.Where(i => i.UserId == userid).OrderByDescending(o => o.Date)
                     .Skip(10 * index).Take(10);

                var lst = result.ToList().ConvertAll(i => new UserNotification() { Title = i.Title, Message = i.Message, OrderId = i.OrderId.HasValue ? i.OrderId.Value : 0 });
                NotificationDto model = new NotificationDto();
                model.Count = ctx.Notifications.Count(i => !i.Readed.Value && i.UserId == userid);
                model.Notifications = lst;
                return model;
            }

        }

        public static bool ReadNotifications(string userid)
        {
            List<long> notifications = new List<long>();
            using (SFAEntities ctx = new SFAEntities())
            {
                notifications = ctx.Notifications.Where(i => i.Readed.HasValue &&
                i.UserId == userid && !i.Readed.Value).Select(o => o.Id).ToList();
            }

            using (SFAEntities ctx = new SFAEntities())
            {
                foreach (var item in notifications)
                {
                    var obj = ctx.Notifications.Find(item);
                    obj.Readed = true;
                    ctx.SaveChanges();
                }

                return true;
            }





        }



        public static void SendNotificationAsync(Context.DatabBases.Notification notification, List<AspNetUser> users)
        {
            
            FBSendNotificationsAsync(notification, users);
            AddNotificationAsync(notification, users);
             
        }

        public static void SendNotificationAsync(List<Context.DatabBases.Notification> notifications)
        {
            FBSendNotificationsAsync(notifications);
            AddNotificationAsync(notifications);

        }

        public static async Task AddNotificationAsync(List<Context.DatabBases.Notification> notificationList)
        {

            try
            { 
                using (SFAEntities ctx = new SFAEntities())
                {

                    ctx.Notifications.AddRange(notificationList);
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public static async Task AddNotificationAsync(Context.DatabBases.Notification notification, List<AspNetUser> users)
        {

            try
            {
                List<Context.DatabBases.Notification> notificationList = new List<Context.DatabBases.Notification>();
                notification.Readed = false;
                notification.Date = DateTime.Now;
              
                foreach (var user in users)
                {
                    notificationList.Add(new Context.DatabBases.Notification() {
                    Title=notification.Title,
                    Message=notification.Message,
                    TitleAr = notification.TitleAr,
                    MessageAr = notification.MessageAr,
                    BrandId =notification.BrandId,
                    CategoryId=notification.CategoryId,
                    ItemId=notification.ItemId,
                    OrderId = notification.OrderId,
                    Date= notification.Date,
                   
                    Ref=notification.Ref,
                     UserId = user.Id
                    });
                    notification.Date = DateTime.Now;
                }

                using (SFAEntities ctx = new SFAEntities())
                {

                    ctx.Notifications.AddRange(notificationList);
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public static async Task<int> FBSendNotificationsAsync(Context.DatabBases.Notification notification, List<AspNetUser> users)
        {
            try
            {

                FirebaseConfig.Initialize();
                var messageList = new List<Message>();

                Dictionary<string, string> data = new Dictionary<string, string>();
                
                if(!string.IsNullOrEmpty(notification.BrandId))
                     data.Add("brandId", notification.BrandId);

                if (!string.IsNullOrEmpty(notification.CategoryId))
                    data.Add("categoryId", notification.CategoryId);

                if (!string.IsNullOrEmpty(notification.ItemId))
                    data.Add("itemId", notification.ItemId);

                if (notification.OrderId>0)
                    data.Add("orderId", notification.OrderId.ToString());

                FirebaseAdmin.Messaging.Notification fbnotification;
                //    = new FirebaseAdmin.Messaging.Notification()
                //{
                //    Title = notification.Title,
                //    Body = notification.Message
                //};

                foreach (AspNetUser user in users)
                {
                    fbnotification = new FirebaseAdmin.Messaging.Notification();
                    fbnotification.Title = notification.Title;
                       fbnotification.Body = notification.Message;
                    if (!string.IsNullOrEmpty(user.FCMToken))
                    {

                        messageList.Add(new Message
                        {
                            Data = data,
                            Notification = fbnotification,
                            Token = user.FCMToken
                        });
                    }
                }
                // Send the message
                var response = await FirebaseMessaging.DefaultInstance.SendEachAsync(messageList);
                return response.SuccessCount;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public static async Task<int> FBSendNotificationsAsync(List<Context.DatabBases.Notification> notifications)
        {
            try
            {

                FirebaseConfig.Initialize();
                var messageList = new List<Message>();
 
                
                         //    = new FirebaseAdmin.Messaging.Notification()
                //{
                //    Title = notification.Title,
                //    Body = notification.Message
                //};

                foreach (var notification in notifications)
                {
                    Dictionary<string, string> data = new Dictionary<string, string>();

                    if (!string.IsNullOrEmpty(notification.BrandId))
                        data.Add("brandId", notification.BrandId);

                    if (!string.IsNullOrEmpty(notification.CategoryId))
                        data.Add("categoryId", notification.CategoryId);

                    if (!string.IsNullOrEmpty(notification.ItemId))
                        data.Add("itemId", notification.ItemId);

                    if (notification.OrderId > 0)
                        data.Add("orderId", notification.OrderId.ToString());

                    FirebaseAdmin.Messaging.Notification fbnotification;

                    fbnotification = new FirebaseAdmin.Messaging.Notification();
                    fbnotification.Title = notification.Title;
                    fbnotification.Body = notification.Message;

                    AspNetUser user = getUser(notification.UserId);

                    if (!string.IsNullOrEmpty(user.FCMToken))
                    {

                        messageList.Add(new Message
                        {
                            Data = data,
                            Notification = fbnotification,
                            Token = user.FCMToken
                        });
                    }
                }
                // Send the message
                var response = await FirebaseMessaging.DefaultInstance.SendEachAsync(messageList);
                return response.SuccessCount;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private static AspNetUser getUser(string userId)
        {
            using (SFAEntities db = new SFAEntities()) 
            {
              return  db.AspNetUsers.Find(userId);
            }
        }

        private Task SendEmailAsync(string email, string subject, string message)
        {
            // Use an email sending service like SendGrid, SMTP, etc.
            // Example with SMTP
            var smtpClient = new SmtpClient("smtp.example.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("username", "password"),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("from@example.com"),
                Subject = subject,
                Body = message,
                IsBodyHtml = true,
            };
            mailMessage.To.Add(email);

            return smtpClient.SendMailAsync(mailMessage);
        }

        public static async Task sendSMSAsync(string mobile, string message)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Format("https://smsmisr.com/api/webapi/?Username=HGwvhsJB&password=KpNPm4TGxf&language=1&sender=EtisalStore&Mobile={0}&message={1}", mobile, message);
            HttpResponseMessage response = await client.PostAsync(requestUri, null);
            if (!response.IsSuccessStatusCode)
                throw new Exception(response.StatusCode.ToString());

        }
    }

}
