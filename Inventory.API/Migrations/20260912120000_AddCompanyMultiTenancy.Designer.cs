using Inventory.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.API.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260912120000_AddCompanyMultiTenancy")]
partial class AddCompanyMultiTenancy
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.12")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("Inventory.API.Models.Company", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<DateTime>("CreatedDate").HasColumnType("datetime2");
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.HasKey("Id");
            b.HasIndex("Name").IsUnique();
            b.ToTable("Companies");
        });
        modelBuilder.Entity("Inventory.API.Models.Category", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("CompanyId").HasColumnType("int");
            b.Property<DateTime>("CreatedDate").HasColumnType("datetime2");
            b.Property<string>("Description").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            b.HasKey("Id");
            b.HasIndex("CompanyId");
            b.ToTable("Categories");
        });
        modelBuilder.Entity("Inventory.API.Models.Product", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("CategoryId").HasColumnType("int");
            b.Property<int>("CompanyId").HasColumnType("int");
            b.Property<DateTime>("CreatedDate").HasColumnType("datetime2");
            b.Property<string>("ImageUrl").HasMaxLength(2000).HasColumnType("nvarchar(2000)");
            b.Property<decimal>("MRP").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<decimal>("Price").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.Property<int>("Quantity").HasColumnType("int");
            b.Property<DateTime>("UpdatedDate").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("CategoryId");
            b.HasIndex("CompanyId");
            b.ToTable("Products");
        });
        modelBuilder.Entity("Inventory.API.Models.User", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("CompanyId").HasColumnType("int");
            b.Property<DateTime>("CreatedDate").HasColumnType("datetime2");
            b.Property<string>("Email").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("PasswordHash").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("Username").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("CompanyId").IsUnique();
            b.HasIndex("Username").IsUnique();
            b.ToTable("Users");
        });
        modelBuilder.Entity("Inventory.API.Models.Category", b =>
        {
            b.HasOne("Inventory.API.Models.Company", "Company").WithMany("Categories").HasForeignKey("CompanyId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Company");
        });
        modelBuilder.Entity("Inventory.API.Models.Product", b =>
        {
            b.HasOne("Inventory.API.Models.Category", "Category").WithMany("Products").HasForeignKey("CategoryId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasOne("Inventory.API.Models.Company", "Company").WithMany("Products").HasForeignKey("CompanyId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Category");
            b.Navigation("Company");
        });
        modelBuilder.Entity("Inventory.API.Models.User", b =>
        {
            b.HasOne("Inventory.API.Models.Company", "Company").WithOne("User").HasForeignKey("Inventory.API.Models.User", "CompanyId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Company");
        });
        modelBuilder.Entity("Inventory.API.Models.Company", b =>
        {
            b.Navigation("Categories");
            b.Navigation("Products");
            b.Navigation("User");
        });
        modelBuilder.Entity("Inventory.API.Models.Category", b => b.Navigation("Products"));
    }
}
