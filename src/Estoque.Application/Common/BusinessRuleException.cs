namespace Estoque.Application.Common;

public class BusinessRuleException : Exception
{
    public List<string> Errors { get; }

    public BusinessRuleException(List<string> errors) : base("Validation failed")
    {
        Errors = errors;
    }

    public BusinessRuleException(string error) : base("Validation failed")
    {
        Errors = new List<string> { error };
    }
}
