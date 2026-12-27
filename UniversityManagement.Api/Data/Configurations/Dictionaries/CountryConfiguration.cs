using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Data.Configurations.Dictionaries;

public class CountryConfiguration : NamedEntityConfiguration<Country>
{
    protected override string TableName => "Страны";

    protected override int NameLength => 100;
}
