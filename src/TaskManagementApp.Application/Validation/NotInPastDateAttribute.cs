using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TaskManagementApp.Application.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class NotInPastDateAttribute : ValidationAttribute, IClientModelValidator
{
    public NotInPastDateAttribute()
        : base("Due date cannot be in the past. Please choose today or a future date.")
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        if (value is DateTime dateValue)
        {
            var todayUtcOrLocal = DateTime.Today;
            if (dateValue.Date < todayUtcOrLocal)
            {
                return new ValidationResult(
                    ErrorMessage ?? "Due date cannot be in the past.",
                    validationContext?.MemberName is not null ? new[] { validationContext.MemberName } : null);
            }
        }

        return ValidationResult.Success;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-notpastdate",
            FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        MergeAttribute(context.Attributes, "min", DateTime.Today.ToString("yyyy-MM-dd"));
    }

    private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
    {
        if (!attributes.ContainsKey(key))
        {
            attributes.Add(key, value);
        }
    }
}
