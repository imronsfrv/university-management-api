using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class CountryConfiguration : NamedEntityConfiguration<Country>
{
    protected override string TableName => "Страны";

    protected override int NameLength => 100;
}
