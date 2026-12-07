using Ogu.Response.Abstractions;

namespace Ogu.Response
{
    /// <summary>Represents a validation failure associated with a property.</summary>
    public sealed class ValidationFailure
    {
        /// <summary>Initializes a validation failure with the supplied property and message.</summary>
        /// <param name="propertyName">The name of the property that failed validation.</param>
        /// <param name="message">The error message describing the validation failure.</param>
        /// <param name="attemptedValue">The input that failed validation, or <c>null</c> if unavailable.</param>
        /// <param name="severity">The severity level. The default is <see cref="Abstractions.Severity.Error"/>.</param>
        /// <param name="code">An optional code identifying the validation failure.</param>
        public ValidationFailure(string propertyName, string message, object attemptedValue = null,
            Severity severity = Severity.Error, string code = null)
        {
            PropertyName = propertyName;
            Message = message;
            AttemptedValue = attemptedValue;
            Severity = severity;
            Code = code;
        }

        /// <summary>The name of the property that failed validation.</summary>
        public string PropertyName { get; }

        /// <summary>The error message describing the validation failure.</summary>
        public string Message { get; }

        /// <summary>The attempted value that failed validation, if available.</summary>
        public object AttemptedValue { get; }

        /// <summary>The severity level associated with the failure.</summary>
        public Severity Severity { get; }

        /// <summary>An optional code identifying the validation failure.</summary>
        public string Code { get; }
    }
}