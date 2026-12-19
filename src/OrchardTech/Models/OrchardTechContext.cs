using Microsoft.EntityFrameworkCore;

namespace OrchardTech.Models
{
    public class OrchardTechContext : DbContext
    {
        public OrchardTechContext(DbContextOptions<OrchardTechContext> opt) : base(opt) { }

        // DbSets
        public DbSet<SanPham> SanPhams { get; set; } = null!;
        public DbSet<DanhMuc> DanhMucs { get; set; } = null!;
        public DbSet<DonHang> DonHangs { get; set; } = null!;
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; } = null!;
        public DbSet<NguoiDung> NguoiDungs { get; set; } = null!;

        public IQueryable<DonHang> OrdersForAccount(int accountId) =>
            DonHangs.AsNoTracking()
                .Where(order => order.MaNguoiDung == accountId);

        public Task<DonHang?> GetOrderForAccountAsync(int accountId, int orderId) =>
            OrdersForAccount(accountId)
                .Include(order => order.ChiTietDonHangs)
                .ThenInclude(item => item.SanPham)
                .SingleOrDefaultAsync(order => order.DonHangId == orderId);
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

       
            modelBuilder.Entity<DanhMuc>(entity =>
            {
                entity.ToTable("DanhMuc");
                entity.HasKey(e => e.DanhMucId);

                entity.Property(e => e.Ten)
                      .HasMaxLength(100)
                      .IsRequired();

           
                entity.HasOne(e => e.DanhMucCha)
                      .WithMany(e => e.DanhMucCon)
                      .HasForeignKey(e => e.DanhMucChaId)
                      .OnDelete(DeleteBehavior.Restrict); 
            });

     
            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.ToTable("SanPham");
                entity.HasKey(e => e.SanPhamId);

                entity.HasOne(e => e.DanhMuc)
                      .WithMany(d => d.SanPhams)
                      .HasForeignKey(e => e.DanhMucId)
                      .OnDelete(DeleteBehavior.Restrict); 
            });

      
            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.ToTable("DonHangs");
                entity.HasKey(e => e.DonHangId);

              
            });

            // ---- ChiTietDonHang (bảng thật: ChiTietDonHangs) ----
            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.ToTable("ChiTietDonHangs");
                entity.HasKey(e => e.ChiTietDonHangId);

        
                entity.HasOne(ct => ct.DonHang)
                      .WithMany(o => o.ChiTietDonHangs)
                      .HasForeignKey(ct => ct.DonHangId)
                      .OnDelete(DeleteBehavior.Cascade);

      
                entity.HasOne(ct => ct.SanPham)
                      .WithMany()
                      .HasForeignKey(ct => ct.SanPhamId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DonHang>().HasOne(o => o.NguoiDung)
                .WithMany().HasForeignKey(o => o.MaNguoiDung)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.ToTable("NguoiDung");
                entity.HasKey(x => x.MaNguoiDung);
                entity.HasIndex(x => x.Sdt).IsUnique().HasFilter("[Sdt] IS NOT NULL");

                entity.HasIndex(x => x.TenDangNhap).IsUnique();
                entity.HasIndex(x => x.Email).IsUnique();
                entity.Property(x => x.Email).IsRequired().HasMaxLength(254)
                      .Metadata.SetAfterSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Throw);
                entity.Property(x => x.ResetTokenHash).HasMaxLength(64).IsUnicode(false);

                entity.Property(x => x.TenDangNhap)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(x => x.HoTen)
                      .HasMaxLength(150);

                entity.Property(x => x.VaiTro)
                      .HasMaxLength(50);

                entity.Property(x => x.TrangThai).HasDefaultValue(true);
                entity.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            });
            modelBuilder.Entity<DonHang>(e =>
            {
                e.ToTable("DonHangs");
                e.Property(x => x.MaDon).IsRequired(false);
                e.Property(x => x.HoTen).IsRequired(false);
                e.Property(x => x.DienThoai).IsRequired(false);
                e.Property(x => x.DiaChi).IsRequired(false);
                e.Property(x => x.GhiChu).IsRequired(false);
                e.Property(x => x.PhuongThucThanhToan).IsRequired(false);

                // nếu cột tiền là decimal(18,2) trong SQL:
                e.Property(x => x.TongTien).HasColumnType("decimal(18,2)");
            });

        }
    }
}
