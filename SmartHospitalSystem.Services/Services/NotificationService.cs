using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.DTOs;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IRepository<Notification> _notificationRepository;

        public NotificationService(IRepository<Notification> notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        /// <inheritdoc />
        public async Task SendNotificationAsync(string userId, string title, string message, string type, int? relatedId = null, string? relatedType = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                RelatedEntityId = relatedId,
                RelatedEntityType = relatedType
            };

            await _notificationRepository.AddAsync(notification);
            await _notificationRepository.SaveAsync();

        }

        /// <inheritdoc />
        public async Task<PaginationResult<NotificationDto>> GetUserNotificationsAsync(string userId, PaginationParams? paginationParams)
        {
            var notifications = await _notificationRepository
                .GetAllAsync(n => n.UserId == userId && n.IsRead == false,
                    paginationParams: paginationParams,
                    orderBy: A => A.OrderByDescending(a => a.Id)
                );
            var r = notifications.Data
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                RelatedEntityId = n.RelatedEntityId,
                RelatedEntityType = n.RelatedEntityType
            });
                

            return new PaginationResult<NotificationDto>
            {
                TotalCount = notifications.TotalCount,
                PageSize = notifications.PageSize,
                PageNumber = notifications.PageNumber,
                Data = r
            };
        }

        /// <inheritdoc />
        public async Task MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await _notificationRepository
                .GetByIdAsync(n => n.Id == notificationId && n.UserId == userId);

            if (notification == null)
                throw new KeyNotFoundException("Notification not found.");

            notification.IsRead = true;
            await _notificationRepository.SaveAsync();
        }

        /// <inheritdoc />
        public async Task MarkAllAsReadAsync(string userId)
        {
            var unreadNotifications = await _notificationRepository
                .GetAllAsync(n => n.UserId == userId && !n.IsRead);

            if (unreadNotifications.Data.Any())
            {
                foreach (var notification in unreadNotifications.Data)
                {
                    notification.IsRead = true;
                }
                await _notificationRepository.SaveAsync();
            }
        }

        /// <inheritdoc />
        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _notificationRepository.CountAsync(n => n.UserId == userId && !n.IsRead);
                
        }
    }
}
