using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace HRManagement.API.Service
{
    public class FirebaseNotificationService
    {
        public FirebaseNotificationService(
            IConfiguration configuration)
        {
            if (FirebaseApp.DefaultInstance == null)
            {
                var serviceAccountPath =
                    configuration["Firebase:ServiceAccountPath"];

                if (string.IsNullOrWhiteSpace(serviceAccountPath))
                {
                    throw new Exception(
                        "Firebase service account path is not configured.");
                }

                if (!File.Exists(serviceAccountPath))
                {
                    throw new Exception(
                        $"Firebase service account file not found: {serviceAccountPath}");
                }

                FirebaseApp.Create(new AppOptions
                {
                    Credential =
                        GoogleCredential.FromFile(serviceAccountPath)
                });
            }
        }

        public async Task<string> SendNotification(
            string fcmToken,
            string title,
            string message)
        {
            if (string.IsNullOrWhiteSpace(fcmToken))
            {
                throw new Exception("FCM token is required.");
            }

            var firebaseMessage = new Message
            {
                Token = fcmToken,

                Notification = new Notification
                {
                    Title = title,
                    Body = message
                },

                Data = new Dictionary<string, string>
                {
                    ["type"] = "Leave",
                    ["title"] = title,
                    ["message"] = message
                }
            };

            return await FirebaseMessaging
                .DefaultInstance
                .SendAsync(firebaseMessage);
        }
    }
}