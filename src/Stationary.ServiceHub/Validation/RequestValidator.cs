using System.ComponentModel.DataAnnotations;

namespace Stationary.ServiceHub.Validation;

public static class RequestValidator
{
    public static bool TryValidate<TRequest>(TRequest request, out Dictionary<string, string[]> errors)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(request!);

        if (Validator.TryValidateObject(request!, context, validationResults, validateAllProperties: true))
        {
            errors = [];
            return true;
        }

        errors = validationResults
            .SelectMany(result =>
            {
                var members = result.MemberNames.Any() ? result.MemberNames : ["request"];
                return members.Select(member => new { member, message = result.ErrorMessage ?? "Invalid value." });
            })
            .GroupBy(result => result.member)
            .ToDictionary(
                group => group.Key,
                group => group.Select(result => result.message).ToArray());

        return false;
    }
}
