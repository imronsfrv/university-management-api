using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Curricula;

namespace UniversityManagement.Api.Data.Configurations.Curricula;

public class SubjectConfiguration : NamedEntityConfiguration<Subject>
{
    protected override string TableName => "Предметы";

    protected override int NameLength => 200;
}
