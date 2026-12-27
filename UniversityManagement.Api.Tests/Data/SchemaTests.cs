using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Data;

/// <summary>Database-first: the model is written by hand, so it has to be compared with the real schema.</summary>
[Collection(nameof(DatabaseCollection))]
public class SchemaTests(TestDatabase database)
{
    [Fact]
    public async Task Model_has_the_same_tables_columns_and_nullability_as_the_database()
    {
        await using var context = database.CreateContext();

        var mapped = context.Model.GetEntityTypes()
            .SelectMany(entity => entity.GetProperties().Select(property =>
            {
                var table = StoreObjectIdentifier.Table(entity.GetTableName()!, entity.GetSchema());
                return $"{table.Name}.{property.GetColumnName(table)} null={property.IsColumnNullable(table)}";
            }))
            .Order(StringComparer.Ordinal);

        var actual = await context.Database
            .SqlQueryRaw<string>(
                """
                SELECT CONCAT(TABLE_NAME, '.', COLUMN_NAME, ' null=', IIF(IS_NULLABLE = 'YES', 'True', 'False')) AS Value
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = 'dbo'
                """)
            .ToListAsync();

        Assert.Equal(actual.Order(StringComparer.Ordinal), mapped);
    }
}
