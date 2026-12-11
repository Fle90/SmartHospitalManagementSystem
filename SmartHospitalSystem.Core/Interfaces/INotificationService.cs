using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface INotificationService
    {
        /// <summary>
        /// Sends a new notification to a specific user.
        /// </summary>
        Task SendNotificationAsync(string userId, string title, string message, string type, int? relatedId, string? relatedType);


        /// <summary>
        /// Retrieves a paginated list of notifications for a specific user.
        /// </summary>
        Task<PaginationResult<NotificationDto>> GetUserNotificationsAsync(string userId,PaginationParams? paginationParams);

        /// <summary>
        /// Marks a specific notification as read.
        /// </summary>
        Task MarkAsReadAsync(int notificationId, string userId);

        /// <summary>
        /// Marks all unread notifications for a user as read.
        /// </summary>
        Task MarkAllAsReadAsync(string userId);

        /// <summary>
        /// Gets the total count of unread notifications for a specific user.
        /// </summary>
        Task<int> GetUnreadCountAsync(string userId);
    }

}
