using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace PrgCar.Models.myDB
{
    public partial class DBCar : DbContext
    {
        public virtual DbSet<AspNetRoleClaims> AspNetRoleClaims { get; set; }
        public virtual DbSet<AspNetRoles> AspNetRoles { get; set; }
        public virtual DbSet<AspNetUserClaims> AspNetUserClaims { get; set; }
        public virtual DbSet<AspNetUserLogins> AspNetUserLogins { get; set; }
        public virtual DbSet<AspNetUserRoles> AspNetUserRoles { get; set; }
        public virtual DbSet<AspNetUsers> AspNetUsers { get; set; }
        public virtual DbSet<AspNetUserTokens> AspNetUserTokens { get; set; }
        public virtual DbSet<TblAdvertisement> TblAdvertisement { get; set; }
        public virtual DbSet<TblBrand> TblBrand { get; set; }
        public virtual DbSet<TblCar> TblCar { get; set; }
        public virtual DbSet<TblCarAccessories> TblCarAccessories { get; set; }
        public virtual DbSet<TblCarProperty> TblCarProperty { get; set; }
        public virtual DbSet<TblCity> TblCity { get; set; }
        public virtual DbSet<TblHistoryClickAccessorUsers> TblHistoryClickAccessorUsers { get; set; }
        public virtual DbSet<TblHistoryMoreShowProduct> TblHistoryMoreShowProduct { get; set; }
        public virtual DbSet<TblPropertyTitle> TblPropertyTitle { get; set; }
        public virtual DbSet<TblPropertyValue> TblPropertyValue { get; set; }
        public virtual DbSet<TblProvince> TblProvince { get; set; }
        public virtual DbSet<TblPurchaseCarta> TblPurchaseCarta { get; set; }
        public virtual DbSet<TblPurchaseCartProduct> TblPurchaseCartProduct { get; set; }
        public virtual DbSet<TblTypeAdvertisement> TblTypeAdvertisement { get; set; }
        public virtual DbSet<TblTypesCars> TblTypesCars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer(@"Data Source=.;Initial Catalog=DBCar;Integrated Security=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AspNetRoleClaims>(entity =>
            {
                entity.HasIndex(e => e.RoleId);

                entity.Property(e => e.RoleId).IsRequired();

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetRoleClaims)
                    .HasForeignKey(d => d.RoleId);
            });

            modelBuilder.Entity<AspNetRoles>(entity =>
            {
                entity.HasIndex(e => e.NormalizedName)
                    .HasName("RoleNameIndex")
                    .IsUnique()
                    .HasFilter("([NormalizedName] IS NOT NULL)");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.Property(e => e.NormalizedName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetUserClaims>(entity =>
            {
                entity.HasIndex(e => e.UserId);

                entity.Property(e => e.UserId).IsRequired();

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserClaims)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserLogins>(entity =>
            {
                entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

                entity.HasIndex(e => e.UserId);

                entity.Property(e => e.UserId).IsRequired();

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserLogins)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserRoles>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.RoleId });

                entity.HasIndex(e => e.RoleId);

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.RoleId);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUsers>(entity =>
            {
                entity.HasIndex(e => e.NormalizedEmail)
                    .HasName("EmailIndex");

                entity.HasIndex(e => e.NormalizedUserName)
                    .HasName("UserNameIndex")
                    .IsUnique()
                    .HasFilter("([NormalizedUserName] IS NOT NULL)");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.CountLockOut).HasDefaultValueSql("((0))");

                entity.Property(e => e.Email).HasMaxLength(256);

                entity.Property(e => e.ImgProfileUser).HasColumnName("imgProfileUser");

                entity.Property(e => e.NameFamily).HasColumnName("Name_Family");

                entity.Property(e => e.NormalizedEmail).HasMaxLength(256);

                entity.Property(e => e.NormalizedUserName).HasMaxLength(256);

                entity.Property(e => e.UserName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetUserTokens>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserTokens)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<TblAdvertisement>(entity =>
            {
                entity.ToTable("Tbl_Advertisement");

                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<TblBrand>(entity =>
            {
                entity.ToTable("Tbl_Brand");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Name).HasMaxLength(50);
            });

            modelBuilder.Entity<TblCar>(entity =>
            {
                entity.ToTable("Tbl_Car");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Cost).HasColumnName("cost");

                entity.Property(e => e.DateCreate)
                    .HasColumnName("date_create")
                    .HasColumnType("date");

                entity.Property(e => e.IdAdvertisement).HasColumnName("id_Advertisement");

                entity.Property(e => e.IdCity).HasColumnName("id_city");

                entity.Property(e => e.IdTypeAdvertisement).HasColumnName("id_typeAdvertisement");

                entity.Property(e => e.IdTypeCar).HasColumnName("id_typeCar");

                entity.Property(e => e.IdUser)
                    .HasColumnName("Id_user")
                    .HasMaxLength(450);

                entity.Property(e => e.Image).HasColumnName("image");

                entity.Property(e => e.IsShow).HasColumnName("is_show");

                entity.Property(e => e.MonthShow).HasColumnName("month_show");

                entity.Property(e => e.Text).HasColumnName("text");

                entity.Property(e => e.Title).HasColumnName("title");

                entity.Property(e => e.YersCar).HasColumnName("yersCar");

                entity.HasOne(d => d.IdAdvertisementNavigation)
                    .WithMany(p => p.TblCar)
                    .HasForeignKey(d => d.IdAdvertisement)
                    .HasConstraintName("FK_Tbl_Car_Tbl_Advertisement");

                entity.HasOne(d => d.IdCityNavigation)
                    .WithMany(p => p.TblCar)
                    .HasForeignKey(d => d.IdCity)
                    .HasConstraintName("FK_Tbl_Car_Tbl_city");

                entity.HasOne(d => d.IdTypeAdvertisementNavigation)
                    .WithMany(p => p.TblCar)
                    .HasForeignKey(d => d.IdTypeAdvertisement)
                    .HasConstraintName("FK_Tbl_Car_Tbl_TypeAdvertisement");

                entity.HasOne(d => d.IdTypeCarNavigation)
                    .WithMany(p => p.TblCar)
                    .HasForeignKey(d => d.IdTypeCar)
                    .HasConstraintName("FK_Tbl_Car_Tbl_TypesCars");

                entity.HasOne(d => d.IdUserNavigation)
                    .WithMany(p => p.TblCar)
                    .HasForeignKey(d => d.IdUser)
                    .HasConstraintName("FK_Tbl_Car_AspNetUsers");
            });

            modelBuilder.Entity<TblCarAccessories>(entity =>
            {
                entity.ToTable("Tbl_CarAccessories");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Count).HasColumnName("count");

                entity.Property(e => e.IdAdvertisement).HasColumnName("id_Advertisement");

                entity.Property(e => e.IdCity).HasColumnName("id_city");

                entity.Property(e => e.IdTypeCar).HasColumnName("id_typeCar");

                entity.Property(e => e.IdUser)
                    .HasColumnName("id_user")
                    .HasMaxLength(450);

                entity.Property(e => e.Image).HasColumnName("image");

                entity.Property(e => e.IsShow).HasColumnName("is_show");

                entity.Property(e => e.MonthShow).HasColumnName("month_show");

                entity.Property(e => e.Phone).HasColumnName("phone");

                entity.Property(e => e.Price).HasColumnName("price");

                entity.Property(e => e.Text).HasColumnName("text");

                entity.Property(e => e.Title).HasColumnName("title");

                entity.HasOne(d => d.IdAdvertisementNavigation)
                    .WithMany(p => p.TblCarAccessories)
                    .HasForeignKey(d => d.IdAdvertisement)
                    .HasConstraintName("FK_Tbl_CarAccessories_Tbl_Advertisement");

                entity.HasOne(d => d.IdCityNavigation)
                    .WithMany(p => p.TblCarAccessories)
                    .HasForeignKey(d => d.IdCity)
                    .HasConstraintName("FK_Tbl_CarAccessories_Tbl_city");

                entity.HasOne(d => d.IdTypeCarNavigation)
                    .WithMany(p => p.TblCarAccessories)
                    .HasForeignKey(d => d.IdTypeCar)
                    .HasConstraintName("FK_Tbl_CarAccessories_Tbl_TypesCars1");

                entity.HasOne(d => d.IdUserNavigation)
                    .WithMany(p => p.TblCarAccessories)
                    .HasForeignKey(d => d.IdUser)
                    .HasConstraintName("FK_Tbl_CarAccessories_AspNetUsers");
            });

            modelBuilder.Entity<TblCarProperty>(entity =>
            {
                entity.ToTable("Tbl_car_property");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IdCar).HasColumnName("id_car");

                entity.Property(e => e.IdProp).HasColumnName("id_prop");
            });

            modelBuilder.Entity<TblCity>(entity =>
            {
                entity.ToTable("Tbl_city");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IdProvince).HasColumnName("id_province");

                entity.Property(e => e.Name).HasMaxLength(50);

                entity.HasOne(d => d.IdProvinceNavigation)
                    .WithMany(p => p.TblCity)
                    .HasForeignKey(d => d.IdProvince)
                    .HasConstraintName("FK_Tbl_city_Tbl_Province");
            });

            modelBuilder.Entity<TblHistoryClickAccessorUsers>(entity =>
            {
                entity.ToTable("Tbl_historyClickAccessorUsers");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IdCarAccessori).HasColumnName("id_CarAccessori");

                entity.Property(e => e.IdUser)
                    .HasColumnName("id_user")
                    .HasMaxLength(450);

                entity.HasOne(d => d.IdCarAccessoriNavigation)
                    .WithMany(p => p.TblHistoryClickAccessorUsers)
                    .HasForeignKey(d => d.IdCarAccessori)
                    .HasConstraintName("FK_Tbl_historyClickAccessorUsers_Tbl_CarAccessories");

                entity.HasOne(d => d.IdUserNavigation)
                    .WithMany(p => p.TblHistoryClickAccessorUsers)
                    .HasForeignKey(d => d.IdUser)
                    .HasConstraintName("FK_Tbl_historyClickAccessorUsers_AspNetUsers");
            });

            modelBuilder.Entity<TblHistoryMoreShowProduct>(entity =>
            {
                entity.ToTable("Tbl_HistoryMoreShowProduct");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IdCar).HasColumnName("idCar");

                entity.Property(e => e.IdCarAccessor).HasColumnName("idCarAccessor");

                entity.HasOne(d => d.IdCarNavigation)
                    .WithMany(p => p.TblHistoryMoreShowProduct)
                    .HasForeignKey(d => d.IdCar)
                    .HasConstraintName("FK_Tbl_HistoryMoreShowProduct_Tbl_Car");

                entity.HasOne(d => d.IdCarAccessorNavigation)
                    .WithMany(p => p.TblHistoryMoreShowProduct)
                    .HasForeignKey(d => d.IdCarAccessor)
                    .HasConstraintName("FK_Tbl_HistoryMoreShowProduct_Tbl_CarAccessories");
            });

            modelBuilder.Entity<TblPropertyTitle>(entity =>
            {
                entity.ToTable("Tbl_PropertyTitle");

                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<TblPropertyValue>(entity =>
            {
                entity.ToTable("Tbl_PropertyValue");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IdCar).HasColumnName("id_car");

                entity.Property(e => e.IdProperty).HasColumnName("id_property");

                entity.HasOne(d => d.IdCarNavigation)
                    .WithMany(p => p.TblPropertyValue)
                    .HasForeignKey(d => d.IdCar)
                    .HasConstraintName("FK_Tbl_PropertyValue_Tbl_Car");

                entity.HasOne(d => d.IdPropertyNavigation)
                    .WithMany(p => p.TblPropertyValue)
                    .HasForeignKey(d => d.IdProperty)
                    .HasConstraintName("FK_Tbl_PropertyValue_Tbl_PropertyTitle");
            });

            modelBuilder.Entity<TblProvince>(entity =>
            {
                entity.ToTable("Tbl_Province");

                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<TblPurchaseCarta>(entity =>
            {
                entity.ToTable("Tbl_purchaseCarta");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreateDate)
                    .HasColumnName("createDate")
                    .HasColumnType("date");

                entity.Property(e => e.IdUser)
                    .HasColumnName("id_user")
                    .HasMaxLength(450);

                entity.Property(e => e.PaidDate)
                    .HasColumnName("paidDate")
                    .HasColumnType("date");

                entity.HasOne(d => d.IdUserNavigation)
                    .WithMany(p => p.TblPurchaseCarta)
                    .HasForeignKey(d => d.IdUser)
                    .HasConstraintName("FK_Tbl_purchaseCarta_AspNetUsers");
            });

            modelBuilder.Entity<TblPurchaseCartProduct>(entity =>
            {
                entity.ToTable("Tbl_purchaseCartProduct");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IdCarAccessories).HasColumnName("id_CarAccessories");

                entity.Property(e => e.IdPurchaseCart).HasColumnName("id_purchaseCart");

                entity.Property(e => e.Price).HasColumnName("price");

                entity.HasOne(d => d.IdCarAccessoriesNavigation)
                    .WithMany(p => p.TblPurchaseCartProduct)
                    .HasForeignKey(d => d.IdCarAccessories)
                    .HasConstraintName("FK_Tbl_purchaseCartProduct_Tbl_CarAccessories");

                entity.HasOne(d => d.IdPurchaseCartNavigation)
                    .WithMany(p => p.TblPurchaseCartProduct)
                    .HasForeignKey(d => d.IdPurchaseCart)
                    .HasConstraintName("FK_Tbl_purchaseCartProduct_Tbl_purchaseCarta");
            });

            modelBuilder.Entity<TblTypeAdvertisement>(entity =>
            {
                entity.ToTable("Tbl_TypeAdvertisement");

                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<TblTypesCars>(entity =>
            {
                entity.ToTable("Tbl_TypesCars");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IdBrand).HasColumnName("id_Brand");

                entity.HasOne(d => d.IdBrandNavigation)
                    .WithMany(p => p.TblTypesCars)
                    .HasForeignKey(d => d.IdBrand)
                    .HasConstraintName("FK_Tbl_TypesCars_Tbl_Brand");
            });
        }
    }
}
