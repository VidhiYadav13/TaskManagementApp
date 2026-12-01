using System.ComponentModel.DataAnnotations;
using TaskManagementApp.Application.DTOs;
using TaskManagementApp.Application.Validation;

namespace TaskManagementApp.Tests;

public class ValidationTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void CreateTask_RejectsPastDueDate()
    {
        var dto = new CreateTaskDto
        {
            Title = "Valid Task Title",
            DueDate = DateTime.Today.AddDays(-1),
            EstimatedHours = 4
        };

        var errors = ValidateModel(dto);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreateTaskDto.DueDate)));
    }

    [Fact]
    public void CreateTask_RejectsShortOrEmptyTitle()
    {
        var dto = new CreateTaskDto
        {
            Title = "Hi",
            DueDate = DateTime.Today.AddDays(1),
            EstimatedHours = 2
        };

        var errors = ValidateModel(dto);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreateTaskDto.Title)));
    }

    [Fact]
    public void RegisterDto_RejectsInvalidEmailFormat()
    {
        var dto = new RegisterDto
        {
            FullName = "Test User",
            Email = "not-an-email",
            Password = "Password123",
            ConfirmPassword = "Password123"
        };

        var errors = ValidateModel(dto);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(RegisterDto.Email)));
    }

    [Fact]
    public void NotInPastDateAttribute_AcceptsTodayAndFuture()
    {
        var attr = new NotInPastDateAttribute();
        Assert.True(attr.IsValid(DateTime.Today));
        Assert.True(attr.IsValid(DateTime.Today.AddDays(5)));
        Assert.False(attr.IsValid(DateTime.Today.AddDays(-1)));
    }
}
