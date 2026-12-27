using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Data.Configurations.Dictionaries;

public class PositionConfiguration : NamedEntityConfiguration<Position>
{
    protected override string TableName => "Должности";

    protected override int NameLength => 100;
}
