using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class EducationTypeConfiguration : NamedEntityConfiguration<EducationType>
{
    protected override string TableName => "ВидыОбразования";

    protected override int NameLength => 50;
}
