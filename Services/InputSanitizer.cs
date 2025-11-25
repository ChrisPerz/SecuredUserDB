using System.Text.RegularExpressions;

namespace Services;

/// <summary>
/// Service for sanitizing and validating user inputs to prevent XSS, SQL injection, and other attacks.
/// </summary>
public class InputSanitizer
{
    /// <summary>
    /// Removes malicious characters and scripts from input strings.
    /// </summary>
    public static string SanitizeInput(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Remove null bytes
        input = input.Replace("\0", string.Empty);

        // Remove control characters (except tabs and newlines)
        input = Regex.Replace(input, @"[\x00-\x08\x0B\x0C\x0E-\x1F\x7F]", string.Empty);

        // Remove common XSS attack patterns
        input = RemoveXSSPatterns(input);

        // Remove SQL injection patterns
        input = RemoveSQLPatterns(input);

        // Trim whitespace
        return input.Trim();
    }


    //Although the controller validate the modelState, we add extra sanitization for username and email fields 
    //The service could be used in other contexts where model validation is not guaranteed
    

    /// <summary>
    /// Sanitizes username input specifically.
    /// </summary>
    public static string SanitizeUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return string.Empty;

        // Allow only alphanumeric characters, hyphens, and underscores
        username = Regex.Replace(username, @"[^a-zA-Z0-9\-_]", string.Empty);

        // Ensure length is within acceptable range
        if (username.Length > 100)
            username = username.Substring(0, 100);

        if (username.Length < 3)
            return string.Empty;

        return username;
    }

    /// <summary>
    /// Sanitizes email input while maintaining valid email format.
    /// </summary>
    public static string SanitizeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return string.Empty;

        // Remove spaces and convert to lowercase
        email = email.Trim().ToLower();

        // Remove potentially dangerous characters but keep valid email characters
        email = Regex.Replace(email, @"[^a-z0-9@.\-_+]", string.Empty);

        return email;
    }

    /// <summary>
    /// Removes common XSS attack patterns.
    /// </summary>
    private static string RemoveXSSPatterns(string input)
    {
        // Remove script tags
        input = Regex.Replace(input, @"<script[^>]*>.*?</script>", string.Empty, RegexOptions.IgnoreCase);

        // Remove event handlers (onclick, onload, etc.)
        input = Regex.Replace(input, @"\s*on\w+\s*=\s*['""]?[^'""\s>]*['""]?", string.Empty, RegexOptions.IgnoreCase);

        // Remove iframe tags
        input = Regex.Replace(input, @"<iframe[^>]*>.*?</iframe>", string.Empty, RegexOptions.IgnoreCase);

        // Remove object and embed tags
        input = Regex.Replace(input, @"<(object|embed)[^>]*>.*?</\1>", string.Empty, RegexOptions.IgnoreCase);

        // Remove style tags with expressions
        input = Regex.Replace(input, @"style\s*=\s*['""]?[^'"">]*expression[^'"">]*['""]?", string.Empty, RegexOptions.IgnoreCase);

        // Remove javascript: protocol
        input = Regex.Replace(input, @"javascript:", string.Empty, RegexOptions.IgnoreCase);

        // Remove data: protocol
        input = Regex.Replace(input, @"data:text/html", string.Empty, RegexOptions.IgnoreCase);

        return input;
    }

    /// <summary>
    /// Removes common SQL injection patterns.
    /// </summary>
    private static string RemoveSQLPatterns(string input)
    {
        // Remove SQL comment sequences
        input = Regex.Replace(input, @"(\-\-|/\*|\*/|;)", string.Empty);

        // Remove common SQL keywords that could indicate injection attempts
        var sqlKeywords = new[] { "DROP", "DELETE", "INSERT", "UPDATE", "UNION", "SELECT", "EXEC", "EXECUTE" };
        foreach (var keyword in sqlKeywords)
        {
            input = Regex.Replace(input, $@"\b{keyword}\b", string.Empty, RegexOptions.IgnoreCase);
        }

        // Remove multiple consecutive quotes
        input = Regex.Replace(input, @"['""]{2,}", "'");

        return input;
    }

    /// <summary>
    /// Validates if input contains only safe characters.
    /// </summary>
    public static bool IsInputSafe(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return true;

        // Check for null bytes
        if (input.Contains("\0"))
            return false;

        // Check for common attack patterns
        var dangerousPatterns = new[]
        {
            @"<script",
            @"javascript:",
            @"onerror=",
            @"onload=",
            @"onclick=",
            @"DROP\s+TABLE",
            @"DELETE\s+FROM",
            @"UNION\s+SELECT"
        };

        foreach (var pattern in dangerousPatterns)
        {
            if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                return false;
        }

        return true;
    }

    /// <summary>
    /// HTML encodes a string to prevent XSS attacks when displaying user input.
    /// </summary>
    public static string HtmlEncode(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        return System.Net.WebUtility.HtmlEncode(input);
    }
}
