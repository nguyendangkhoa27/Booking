namespace NDK.ECommerce.Infrastructure.Models
{
    public interface IAuditable
    {
        /// <summary>
        /// Username of the creator of this Object.
        /// </summary>
        long CreatedById { get; set; }

        /// <summary>
        /// Created Timestamp for this Object.
        /// </summary>
        DateTimeOffset CreatedOn { get; set; }

        /// <summary>
        /// Username of the last user who modified this Object.
        /// </summary>
        long LatestUpdatedById { get; set; }

        /// <summary>
        /// Modified Timestamp for this Object.
        /// </summary>
        DateTimeOffset LatestUpdatedOn { get; set; }
    }
}
