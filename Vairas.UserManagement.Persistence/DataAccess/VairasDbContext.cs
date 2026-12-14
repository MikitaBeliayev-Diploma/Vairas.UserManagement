namespace Vairas.UserManagement.Persistence.DataAccess;

public sealed class VairasDbContext(DbContextOptions<VairasDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> Users => Set<UserProfile>();
    public DbSet<StudentProfile> Students => Set<StudentProfile>();
    public DbSet<TeacherProfile> Teachers => Set<TeacherProfile>();
    public DbSet<AdministratorProfile> Administrators => Set<AdministratorProfile>();
    public DbSet<ProfileOperation> Operations => Set<ProfileOperation>();
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();

    /// <summary>Tables keep the names given in the entity configurations; columns are the snake_case form of the properties.</summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder
            .UseNpgsql(npgsql =>
            {
                npgsql.MapEnum<UserStatus>("um_user_status");
                npgsql.MapEnum<OperationOutcome>("um_operation_outcome");
                npgsql.MapEnum<OperationChannel>("um_channel");
            })
            .UseSnakeCaseNamingConvention();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VairasDbContext).Assembly);
}
