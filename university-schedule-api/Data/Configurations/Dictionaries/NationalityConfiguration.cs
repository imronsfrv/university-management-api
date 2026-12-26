using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class NationalityConfiguration : NamedEntityConfiguration<Nationality>
{
    protected override string TableName => "Национальности";

    protected override int NameLength => 100;
}
