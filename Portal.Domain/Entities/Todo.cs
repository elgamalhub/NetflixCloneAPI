using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class Todo
    {
        public Guid Id { get; private set; }    
        public string NameAr { get; private set; } = "";
        public string NameEn { get; private  set; } = "";
        public string DescriptionAr { get; private set; } = "";
        public string DescriptionEn { get; private set; } = "";
        public bool IsCompleted { get; private set; }= false;
        public Guid UserId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; private set; }

        // Private parameterless constructor for EF Core
        private Todo() { }

        // Constructor for creating new Todo
        public Todo(string nameAr, string nameEn, string descriptionAr, string descriptionEn, Guid userId)
        {
            Id = Guid.NewGuid();
            NameAr = nameAr;
            NameEn = nameEn;
            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;
            UserId = userId;
            IsCompleted = false;
            CreatedAt = DateTime.UtcNow;
        }

        // Method to update Todo
        public void Update(string nameAr, string nameEn, string descriptionAr, string descriptionEn, bool isCompleted)
        {
            NameAr = nameAr;
            NameEn = nameEn;
            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;
            IsCompleted = isCompleted;
            UpdatedAt = DateTime.UtcNow;
        }

        // Method to toggle completion status
        public void ToggleCompletion()
        {
            IsCompleted = !IsCompleted;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
