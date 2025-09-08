using FluentValidation.Results;
using System.Text;

namespace Games.Application.Extensions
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
    }
}
