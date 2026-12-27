using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Data.Configurations.Dictionaries;

public class EducationTypeConfiguration : NamedEntityConfiguration<EducationType>
{
    protected override string TableName => "ВидыОбразования";

    protected override int NameLength => 50;
}
