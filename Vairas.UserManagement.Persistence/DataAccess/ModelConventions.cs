using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.DataAccess;

/// <summary>Rules that apply to the whole model rather than to one entity.</summary>
public static partial class ModelConventions
{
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
