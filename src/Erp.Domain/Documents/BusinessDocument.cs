using NewDotnetErp.Domain.Common;

namespace NewDotnetErp.Domain.Documents;

public abstract class BusinessDocument : AggregateRoot
{
    public string Number { get; private set; }
    public Guid CompanyId { get; private set; }
    public DocumentStatus Status { get; private set; }
    public int Version { get; private set; }

    protected BusinessDocument(Guid companyId, string number)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.", nameof(companyId));

        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Document number is required.", nameof(number));

        CompanyId = companyId;
        Number = number.Trim();
        Status = DocumentStatus.Draft;
        Version = 1;
    }

    public void Submit()
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException($"Cannot submit document from status {Status}.");

        Status = DocumentStatus.Submitted;
        Version++;
        Raise(new DocumentSubmitted(Id, Number));
    }

    public void Cancel()
    {
        if (Status != DocumentStatus.Submitted)
            throw new InvalidOperationException($"Only submitted documents can be cancelled. Current status: {Status}.");

        Status = DocumentStatus.Cancelled;
        Version++;
        Raise(new DocumentCancelled(Id, Number));
    }
}

public sealed record DocumentSubmitted(Guid DocumentId, string Number);

public sealed record DocumentCancelled(Guid DocumentId, string Number);
