namespace MoodleHub.Core.Errors
{
    /// <summary>An instance cannot be added or removed.</summary>
    public class InstanceRejectedException : Exception
    {
        public InstanceRejectedException(InstanceRejection reason, string? actualAddress = null)
            : base($"The Moodle instance was rejected: {reason}.")
        {
            Reason = reason;
            ActualAddress = actualAddress;
        }

        public InstanceRejection Reason { get; }

        /// <summary>Set for <see cref="InstanceRejection.DifferentAddress"/>.</summary>
        public string? ActualAddress { get; }
    }
}
