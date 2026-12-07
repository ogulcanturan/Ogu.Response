using Ogu.Response.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ogu.Response
{
    /// <summary>Represents an application error with optional diagnostic information and validation failures.</summary>
    public sealed class Error
    {
        /// <summary>Initializes an error with the supplied details.</summary>
        /// <param name="title">The title of the error.</param>
        /// <param name="description">A detailed description of the error.</param>
        /// <param name="traces">Trace information for debugging.</param>
        /// <param name="code">An optional error code.</param>
        /// <param name="helpLink">A link to documentation related to the error.</param>
        /// <param name="validationFailures">The associated validation failures, copied into a read-only snapshot.</param>
        /// <param name="type">The error category.</param>
        public Error(string title, string description, string traces = null, string code = null, string helpLink = null,
            IReadOnlyList<ValidationFailure> validationFailures = null, ErrorType type = ErrorType.Custom)
            : this(type, title, description, traces, code, helpLink, CollectionSnapshot.Copy(validationFailures))
        {
        }

        private Error(ErrorType type, string title, string description, string traces, string code, string helpLink,
            IReadOnlyList<ValidationFailure> validationFailures)
        {
            Title = title;
            Description = description;
            Traces = traces;
            Code = code;
            HelpLink = helpLink;
            Type = type;
            ValidationFailures = validationFailures;
        }

        /// <summary>The title of the error.</summary>
        public string Title { get; }

        /// <summary>The description of the error.</summary>
        public string Description { get; }

        /// <summary>Trace information for debugging.</summary>
        public string Traces { get; }

        /// <summary>An optional code associated with the error.</summary>
        public string Code { get; }

        /// <summary>A link to further information about the error.</summary>
        public string HelpLink { get; }

        /// <summary>The error category.</summary>
        public ErrorType Type { get; }

        /// <summary>The validation failures associated with the error.</summary>
        public IReadOnlyList<ValidationFailure> ValidationFailures { get; }

        /// <summary>Creates a custom error with the supplied description and the default error title.</summary>
        /// <param name="description">The custom error message.</param>
        public static Error Create(string description)
        {
            return new Error(ResponseDefaults.ErrorTitles.Error, description);
        }

        /// <summary>Creates an error from a single validation failure.</summary>
        /// <param name="failure">The validation failure that caused the error.</param>
        public static Error Validation(ValidationFailure failure)
        {
            if (failure == null)
            {
                throw new ArgumentNullException(nameof(failure));
            }

            return CreateValidationError(CollectionSnapshot.Single(failure));
        }

        /// <summary>Creates an error from a list of validation failures.</summary>
        /// <param name="failures">The validation failures associated with the error.</param>
        public static Error Validation(IReadOnlyList<ValidationFailure> failures)
        {
            return CreateValidationError(CollectionSnapshot.Copy(failures));
        }

        /// <summary>Creates an error from an exception.</summary>
        /// <param name="exception">The exception that caused the error.</param>
        /// <param name="traceLevel">Controls which exception details are included in the error.</param>
        public static Error FromException(Exception exception, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            switch (traceLevel)
            {
                case ExceptionTraceLevel.Basic:
                    return new Error(ResponseDefaults.ErrorTitles.Exception, exception.Message, type: ErrorType.Exception);
                case ExceptionTraceLevel.Summary:
                case ExceptionTraceLevel.Full:
                    var traces = traceLevel == ExceptionTraceLevel.Summary ? Summarize(exception) : exception.ToString();
                    return new Error(ResponseDefaults.ErrorTitles.Exception, exception.Message, traces,
                        exception.HResult.ToString(), exception.HelpLink, type: ErrorType.Exception);
                default:
                    return new Error(ResponseDefaults.ErrorTitles.Exception,
                        ResponseDefaults.ErrorDescriptions.SomethingWentWrong, type: ErrorType.Exception);
            }
        }

        private static string Summarize(Exception exception)
        {
            var summary = new StringBuilder();
            for (var current = exception; current != null; current = current.InnerException)
            {
                if (summary.Length != 0)
                {
                    summary.Append(" -> ");
                }

                summary.Append(current.GetType().Name).Append(": ").Append(current.Message);
            }

            return summary.ToString();
        }

        private static Error CreateValidationError(IReadOnlyList<ValidationFailure> failures)
        {
            return new Error(ErrorType.Validation, ResponseDefaults.ErrorTitles.ValidationError,
                ResponseDefaults.ErrorDescriptions.OneOrMoreValidationErrorsOccurred, null, null, null, failures);
        }
    }
}
