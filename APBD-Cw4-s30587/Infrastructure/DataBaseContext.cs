using APBD_Cw4_s30587.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_Cw4_s30587.Infrastructure;

public class DataBaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<PC> PCs => Set<PC>();

    public DbSet<Component> Components => Set<Component>();

    public DbSet<PCComponent> PCComponents => Set<PCComponent>();

    public DbSet<ComponentManufacturer> ComponentManufacturers => Set<ComponentManufacturer>();

    public DbSet<ComponentType> ComponentTypes => Set<ComponentType>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "INT",
                FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18, 0, 0, 0, DateTimeKind.Utc)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateTime(1969, 5, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "NVD",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU0000001",
                Name = "Intel i7",
                Description = "High performance CPU",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "GPU0000001",
                Name = "NVIDIA RTX 4070",
                Description = "Modern GPU",
                ComponentManufacturersId = 3,
                ComponentTypesId = 2
            },
            new Component
            {
                Code = "RAM0000001",
                Name = "Corsair 16GB",
                Description = "DDR5 Memory",
                ComponentManufacturersId = 2,
                ComponentTypesId = 3
            }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC
            {
                Id = 1,
                Name = "Gaming PC",
                Weight = 6.5f,
                Warranty = 24,
                CreatedAt = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc),
                Stock = 5
            },
            new PC
            {
                Id = 2,
                Name = "Office PC",
                Weight = 5.0f,
                Warranty = 12,
                CreatedAt = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc),
                Stock = 10
            },
            new PC
            {
                Id = 3,
                Name = "Workstation",
                Weight = 8.0f,
                Warranty = 36,
                CreatedAt = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc),
                Stock = 3
            }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 },
            new PCComponent { PCId = 2, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "RAM0000001", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "CPU0000001", Amount = 2 },
            new PCComponent { PCId = 3, ComponentCode = "GPU0000001", Amount = 2 },
            new PCComponent { PCId = 3, ComponentCode = "RAM0000001", Amount = 4 }
        );
    }
}