using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartHospital.Controllers
{
    /// <summary>
    /// API Controller for handling user notifications.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        /// <summary>
        /// Retrieves the current user's notifications with pagination.
        /// </summary>
        /// <param name="paginationParams">Optional pagination parameters (page, pageSize, etc.) supplied via query string.</param>
        /// <returns>A paginated list of notifications.</returns>
        [HttpGet]
        public async Task<ActionResult<NotificationDto>> GetUserNotifications([FromQuery] PaginationParams? paginationParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var notifications = await _notificationService.GetUserNotificationsAsync(userId, paginationParams);
            return Ok(notifications);
        }
        /// <summary>
        /// Retrieves the total count of unread notifications for the current user.
        /// </summary>
        /// <returns>The unread notifications count.</returns>
        [HttpGet("unread-count")]
        public async Task<ActionResult> GetUnreadCount()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var count = await _notificationService.GetUnreadCountAsync(userId);
            return Ok(new { UnreadCount = count });
        }
        /// <summary>
        /// Marks a specific notification as read.
        /// </summary>
        /// <param name="id">The ID of the notification.</param>
        /// <returns>Status indicating success or failure.</returns>
        [HttpPut("{id}/read")]
        public async Task<ActionResult> MarkAsRead(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

             await _notificationService.MarkAsReadAsync(id, userId);

            return Ok(new { Message = "Notification marked as read." });
        }

        /// <summary>
        /// Marks all unread notifications for the current user as read.
        /// </summary>
        /// <returns>Status indicating success.</returns>
        [HttpPut("read-all")]
        public async Task<ActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            await _notificationService.MarkAllAsReadAsync(userId);
            return Ok(new { Message = "All notifications marked as read." });
        }
    }
}
