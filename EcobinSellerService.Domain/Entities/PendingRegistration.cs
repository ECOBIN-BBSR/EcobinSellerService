using EcobinSellerService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Domain.Entities
{
    public class PendingRegistration : Base
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }

        public Guid ChallengeId { get; set; }

        public DateTime ExpiresAt { get; set; }
    }
}
