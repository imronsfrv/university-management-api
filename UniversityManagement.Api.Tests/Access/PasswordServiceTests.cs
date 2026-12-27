using UniversityManagement.Api.Services.Access.Auth;

namespace UniversityManagement.Api.Tests.Access;

public class PasswordServiceTests
{
    private readonly PasswordService _passwords = new();

    [Fact]
    public void A_password_is_stored_as_a_salted_bcrypt_hash()
    {
        var hash = _passwords.Hash("Parol-12345");

        Assert.StartsWith("$2", hash);
        Assert.NotEqual(hash, _passwords.Hash("Parol-12345"));
        Assert.True(_passwords.Verify(hash, "Parol-12345"));
        Assert.False(_passwords.Verify(hash, "Parol-12346"));
    }

    [Fact]
    public void Long_cyrillic_passwords_are_compared_to_the_end()
    {
        var start = new string('ж', 50);

        Assert.False(_passwords.Verify(_passwords.Hash(start + "1"), start + "2"));
    }

    [Fact]
    public void A_hash_of_another_kind_fits_no_password() =>
        Assert.False(_passwords.Verify("AQAAAAIAAYagAAAAE", "Parol-12345"));
}
