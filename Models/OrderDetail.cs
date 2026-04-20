using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagementCore.Models
{
    [Table("OrderDetail")]
    public partial class OrderDetail
    {
        public int Id { get; set; }
        public int? OrderId { get; set; }
        public int? ItemId { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitAmount { get; set; }

        // Navigation properties (Khóa ngoại)
        public virtual Item? Item { get; set; }
        public virtual Order? Order { get; set; }
    }
}