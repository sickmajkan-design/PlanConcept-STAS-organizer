namespace Construction.Application.Common.Exceptions;

/// <summary>
/// A refusal answered as "not found", so the caller learns nothing about a record that is not theirs. The answer is the
/// same 404, but the attempt is written down like any other refusal.
/// </summary>
public class HiddenRecordException : NotFoundException
{
    public HiddenRecordException(string entityName, object key)
        : base(entityName, key)
    {
    }
}
