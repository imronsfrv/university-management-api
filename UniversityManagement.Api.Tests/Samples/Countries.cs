using System.Linq.Expressions;
using FluentValidation;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Tests.Samples;

// The smallest possible use of the base classes. The real dictionaries are built on NamedItemService.

public record CountryDto(int Id, string Name) : IDto;

public record CountryRequest(string Name);

public class CountryRequestValidator : AbstractValidator<CountryRequest>
{
    public CountryRequestValidator() => RuleFor(r => r.Name).NotEmpty().MaximumLength(100);
}

public class CountryService(AppDbContext db)
    : CrudService<Country, CountryDto, PageRequest, CountryRequest>(db, new CountryRequestValidator())
{
    protected override Expression<Func<Country, CountryDto>> Projection => c => new CountryDto(c.Id, c.Name);

    protected override SortMap<Country> Sorting { get; } = new SortMap<Country>().Add("name", c => c.Name);

    protected override IQueryable<Country> Filter(IQueryable<Country> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search) ? query : query.Where(c => c.Name.Contains(request.Search));

    protected override void Apply(Country entity, CountryRequest request) => entity.Name = request.Name;
}

[ResourcePermissions("dictionaries.read", "dictionaries.manage")]
public class CountriesController(ICrudService<CountryDto, PageRequest, CountryRequest> service)
    : CrudController<CountryDto, PageRequest, CountryRequest>(service);

/// <summary>A service that may work only with some of the records.</summary>
public class LimitedCountryService(AppDbContext db, string prefix) : CountryService(db)
{
    protected override IQueryable<Country> Scope(IQueryable<Country> query) =>
        query.Where(c => c.Name.StartsWith(prefix));
}
