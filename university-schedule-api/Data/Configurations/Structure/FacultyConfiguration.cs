using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class FacultyConfiguration : NamedEntityConfiguration<Faculty>
{
    protected override string TableName => "Факультеты";

    protected override int NameLength => 200;
}
