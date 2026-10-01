using NewDotnetErp.Domain.Documents;

namespace NewDotnetErp.Domain.Tests.Documents;

public sealed class BusinessDocumentTests
{
    private sealed class TestDocument(Guid companyId, string number)
        : BusinessDocument(companyId, number);

    [Fact]
    public void New_document_starts_as_draft()
    {
        var document = new TestDocument(Guid.NewGuid(), "SO-0001");

        Assert.Equal(DocumentStatus.Draft, document.Status);
        Assert.Equal(1, document.Version);
    }

    [Fact]
    public void Submit_then_cancel_follows_lifecycle()
    {
        var document = new TestDocument(Guid.NewGuid(), "SO-0001");

        document.Submit();

        Assert.Equal(DocumentStatus.Submitted, document.Status);
        Assert.Equal(2, document.Version);
        Assert.Single(document.DomainEvents);

        document.DequeueDomainEvents();
        document.Cancel();

        Assert.Equal(DocumentStatus.Cancelled, document.Status);
        Assert.Equal(3, document.Version);
        Assert.Single(document.DomainEvents);
    }

    [Fact]
    public void Draft_cannot_be_cancelled()
    {
        var document = new TestDocument(Guid.NewGuid(), "SO-0001");

        Assert.Throws<InvalidOperationException>(() => document.Cancel());
    }
}
