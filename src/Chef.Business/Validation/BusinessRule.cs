namespace Chef.Business.Validation;

public sealed record BusinessRule(string Message, Func<bool> IsSatisfied);

public abstract class BusinessObject
{
    protected abstract IEnumerable<BusinessRule> GetRules();
    public IReadOnlyList<string> Validate() => GetRules().Where(x => !x.IsSatisfied()).Select(x => x.Message).ToList();
    public void EnsureValid()
    {
        var errors = Validate();
        if (errors.Count > 0) throw new BusinessValidationException(string.Join(Environment.NewLine, errors));
    }
}

public sealed class BusinessValidationException(string message) : InvalidOperationException(message);
