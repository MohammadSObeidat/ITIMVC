using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ITIMVC.Common
{
    // Result Pattern

    // Command Result (Create / Update / Delete)
    public class Result
    {
        public bool IsSuccess { get; }
        public string? ErrorMessage { get; }
        public string? ErrorParamName { get; }

        private Result(bool isSuccess, string? errorMessage = null, string? errorParamName = null)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage;
            ErrorParamName = errorParamName;
        }

        public static Result Success()
        {
            return new Result(true);
        }

        public static Result Failure(string message, string? paramName = null)
        {
            return new Result(false, message, paramName);
        }
    }

    // Query Result (GetAll / GetById)
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public bool IsNotFound { get; }
        public T? Value { get; }
        public string? ErrorMessage { get; }
        public string? ErrorParamName { get; }

        private Result(bool isSuccess, bool isNotFound, T? value = default, string? errorMessage = null, string? errorParamName = null)
        {
            IsSuccess = isSuccess;
            IsNotFound = isNotFound;
            Value = value;
            ErrorMessage = errorMessage;
            ErrorParamName = errorParamName;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(true, false, value);
        }

        public static Result<T> NotFound(string message)
        {
            return new(false, true, default, message, null);
        }

        public static Result<T> Failure(string message, string? paramName = null)
        {
            return new Result<T>(false, false, errorMessage: message, errorParamName: paramName);
        }
    }
}
