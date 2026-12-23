using Marketplace.Api.Services.EmailService;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class EncryptionHelperTests
{
    [Test]
    public void RoundTrip_ObjectAndPrimitive_ReturnOriginalValues()
    {
        var payload = new { Name = "Acme", Id = 42 };
        var encrypted = EncryptionHelper.Encrypt(payload);
        var decrypted = EncryptionHelper.Decrypt<Payload>(encrypted);

        Assert.That(decrypted.Name, Is.EqualTo("Acme"));
        Assert.That(decrypted.Id, Is.EqualTo(42));
        Assert.That(EncryptionHelper.Decrypt<string>(EncryptionHelper.Encrypt("hello")), Is.EqualTo("\"hello\""));
        Assert.That(EncryptionHelper.Decrypt<int>(EncryptionHelper.Encrypt(42)), Is.EqualTo(42));
    }

    private sealed class Payload
    {
        public string Name { get; set; } = string.Empty;
        public int Id { get; set; }
    }
}
