using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Data.Configurations.Structure;

public class ClassroomTypeConfiguration : NamedEntityConfiguration<ClassroomType>
{
    protected override string TableName => "ТипыАудиторий";

    protected override int NameLength => 100;
}
