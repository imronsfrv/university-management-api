using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class ClassroomTypeConfiguration : NamedEntityConfiguration<ClassroomType>
{
    protected override string TableName => "ТипыАудиторий";

    protected override int NameLength => 100;
}
