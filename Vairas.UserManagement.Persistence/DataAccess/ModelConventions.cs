using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Npgsql.NameTranslation;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.DataAccess;

/// <summary>Rules that apply to the whole model rather than to one entity.</summary>
public static partial class ModelConventions
{
    private static readonly NpgsqlNullNameTranslator EnumNames = new();

    public static ModelBuilder HasPostgresEnums(this ModelBuilder model)
    {
        model.HasPostgresEnum<UserStatus>(name: "um_user_status", nameTranslator: EnumNames);
        model.HasPostgresEnum<OperationOutcome>(name: "um_operation_outcome", nameTranslator: EnumNames);
        model.HasPostgresEnum<OperationChannel>(name: "um_channel", nameTranslator: EnumNames);
        return model;
    }

    /// <summary>
    /// Columns are snake_case and identifiers are assigned by the application, never by the database.
    /// Call after every entity is configured: it walks the properties the configurations have discovered.
    /// </summary>
    public static ModelBuilder UseSnakeCaseColumnsAndAssignedIdentifiers(this ModelBuilder model)
    {
        foreach (var entity in model.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(SnakeCase().Replace(property.Name, "$1_$2").ToLowerInvariant());
                if (property.ClrType == typeof(Guid))
                {
                    property.ValueGenerated = ValueGenerated.Never;
                }
            }
        }

        return model;
    }

    [GeneratedRegex("([a-z0-9])([A-Z])")]
    private static partial Regex SnakeCase();
}
