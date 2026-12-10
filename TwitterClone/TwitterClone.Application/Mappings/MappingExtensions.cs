using System.Diagnostics.CodeAnalysis;
using TwitterClone.Application.DTOs;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Mappings
{
    public static class MappingExtensions
    {
        [return: NotNullIfNotNull(nameof(user))]
        public static ResponseUserDto? ToDto(this User? user)
        {
            if (user == null)
                return null;

            var userRoles = user.UserRoles ?? new List<UserRole>();
            var roles = userRoles.Select(ur => ur.Role?.RoleNames ?? "").Where(r => !string.IsNullOrEmpty(r)).ToList();

            var rolePermissions = userRoles.SelectMany(ur => ur.Role?.RolePermissions ?? new List<RolePermission>())
                                           .Select(rp => rp.Permission?.PermissionNames ?? "")
                                           .Where(p => !string.IsNullOrEmpty(p))
                                           .Distinct()
                                           .ToList();

            return new ResponseUserDto
            {
                Id = user.Id,
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                Email = user.Email,
                Gender = user.Gender,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt,
                ModifiedAt = user.ModifiedAt,
                UserName = user.UserName,
                Bio = user.Bio,
                AvatarUrl = user.AvatarUrl,
                Roles = roles,
                Permissions = rolePermissions
            };
        }


        public static ResponseUserDto? ToDto(this CreateUserDto? user)
        {
            if (user == null)
                return null;

            return new ResponseUserDto
            {
                Id = Guid.NewGuid(),
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                Email = user.Email,
                UserName = user.UserName,

            };
        }

        //public static TweetDto ToDto(this Tweet tweet)
        //{
        //    return new TweetDto
        //    {
        //        Id = tweet.Id,
        //        UserId = tweet.UserId,
        //        Content = tweet.Content,
        //        CreatedAt = tweet.CreatedAt,
        //        ModifiedAt = tweet.ModifiedAt
        //    };
        //}

        public static BookmarkDto ToDto(this Bookmark bookmark)
        {
            return new BookmarkDto
            {
                Id = bookmark.Id,
                UserId = bookmark.UserId,
                TweetId = bookmark.TweetId,
                CreatedAt = bookmark.CreatedAt
            };
        }

        public static LikeDto ToDto(this Like like)
        {
            return new LikeDto
            {
                Id = like.Id,
                UserId = like.UserId,
                TweetId = like.TweetId,
                CreatedAt = like.CreatedAt
            };
        }

        public static FollowDto ToDto(this Follow follow)
        {
            return new FollowDto
            {
                Id = follow.Id,
                FollowerId = follow.FollowerId,
                FollowingId = follow.FollowingId,
                CreatedAt = follow.CreatedAt
            };
        }

        public static RetweetDto ToDto(this Retweet retweet)
        {
            return new RetweetDto
            {
                Id = retweet.Id,
                UserId = retweet.UserId,
                TweetId = retweet.TweetId,
                Comment = retweet.Comment,
                CreatedAt = retweet.CreatedAt,
                ModifiedAt = retweet.ModifiedAt
            };
        }

        public static MessageDto ToDto(this Message message)
        {
            return new MessageDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                Content = message.Content,
                SentAt = message.SentAt,
                IsRead = message.IsRead,
                ModifiedAt = message.ModifiedAt
            };
        }

        public static NotificationDto ToDto(this Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                UserId = notification.UserId,
                Type = notification.Type,
                Message = notification.GetMessage(),
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
                ModifiedAt = notification.ModifiedAt
            };
        }

        public static RoleDto ToDto(this Role role)
        {
            return new RoleDto
            {
                Id = role.Id,
                Name = role.RoleNames,
                Permissions = role.RoleNames == RoleNames.SuperAdmin
                    ? PermissionNames.All.ToList()
                    : role.RolePermissions.Select(rp => rp.Permission.PermissionNames).ToList(),
                Assignable = role.RoleNames != RoleNames.SuperAdmin,
            };
        }
    }
}