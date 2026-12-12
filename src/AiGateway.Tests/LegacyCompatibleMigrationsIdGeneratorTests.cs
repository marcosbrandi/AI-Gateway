using AiGateway.Infrastructure.Persistence;
using Xunit;

namespace AiGateway.Tests;

public sealed class LegacyCompatibleMigrationsIdGeneratorTests
{
    private readonly LegacyCompatibleMigrationsIdGenerator _generator = new();

    [Theory]
    [InlineData("20261129_AddProviderWebsiteUrl", "AddProviderWebsiteUrl")]
    [InlineData("20261129153045_AddProviderWebsiteUrl", "AddProviderWebsiteUrl")]
    public void GetName_supports_legacy_and_standard_migration_ids(string id, string expectedName)
    {
        Assert.Equal(expectedName, _generator.GetName(id));
    }

    [Theory]
    [InlineData("20261129_AddProviderWebsiteUrl")]
    [InlineData("20261129153045_AddProviderWebsiteUrl")]
    public void IsValidId_accepts_legacy_and_standard_migration_ids(string id)
    {
        Assert.True(_generator.IsValidId(id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("AddProviderWebsiteUrl")]
    [InlineData("202611_AddProviderWebsiteUrl")]
    [InlineData("20261129_")]
    [InlineData("20261129xAddProviderWebsiteUrl")]
    public void IsValidId_rejects_invalid_migration_ids(string id)
    {
        Assert.False(_generator.IsValidId(id));
    }

    [Fact]
    public void GenerateId_uses_standard_fourteen_digit_timestamp()
    {
        var id = _generator.GenerateId("NewMigration");

        Assert.True(_generator.IsValidId(id));
        Assert.Equal("NewMigration", _generator.GetName(id));
        Assert.Equal(14, id.IndexOf('_'));
    }
}
