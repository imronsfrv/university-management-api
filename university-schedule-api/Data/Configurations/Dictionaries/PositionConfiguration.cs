using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class PositionConfiguration : NamedEntityConfiguration<Position>
{
    protected override string TableName => "Должности";

    protected override int NameLength => 100;
}
