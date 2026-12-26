using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class SubjectConfiguration : NamedEntityConfiguration<Subject>
{
    protected override string TableName => "Предметы";

    protected override int NameLength => 200;
}
