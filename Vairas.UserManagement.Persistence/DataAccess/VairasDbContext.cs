namespace Vairas.UserManagement.Persistence.DataAccess;

public sealed class VairasDbContext(DbContextOptions<VairasDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> Users => Set<UserProfile>();
    public DbSet<StudentProfile> Students => Set<StudentProfile>();
    public DbSet<TeacherProfile> Teachers => Set<TeacherProfile>();
    public DbSet<AdministratorProfile> Administrators => Set<AdministratorProfile>();
    public DbSet<ProfileOperation> Operations => Set<ProfileOperation>();
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();

    /// <summary>
    /// Maps the C# enumerations to the database enum types, whatever connection the context was given. The mapping
    /// also puts the types into the EF model; their labels are the snake_case form of the C# names (Active → active).
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseNpgsql(npgsql =>
        {
            npgsql.MapEnum<UserStatus>("um_user_status");
            npgsql.MapEnum<OperationOutcome>("um_operation_outcome");
            npgsql.MapEnum<OperationChannel>("um_channel");
        });

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder
            .ApplyConfigurationsFromAssembly(typeof(VairasDbContext).Assembly)
            .UseSnakeCaseColumnsAndAssignedIdentifiers();
}
