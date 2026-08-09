using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using BaseCore.Models.HandleData.Interfaces;
using System.Security.Claims;
using BaseCore.Models.Models;

namespace BaseCore.Models.HandleData
{
    public class BaseCoreContext : DbContext, IDbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public BaseCoreContext(DbContextOptions<BaseCoreContext> opt, IHttpContextAccessor httpContextAccessor) : base(opt)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public virtual DbSet<AdminProfile> AdminProfile { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<MessageCommon> MessageCommon { get; set; }
        public virtual DbSet<AuditTable> AuditTable { get; set; }


        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {

            var userName = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Name) != null ? _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Name).Value : "";
            try
            {
                var modifiedEntities = ChangeTracker.Entries()
                .Where(p => p.State == EntityState.Modified).ToList();
                var addEntities = ChangeTracker.Entries().Where(p => p.State == EntityState.Added).ToList();
                var now = DateTime.UtcNow;

                foreach (var change in modifiedEntities)
                {
                    var entityName = change.Entity.GetType().Name;
                    var rowId = change.OriginalValues[change.Metadata.FindPrimaryKey().Properties.First()] ?? 0;

                    foreach (var prop in change.OriginalValues.Properties)
                    {
                        var originalValue = change.OriginalValues[prop] != null ? change.OriginalValues[prop].ToString() : "";
                        var currentValue = change.CurrentValues[prop] != null ? change.CurrentValues[prop].ToString() : "";
                        if (originalValue != currentValue)
                        {
                            AuditTable log = new AuditTable()
                            {
                                Id = Guid.NewGuid(),
                                TableName = entityName,
                                PrimaryKeyValue = rowId.ToString(),
                                ColumnName = prop.Name,
                                OldValue = originalValue,
                                NewValue = currentValue,
                                ModifiedDate = now,
                                UserName = userName
                            };
                            AuditTable.Add(log);
                        }
                    }
                }

                foreach (var add in addEntities)
                {
                    var entityName = add.Entity.GetType().Name;
                    var rowId = add.OriginalValues[add.Metadata.FindPrimaryKey().Properties.First()] ?? 0;

                    foreach (var prop in add.OriginalValues.Properties)
                    {
                        //var originalValue = add.OriginalValues[prop] != null ? add.OriginalValues[prop].ToString() : "";
                        var currentValue = add.CurrentValues[prop] != null ? add.CurrentValues[prop].ToString() : "";
                        //if (originalValue != currentValue)
                        //{
                        AuditTable log = new AuditTable()
                        {
                            Id = Guid.NewGuid(),
                            TableName = entityName,
                            PrimaryKeyValue = rowId.ToString(),
                            ColumnName = prop.Name,
                            //OldValue = originalValue,
                            NewValue = currentValue,
                            ModifiedDate = now,
                            UserName = userName
                        };
                        AuditTable.Add(log);
                        //}
                    }
                }
                return (await base.SaveChangesAsync(true, cancellationToken));
            }
            catch (Exception) { }
            return (await base.SaveChangesAsync(true, cancellationToken));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            try
            {
                base.OnModelCreating(builder);
                foreach (var entityType in builder.Model.GetEntityTypes())
                {
                    var tableName = entityType.GetTableName();
                    if (tableName.StartsWith("AspNet"))
                    {
                        entityType.SetTableName(tableName.Substring(6));
                    }
                }

                // Configurations
                builder.ApplyConfigurationsFromAssembly(GetType().Assembly);

                builder.Entity<AdminProfile>(entity =>
                {
                    entity.HasIndex(x => x.UserName)
                        .IsUnique()
                        .HasDatabaseName("UX_AdminProfile_UserName");
                    entity.Property(x => x.Status).HasDefaultValue(true);
                    entity.Property(x => x.CreatedTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
