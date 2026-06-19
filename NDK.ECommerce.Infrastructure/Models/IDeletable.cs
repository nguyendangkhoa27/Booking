namespace NDK.ECommerce.Infrastructure.Models
{
    public interface IDeletable
    {
        /// <summary>
        /// If something is deleted, this will be true.
        /// </summary>
        bool IsDeleted { get; set; }

        /// <summary>
        /// <see cref="User"/> who deleted this object.
        /// </summary>
        long? DeletedById { get; set; }

        /// <summary>
        /// Timestamp when it was deleted.
        /// </summary>
        DateTimeOffset? DeletedOn { get; set; }
    }
}
