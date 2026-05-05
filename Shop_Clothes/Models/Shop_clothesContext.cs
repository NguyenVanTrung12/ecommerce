using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace Shop_Clothes.Models
{
    public partial class Shop_clothesContext : DbContext
    {
        public Shop_clothesContext()
        {
        }

        public Shop_clothesContext(DbContextOptions<Shop_clothesContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Advertise> Advertises { get; set; } = null!;
        public virtual DbSet<Brand> Brands { get; set; } = null!;
        public virtual DbSet<Category> Categories { get; set; } = null!;
        public virtual DbSet<Color> Colors { get; set; } = null!;
        public virtual DbSet<Comment> Comments { get; set; } = null!;
        public virtual DbSet<Config> Configs { get; set; } = null!;
        public virtual DbSet<Contact> Contacts { get; set; } = null!;
        public virtual DbSet<Customer> Customers { get; set; } = null!;
        public virtual DbSet<ImageDetail> ImageDetails { get; set; } = null!;
        public virtual DbSet<Order> Orders { get; set; } = null!;
        public virtual DbSet<OrderDetail> OrderDetails { get; set; } = null!;
        public virtual DbSet<Page> Pages { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;
        public virtual DbSet<Size> Sizes { get; set; } = null!;
        public virtual DbSet<Supplier> Suppliers { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<WishList> WishLists { get; set; } = null!;
        public virtual DbSet<VisitLog> VisitLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=LAPTOP-MC0HPVFT;Database=Shop_clothes;uid=sa;pwd=1242005;MultipleActiveResultSets=True;TrustServerCertificate=True;");

            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Advertise>(entity =>
            {
                entity.ToTable("Advertise");

                entity.Property(e => e.Content).HasMaxLength(500);

                entity.Property(e => e.Image).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Target).HasMaxLength(250);

                entity.HasOne(d => d.Page)
                    .WithMany(p => p.Advertises)
                    .HasForeignKey(d => d.PageId)
                    .HasConstraintName("FK__Advertise__PageI__35BCFE0A");
            });

            modelBuilder.Entity<Brand>(entity =>
            {
                entity.ToTable("Brand");

                entity.Property(e => e.Description).HasMaxLength(250);

                entity.Property(e => e.Image).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Category", tb => tb.HasTrigger("TR_Category_Insert"));

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Description).HasMaxLength(250);
                entity.Property(e => e.Image).HasMaxLength(250);
                entity.Property(e => e.Level).HasMaxLength(50).HasColumnName("level");
                entity.Property(e => e.Name).HasMaxLength(250);
                entity.Property(e => e.Tag).HasMaxLength(250);
                entity.Property(e => e.Title).HasMaxLength(250);

            });


            modelBuilder.Entity<Color>(entity =>
            {
                entity.ToTable("Color");

                entity.Property(e => e.Name).HasMaxLength(250);
            });

            modelBuilder.Entity<Comment>(entity =>
            {
                entity.ToTable("Comment");

                entity.Property(e => e.Comment1).HasColumnName("Comment");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__Comment__Product__44FF419A");
                entity.HasOne(d => d.Customer)
          .WithMany() // hoặc .WithMany(c => c.Comments) nếu Customer có ICollection<Comment>
          .HasForeignKey(d => d.CustomerId)
          .OnDelete(DeleteBehavior.SetNull)
          .HasConstraintName("FK_Comment_Customer");
            });

            modelBuilder.Entity<Config>(entity =>
            {
                entity.ToTable("Config");

                entity.Property(e => e.Address).HasMaxLength(250);

                entity.Property(e => e.Description).HasColumnType("ntext");

                entity.Property(e => e.Hotline)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Link1).HasMaxLength(250);

                entity.Property(e => e.Link2).HasMaxLength(250);

                entity.Property(e => e.Link3).HasMaxLength(250);

                entity.Property(e => e.Mail1).HasMaxLength(250);

                entity.Property(e => e.Mail2).HasMaxLength(250);

                entity.Property(e => e.Mail3).HasMaxLength(250);

                entity.Property(e => e.Mail4).HasMaxLength(250);

                entity.Property(e => e.Mail5).HasMaxLength(250);

                entity.Property(e => e.Title).HasColumnType("ntext");
            });

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.ToTable("Contact");

                entity.Property(e => e.Address).HasMaxLength(250);

                entity.Property(e => e.Company).HasMaxLength(250);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Detail).HasColumnType("ntext");

                entity.Property(e => e.Mail).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customer");

                entity.Property(e => e.Address).HasMaxLength(250);

                entity.Property(e => e.Email).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Password)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ImageDetail>(entity =>
            {
                entity.ToTable("ImageDetail");

                entity.Property(e => e.Image).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ImageDetails)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__ImageDeta__Produ__3F466844");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Order");

                entity.Property(e => e.Address).HasMaxLength(250);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Mail).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                // 🔽 Thêm mapping cho cột thanh toán
                entity.Property(e => e.PaymentMethod)
                    .HasDefaultValue(0); // 0=COD, 1=Bank, 2=VNPay...

                entity.Property(e => e.PaymentStatus)
                    .HasDefaultValue(0); // 0=Pending, 1=Paid, 2=Failed

                entity.Property(e => e.TransactionId)
                    .HasMaxLength(500);

                entity.Property(e => e.PaymentDate)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK__Order__CustomerI__2D27B809");
            });

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.ToTable("OrderDetail");

                entity.HasOne(d => d.Order)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(d => d.OrderId)
                    .HasConstraintName("FK__OrderDeta__Order__47DBAE45");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__OrderDeta__Produ__48CFD27E");
            });

            modelBuilder.Entity<Page>(entity =>
            {
                // Nếu Page có trigger thì thêm vào đây
                entity.ToTable("Page", tb => tb.HasTrigger("TR_Page_Insert"));

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Content).HasMaxLength(250);
                entity.Property(e => e.Description).HasMaxLength(250);
                entity.Property(e => e.Detail).HasColumnType("ntext");
                entity.Property(e => e.Name).HasMaxLength(250);
                entity.Property(e => e.Tag).HasMaxLength(250);
                entity.Property(e => e.Target).HasMaxLength(250);
                entity.Property(e => e.Title).HasMaxLength(250);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product");

                entity.Property(e => e.Description).HasMaxLength(250);

                entity.Property(e => e.Detail).HasColumnType("ntext");

                entity.Property(e => e.Masp).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.HasOne(d => d.Brand)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.BrandId)
                    .HasConstraintName("FK__Product__BrandId__398D8EEE");

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK__Product__Categor__38996AB5");

                entity.HasOne(d => d.Color)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.ColorId)
                    .HasConstraintName("FK__Product__ColorId__3B75D760");

                entity.HasOne(d => d.Size)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.SizeId)
                    .HasConstraintName("FK__Product__SizeId__3C69FB99");

                entity.HasOne(d => d.Supplier)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.SupplierId)
                    .HasConstraintName("FK__Product__Supplie__3A81B327");
            });

            modelBuilder.Entity<Size>(entity =>
            {
                entity.ToTable("Size");

                entity.Property(e => e.Name).HasMaxLength(50);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("Supplier");

                entity.Property(e => e.Address).HasMaxLength(250);

                entity.Property(e => e.Email).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.Property(e => e.Mail).HasMaxLength(250);

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Password)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.UserName).HasMaxLength(250);
            });

            modelBuilder.Entity<WishList>(entity =>
            {
                entity.ToTable("WishList");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.WishLists)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__WishList__Produc__4222D4EF");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
