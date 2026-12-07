using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Ogu.Response.Abstractions
{
    /// <summary>Represents the base class for validation results containing failure information.</summary>
    /// <remarks>Intended to be inherited by domain-specific validated models.</remarks>
    public abstract class Validated : IValidated
    {
        private FailureList _failures;

        protected Validated() : this(null) { }

        /// <summary>Initializes a validation result with a copy of the specified failures.</summary>
        /// <param name="failures">The validation failures, or <c>null</c> for an empty result.</param>
        protected Validated(IReadOnlyList<ValidationFailure> failures)
        {
            if (failures?.Count > 0)
            {
                _failures = new FailureList(new List<ValidationFailure>(failures));
            }
        }

        /// <summary>A read-only view of the failures collected so far.</summary>
        public IReadOnlyList<ValidationFailure> Failures => _failures ?? (IReadOnlyList<ValidationFailure>)Array.Empty<ValidationFailure>();

        public bool HasFailed => _failures?.Count > 0;

        /// <summary>Appends a failure while validating this input.</summary>
        /// <remarks>Collect failures before sharing the validated input with other consumers.</remarks>
        public void AddFailure(ValidationFailure failure)
        {
            if (failure == null)
            {
                throw new ArgumentNullException(nameof(failure));
            }

            var failures = _failures ?? (_failures = new FailureList(new List<ValidationFailure>()));
            failures.Append(failure);
        }

        private sealed class FailureList : ReadOnlyCollection<ValidationFailure>
        {
            internal FailureList(List<ValidationFailure> failures) : base(failures) { }

            internal void Append(ValidationFailure failure)
            {
                Items.Add(failure);
            }
        }
    }
}