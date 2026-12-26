using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Data.Configurations.Students;

public class StudentStatusConfiguration : NamedEntityConfiguration<StudentStatus>
{
    protected override string TableName => "СтатусыСтудентов";

    protected override int NameLength => 50;
}
