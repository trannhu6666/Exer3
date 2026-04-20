using SaleManagementCore.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagementCore.Models
{
    [Table("Agent")]
    public partial class Agent
    {
        public Agent()
        {
            Orders = new HashSet<Order>();
        }

        public int AgentId { get; set; }
        public string AgentName { get; set; } = null!;
        public string? Address { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}