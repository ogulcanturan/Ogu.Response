using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Ogu.Response.Abstractions
{
    /// <summary>
    /// Provides extension methods for validating a set of <see cref="ValidationRule"/> objects.
    /// </summary>
    public static class ValidationRuleExtensions
    {
        /// <summary>
        /// Validates a set of synchronous validation rules and returns the first validation failure, if any.
        /// For asynchronous conditions, this method does nothing.
        /// </summary>
        /// <param name="rules">The set of validation rules to check.</param>
        /// <returns>
        /// The first <see cref="ValidationFailure"/> if any condition fails, or <c>null</c> if all conditions pass.
        /// </returns>
        public static ValidationFailure ValidateFirstOrDefault(this IEnumerable<ValidationRule> rules)
        {
            return rules.FirstOrDefault(rule => rule.IsFailed())?.Failure;
        }

        /// <summary>
        /// Validates a set of asynchronous or synchronous validation rules and returns the first validation failure, if any.
        /// </summary>
        /// <param name="rules">The set of validation rules to check.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// The first <see cref="ValidationFailure"/> if any condition fails, or <c>null</c> if all conditions pass.
        /// </returns>
        public static async
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_1_OR_GREATER
            ValueTask
#else
            Task
#endif
            <ValidationFailure> ValidateFirstOrDefaultAsync(this IEnumerable<ValidationRule> rules, CancellationToken cancellationToken = default)
        {
            foreach (var rule in rules)
            {
                if (await rule.IsFailedAsync(cancellationToken))
                {
                    return rule.Failure;
                }
            }

            return null;
        }

        /// <summary>
        /// Validates a set of synchronous validation rules and returns any failures.
        /// For asynchronous conditions, this method does nothing.
        /// </summary>
        /// <param name="rules">The set of validation rules to check.</param>
        /// <returns>
        /// A list of <see cref="ValidationFailure"/> objects representing validation failures,
        /// if any conditions fail.
        /// </returns>
        public static IReadOnlyList<ValidationFailure> ValidateAll(this IEnumerable<ValidationRule> rules)
        {
            List<ValidationFailure> failures = null;

            foreach (var rule in rules)
            {
                if (rule.IsFailed())
                {
                    (failures ?? (failures = new List<ValidationFailure>())).Add(rule.Failure);
                }
            }

            return failures ?? (IReadOnlyList<ValidationFailure>)Array.Empty<ValidationFailure>();
        }

        /// <summary>
        /// Validates a set of asynchronous or synchronous validation rules and returns any failures.
        /// </summary>
        /// <param name="rules">The set of validation rules to check.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// A task representing the asynchronous validation operation, with a result of a list of 
        /// <see cref="ValidationFailure"/> objects representing validation failures if any conditions fail.
        /// </returns>
        public static async
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_1_OR_GREATER
            ValueTask
#else
            Task
#endif
            <IReadOnlyList<ValidationFailure>> ValidateAllAsync(this IEnumerable<ValidationRule> rules, CancellationToken cancellationToken = default)
        {
            var result = await Task.WhenAll(rules.Select(async rule =>
            {
                var isFailed = await rule.IsFailedAsync(cancellationToken);
                return new { IsFailed = isFailed, Failure = isFailed ? rule.Failure : null };
            }));

            return result.Where(r => r.IsFailed)
                .Select(r => r.Failure)
                .ToArray();
        }
    }
}