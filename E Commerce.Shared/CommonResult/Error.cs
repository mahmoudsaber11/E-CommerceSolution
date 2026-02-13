namespace E_Commerce.Shared.CommonResult;

public class Error
{

    public string Code { get; }
    public string Description { get; }
    public ErrorType Type { get; }

    private Error(string code, string description, ErrorType type)
    {
        Code = code;
        Description = description;
        Type = type;
    }

    public static Error Failure (string code , string description)
    {
        return new Error(code, description, ErrorType.Failuer);
    }
    public static Error Validation (string code , string description)
    {
        return new Error(code, description, ErrorType.validation);
    }
    public static Error NotFound (string code , string description)
    {
        return new Error(code, description, ErrorType.NotFound);
    }
    public static Error Unauthorized (string code , string description)
    {
        return new Error(code, description, ErrorType.Unauthorized);
    }
    public static Error Forbidden (string code , string description)
    {
        return new Error(code, description, ErrorType.Forbidden);
    }
    public static Error InvalidCredential(string code, string description)
    {
        return new Error(code, description, ErrorType.InvalidCredential);
    }


}
