using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using System.Text;

namespace Users.Application.Extensions
{
    public static class ErrorExtensions
    {
        public static string ConvertToString(this List<ValidationFailure> listErrors)
        {
            if (listErrors == null || !listErrors.Any())
                return string.Empty;

            var sb = new StringBuilder();

            foreach (var error in listErrors)
            {
                sb.AppendLine(error.ErrorMessage);
            }

            return sb.ToString();
        }

        public static string ConvertToString(this IEnumerable<IdentityError> listErrors)
        {
            StringBuilder result = new StringBuilder();
            foreach (var error in listErrors)
            {
                result.Append(string.Concat(error.Description, " - "));
            }
            return result.ToString();
        }
    }
}
