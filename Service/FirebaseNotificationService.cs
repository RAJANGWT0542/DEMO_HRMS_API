using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace HRManagement.API.Service
{
    public class FirebaseNotificationService
    {
        private readonly bool _isEnabled;

        public FirebaseNotificationService(
            IConfiguration configuration)
        {
            var configuredPath = configuration["Firebase:ServiceAccountPath"];
            var resolvedPath = ResolveServiceAccountPath(configuredPath);

            if (string.IsNullOrWhiteSpace(resolvedPath))
            {
                _isEnabled = false;
                Console.WriteLine("Firebase push notifications are disabled because no valid service account file was configured.");
                return;
            }

            try
            {
                if (FirebaseApp.DefaultInstance == null)
                {
                    FirebaseApp.Create(new AppOptions
                    {
                        Credential = GoogleCredential.FromFile(resolvedPath)
                    });
                }

                _isEnabled = true;
            }
            catch (Exception ex)
            {
                _isEnabled = false;
                Console.WriteLine($"Firebase initialization failed: {ex.Message}");
            }
        }

        private static string? ResolveServiceAccountPath(string? configuredPath)
        {
            if (string.IsNullOrWhiteSpace(configuredPath))
            {
                return null;
            }

            if (Path.IsPathRooted(configuredPath) && File.Exists(configuredPath))
            {
                return configuredPath;
            }

            var validCandidates = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), configuredPath),
                Path.Combine(AppContext.BaseDirectory, configuredPath)
            };

            return validCandidates.FirstOrDefault(File.Exists);
        }

        public async Task<string> SendNotification(
            string fcmToken,
            string title,
            string message)
        {
            if (!_isEnabled)
            {
                throw new InvalidOperationException(
                    "Firebase push notifications are not configured. Add a valid Firebase service account JSON file or disable this feature.");
            }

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