using HRManagement.API.Interfaces;
using HRManagement.API.Models.Notification;
using HRManagement.API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly FirebaseNotificationService _firebaseService;

        public NotificationController(
            INotificationRepository notificationRepository,
            FirebaseNotificationService firebaseService)
        {
            _notificationRepository = notificationRepository;
            _firebaseService = firebaseService;
        }

        [HttpPost("SaveFCMToken")]
        public async Task<IActionResult> SaveFCMToken(
            [FromBody] SaveFCMTokenRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            var response =
                await _notificationRepository.SaveFCMToken(request);

            return Ok(response);
        }

        [HttpPost("TestPushNotification")]
        public async Task<IActionResult> TestPushNotification(
            [FromBody] TestPushNotificationRequest request)
        {
            try
            {
                if (request == null ||
                    string.IsNullOrWhiteSpace(request.FCMToken))
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "FCM token is required."
                    });
                }

                var firebaseResponse =
                    await _firebaseService.SendNotification(
                        request.FCMToken,
                        request.Title,
                        request.Message);

                return Ok(new
                {
                    Status = 1,
                    Message = "Notification sent successfully.",
                    FirebaseResponse = firebaseResponse
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }
    }
}