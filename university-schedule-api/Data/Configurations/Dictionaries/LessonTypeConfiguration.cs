using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class LessonTypeConfiguration : NamedEntityConfiguration<LessonType>
{
    protected override string TableName => "ВидыЗанятий";

    protected override int NameLength => 50;
}
