using System;
using Microsoft.EntityFrameworkCore;

namespace SaleManagementCore.Models
{
    // Cây cầu nối giữa Code và Database của bạn
    public partial class SaleManagementContext : DbContext
    {
        public SaleManagementContext(DbContextOptions<SaleManagementContext> options)
            : base(options)
        {
        }

        // ======================================================
        // PHẦN 1: CÁC DBSET (ĐẠI DIỆN CHO 5 BẢNG TRONG SQL)
        // Khi gọi _context.Items nghĩa là bạn đang "chọc" vào bảng Item
        // ======================================================
        public virtual DbSet<Agent> Agents { get; set; }
        public virtual DbSet<Item> Items { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        // ======================================================
        // PHẦN 2: CẤU HÌNH RÀNG BUỘC (FLUENT API)
        // Thằng này dịch các lệnh ràng buộc từ file SQL của bạn sang C#
        // ======================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(entity =>
            {
                // Dịch dòng: ALTER TABLE [Order] ADD DEFAULT (getdate())
                entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())");

                // Dịch Ràng buộc Khóa ngoại (Order -> Agent)
                entity.HasOne(d => d.Agent)
                      .WithMany(p => p.Orders)
                      .HasForeignKey(d => d.AgentId);
            });

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                // Dịch Ràng buộc Khóa ngoại (OrderDetail -> Item và Order)
                entity.HasOne(d => d.Item)
                      .WithMany(p => p.OrderDetails)
                      .HasForeignKey(d => d.ItemId);

                entity.HasOne(d => d.Order)
                      .WithMany(p => p.OrderDetails)
                      .HasForeignKey(d => d.OrderId);
            });

            modelBuilder.Entity<Users>(entity =>
            {
                // Dịch dòng: UNIQUE NONCLUSTERED (email)
                entity.HasIndex(e => e.Email, "UQ__Users__...").IsUnique();

                // Dịch dòng: ALTER TABLE [Users] ADD DEFAULT ((0)) FOR [lock]
                entity.Property(e => e.Lock).HasDefaultValueSql("((0))");
            });
        }
    }
}