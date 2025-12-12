using System.Data.Entity;

namespace baitapbuoi6.Models
{
    public partial class Model2 : DbContext
    {
        public Model2() : base("name=Model2") { }

        public virtual DbSet<SinhVien> SinhViens { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SinhVien>()
                .Property(e => e.MSSV)
                .IsUnicode(false);

            modelBuilder.Entity<SinhVien>()
                .Property(e => e.DiemTrungBinh) // Khớp tên cột mới
                .HasPrecision(3, 2); // Khớp decimal(3,2) trong SQL
        }
    }
}