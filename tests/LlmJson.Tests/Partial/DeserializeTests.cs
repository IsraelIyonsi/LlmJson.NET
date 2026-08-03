using System.Text.Json;

namespace LlmJson.Tests.Partial;

public class DeserializeTests
{
    private static readonly JsonSerializerOptions CaseInsensitive = new() { PropertyNameCaseInsensitive = true };

    private sealed record Invoice(string? Customer, decimal Total, List<string>? Items);

    [Fact]
    public void TruncatedTailYieldsDefaultsForMissingProperties()
    {
        Invoice? invoice = PartialJson.Deserialize<Invoice>("""{"customer":"Acme""", CaseInsensitive);
        Assert.NotNull(invoice);
        Assert.Equal("Acme", invoice.Customer);
        Assert.Equal(0m, invoice.Total);
        Assert.Null(invoice.Items);
    }

    [Fact]
    public void PartiallyReceivedListIsBoundWithCompletedElements()
    {
        Invoice? invoice = PartialJson.Deserialize<Invoice>("""{"customer":"Acme","total":125.5,"items":["a","b""", CaseInsensitive);
        Assert.NotNull(invoice);
        Assert.Equal(125.5m, invoice.Total);
        Assert.Equal(["a", "b"], invoice.Items);
    }

    [Fact]
    public void DisallowedPartialsAreOmittedFromTheBinding()
    {
        var options = new PartialOptions { Allow = Allow.Objects | Allow.Arrays };
        Invoice? invoice = PartialJson.Deserialize<Invoice>("""{"customer":"Acme","items":["a","b""", CaseInsensitive, options);
        Assert.NotNull(invoice);
        Assert.Equal("Acme", invoice.Customer);
        Assert.Equal(["a"], invoice.Items);
    }

    [Fact]
    public void CompleteDocumentBindsFully()
    {
        Invoice? invoice = PartialJson.Deserialize<Invoice>("""{"customer":"Acme","total":9,"items":[]}""", CaseInsensitive);
        Assert.NotNull(invoice);
        Assert.Equal(9m, invoice.Total);
        Assert.Empty(invoice.Items!);
    }
}
