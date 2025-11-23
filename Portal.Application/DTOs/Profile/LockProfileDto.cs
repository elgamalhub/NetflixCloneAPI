using System;

namespace Portal.Application.DTOs.Profile
{
    public class LockProfileDto
    {
        public bool IsLocked { get; set; }
        public string? PinCode { get; set; } // Optional: set PIN when locking/unlocking
    }
}
