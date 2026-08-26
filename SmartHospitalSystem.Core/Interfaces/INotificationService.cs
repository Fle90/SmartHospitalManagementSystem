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
        /// <param name="userId">The ID of the user receiving the notification.</param>
        /// <param name="title">The title of the notification.</param>
        /// <param name="message">The main content/body of the notification.</param>
        /// <param name="type">The category or type of notification (e.g., Appointment, TestResult).</param>
        /// <param name="relatedId">The ID of the related entity, if any.</param>
        /// <param name="relatedType">The type of the related entity (e.g., Appointment).</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task SendNotificationAsync(string userId, string title, string message, string type, int? relatedId, string? relatedType);


        /// <summary>
        /// Retrieves a paginated list of notifications for a specific user.
        /// </summary>
        /// <param name="userId">The user's ID.</param>
        /// <param name="pageNumber">The page number to retrieve.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A list of notification data transfer objects.</returns>
        Task<PaginationResult<NotificationDto>> GetUserNotificationsAsync(string userId,PaginationParams? paginationParams);

        /// <summary>
        /// Marks a specific notification as read.
        /// </summary>
        /// <param name="notificationId">The ID of the notification to update.</param>
        /// <param name="userId">The ID of the user owning the notification (for security).</param>
        /// <returns>True if successful; otherwise, false.</returns>
        Task MarkAsReadAsync(int notificationId, string userId);

        /// <summary>
        /// Marks all unread notifications for a user as read.
        /// </summary>
        /// <param name="userId">The user's ID.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task MarkAllAsReadAsync(string userId);

        /// <summary>
        /// Gets the total count of unread notifications for a specific user.
        /// </summary>
        /// <param name="userId">The user's ID.</param>
        /// <returns>The number of unread notifications.</returns>
        Task<int> GetUnreadCountAsync(string userId);
    }

}
