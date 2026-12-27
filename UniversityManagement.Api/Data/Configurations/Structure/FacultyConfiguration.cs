using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Data.Configurations.Structure;

public class FacultyConfiguration : NamedEntityConfiguration<Faculty>
{
    protected override string TableName => "Факультеты";

    protected override int NameLength => 200;
}
