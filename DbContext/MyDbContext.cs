using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;

namespace ProjectITI
{
    public class MyDbContext : DbContext
    {
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var ConnectionString = "Server=localhost\\SQLEXPRESS;database=ITI_Project;trusted_connection=true;trustServerCertificate=true";
            optionsBuilder.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
          var categ = new List<Category>
            {
                new Category { CategoryId = 1, Name = "Electronics", Description = "Electronic devices and accessories" },
                new Category { CategoryId = 2, Name = "Furniture", Description = "Home and office furniture" },
                new Category { CategoryId = 3, Name = "Clothing", Description = "Clothes and fashion products" }
            };

          var prod = new List<Product>
            {
                new Product { ProductId = 1, Title = "Laptop", Price = 35000, Description = "High performance laptop", Quantity = 10, ImagePath = "/images/laptop.jpg", CategoryId = 1 },
                new Product { ProductId = 2, Title = "Wireless Mouse", Price = 750, Description = "Wireless optical mouse", Quantity = 25, ImagePath = "/images/mouse.jpg", CategoryId = 1 },
                new Product { ProductId = 3, Title = "Office Chair", Price = 4500, Description = "Comfortable office chair", Quantity = 8, ImagePath = "/images/chair.jpg", CategoryId = 2 },
                new Product { ProductId = 4, Title = "Cotton T-Shirt", Price = 600, Description = "Comfortable cotton T-shirt", Quantity = 30, ImagePath = "/images/tshirt.jpg", CategoryId = 3 }

            };

            var users = new List<User>
            {
               new User { UserId = 1, FirstName = "Ahmed", LastName = "Ali", Email = "ahmed.ali@gmail.com", Password = "Ahmed123" },
               new User { UserId = 2, FirstName = "Sara", LastName = "Mohamed", Email = "sara.mohamed@gmail.com", Password = "Sara123" },
               new User { UserId = 3, FirstName = "Omar", LastName = "Hassan", Email = "omar.hassan@gmail.com", Password = "Omar123" }
            };


            modelBuilder.Entity<Category>().HasData(categ);
            modelBuilder.Entity<Product>().HasData(prod);
            modelBuilder.Entity<User>().HasData(users);
            base.OnModelCreating(modelBuilder);


        }



        }
}
