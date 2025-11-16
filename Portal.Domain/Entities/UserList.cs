using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class UserList
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string NameEn { get; private set; }
        public string NameAr { get; private set; }
        public string? DescriptionEn { get; private set; }
        public string? DescriptionAr { get; private set; }
        public bool IsPublic { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // Navigation property for items in this list
        private readonly List<UserListItem> _items = new();
        public IReadOnlyCollection<UserListItem> Items => _items.AsReadOnly();

        private UserList() { }

        public UserList(Guid id, Guid userId, string nameEn, string nameAr,
                       string? descriptionEn = null, string? descriptionAr = null,
                       bool isPublic = false)
        {
            Id = id;
            UserId = userId;
            NameEn = nameEn;
            NameAr = nameAr;
            DescriptionEn = descriptionEn;
            DescriptionAr = descriptionAr;
            IsPublic = isPublic;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateInfo(string nameEn, string nameAr, string? descriptionEn = null,
                              string? descriptionAr = null, bool? isPublic = null)
        {
            NameEn = nameEn;
            NameAr = nameAr;
            DescriptionEn = descriptionEn;
            DescriptionAr = descriptionAr;
            if (isPublic.HasValue)
                IsPublic = isPublic.Value;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddItem(UserListItem item)
        {
            if (!_items.Any(i => i.ContentId == item.ContentId))
            {
                _items.Add(item);
                UpdatedAt = DateTime.UtcNow;
            }
        }

        public void RemoveItem(Guid contentId)
        {
            var item = _items.FirstOrDefault(i => i.ContentId == contentId);
            if (item != null)
            {
                _items.Remove(item);
                UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
