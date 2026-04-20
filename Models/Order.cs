using SaleManagementCore.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagementCore.Models
{
    [Table("Order")]
    public partial class Order
    {
        public Order()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        public int OrderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? AgentId { get; set; }

        // Móc nối lên bảng Agent (Để biết đơn này của ai)
        public virtual Agent? Agent { get; set; }

        // Móc nối xuống bảng OrderDetail (Để biết đơn này mua những món gì)
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}