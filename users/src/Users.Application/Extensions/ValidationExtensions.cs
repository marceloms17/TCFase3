using FluentValidation.Results;
using System.Collections.Generic;
using System.Text;

namespace Users.Application.Extensions
{
    public static class ValidationExtensions
    {
        public static string ConvertToString(this IEnumerable<ValidationFailure> listErrors)
        {
            StringBuilder result = new StringBuilder();
            foreach (var error in listErrors)
            {
                result.Append(string.Concat(error.ErrorMessage, " - "));
            }
            return result.ToString();
        }
    }
}
