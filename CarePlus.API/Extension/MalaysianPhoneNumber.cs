namespace CarePlus.API.Extension;

public static class MalaysianPhoneNumber
{
    public static string? Normalize(string value)
    {
        var digits = new string(value.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("60")) digits = digits[2..];
        digits = digits.TrimStart('0');
        var valid = (digits.Length == 10 && digits.StartsWith("11"))
            || (digits.Length is 9 or 10 && (digits.StartsWith("10") || digits.StartsWith("14")))
            || (digits.Length == 9 && digits[0] == '1' && "236789".Contains(digits[1]));
        return valid ? "+60" + digits : null;
    }
}
