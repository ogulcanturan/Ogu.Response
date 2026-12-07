using Ogu.Response.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ogu.Response
{
    public static class ErrorExtensions
    {
        public static Error ToError<TEnum>(this TEnum @enum)
            where TEnum : struct, Enum
        {
            return EnumErrorCache<TEnum>.Errors.TryGetValue(@enum, out var error)
                ? error
                : CreateError(@enum);
        }

        public static Exception ToException(this Error error)
        {
            var exception = new Exception(error.Description)
            {
                HelpLink = error.HelpLink
            };

#if NETCOREAPP3_1_OR_GREATER
            if (int.TryParse(error.Code, out var code))
            {
                exception.HResult = code;
            }
#endif

            if (!string.IsNullOrWhiteSpace(error.Title))
            {
                exception.Data[nameof(error.Title)] = error.Title;
            }

            if (!string.IsNullOrWhiteSpace(error.Traces))
            {
                exception.Data[nameof(error.Traces)] = error.Traces;
            }
            
            if (!string.IsNullOrWhiteSpace(error.Code))
            {
                exception.Data[nameof(error.Code)] = error.Code;
            }

            exception.Data[nameof(error.Type)] = error.Type;

            if (error.ValidationFailures?.Count > 0)
            {
                exception.Data[nameof(error.ValidationFailures)] = error.ValidationFailures;
            }

            return exception;
        }

        /// <summary>
        /// Converts a list of <see cref="Error"/> instances to a single <see cref="Exception"/>.
        /// </summary>
        /// <param name="errors">
        /// The list of <see cref="Error"/> objects to convert. Each error represents an issue
        /// that can be transformed into an <see cref="Exception"/>.</param>
        /// <returns>
        /// An <see cref="AggregateException"/> containing exceptions created from each <see cref="Error"/>
        /// if the list contains any errors; otherwise, <c>null</c>.
        /// </returns>
        /// <remarks>
        /// If there are no errors in the provided list, this method returns <c>null</c>.
        /// </remarks>
        public static Exception ToException(this IReadOnlyList<Error> errors)
        {
            switch (errors.Count)
            {
                case 0: return null;
                case 1: return errors[0].ToException();
                default: return new AggregateException(errors.Select(error => error.ToException()));
            }
        }

        private static class EnumErrorCache<TEnum>
            where TEnum : struct, Enum
        {
            internal static readonly Dictionary<TEnum, Error> Errors =
                CreateCache();

            private static Dictionary<TEnum, Error> CreateCache()
            {
                var values = Enum.GetValues(typeof(TEnum));
                var dictionary = new Dictionary<TEnum, Error>(values.Length);

                foreach (TEnum value in values)
                {
                    dictionary[value] = CreateError(value);
                }

                return dictionary;
            }
        }

        private static Error CreateError<TEnum>(TEnum @enum)
            where TEnum : struct, Enum
        {
            var enumName = @enum.ToString();
            var errorAttribute = Extensions.GetErrorAttributeFromEnum<TEnum>(enumName);
            var errorCode = Extensions.GetValue(@enum).ToString();

            return errorAttribute is null
                ? new Error(
                    Extensions.GetTitleFromEnum<TEnum>(enumName)
                    ?? ResponseDefaults.ErrorTitles.Error,
                    Extensions.GetDescriptionFromEnum<TEnum>(enumName)
                    ?? enumName,
                    Extensions.GetTracesFromEnum<TEnum>(enumName),
                    errorCode,
                    Extensions.GetHelpLinkFromEnum<TEnum>(enumName),
                    null,
                    ErrorType.Custom)
                : new Error(
                    errorAttribute.Title,
                    errorAttribute.Description,
                    errorAttribute.Traces,
                    errorCode,
                    errorAttribute.HelpLink,
                    null,
                    ErrorType.Custom);
        }
    }
}