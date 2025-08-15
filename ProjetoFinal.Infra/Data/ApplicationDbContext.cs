using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

using ProjetoFinal.Domain.Model;
using ProjetoFinal.Domain.Model.Users;
using ProjetoFinal.Domain.Interface;
using ProjetoFinal.Domain.Common;
using ProjetoFinal.Domain.Model.Calendar;
using ProjetoFinal.Domain.Model.Properties;
using ProjetoFinal.Domain.Model.Contacts;
using ProjetoFinal.Domain.Model.FeedBack;
using ProjetoFinal.Infra.Repositories;
using Microsoft.Identity.Client.Extensions.Msal;


namespace ProjetoFinal.Infra.Data
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Agenda> Agendas { get; set; }  
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet <Feedback> Feedbacks { get; set; }

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());

            modelBuilder.Entity<User>().HasDiscriminator<string>("UserType")
                .HasValue<RealStateAgent>("RealStateAgent")
                .HasValue<Manager>("Manager")
                .HasValue<RegisteredUser>("Registereduser")
                .HasValue<OwnerAgent>("OwnerAgent")
                .HasValue<AdminUser>("AdminUser")
                .HasValue<GuestUser>("GuestUser");

            // Filter Soft Deleted entities on calling DbSet
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(ISoftDeleted).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");

                    var filter = Expression.Lambda(
                    Expression.Equal(
                            Expression.Property(parameter, nameof(ISoftDeleted.IsDeleted)),
                            Expression.Constant(false)
                            ),
                        parameter);

                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
                }
            }
        }
    }
}
  