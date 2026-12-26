namespace Vairas.UserManagement.Persistence.DataAccess;

public sealed class VairasDbContext(DbContextOptions<VairasDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> Users => Set<UserProfile>();
    public DbSet<StudentProfile> Students => Set<StudentProfile>();
    public DbSet<TeacherProfile> Teachers => Set<TeacherProfile>();
    public DbSet<AdministratorProfile> Administrators => Set<AdministratorProfile>();
    public DbSet<ProfileOperation> Operations => Set<ProfileOperation>();
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VairasDbContext).Assembly);

        // Columns are the snake_case form of the property names; tables are named in the entity configurations.
        foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties()))
        {
            property.SetColumnName(NpgsqlSnakeCaseNameTranslator.ConvertToSnakeCase(property.Name));
        }
    }
}
