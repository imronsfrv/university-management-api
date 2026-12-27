using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Data.Configurations.Dictionaries;

public class NationalityConfiguration : NamedEntityConfiguration<Nationality>
{
    protected override string TableName => "Национальности";

    protected override int NameLength => 100;
}
