using BYSResults;

namespace NorthwindTraders.Web.Services;

/// <summary>
/// PRE-BUILT — do not edit. Puts the database back to the seed data, so you can run a workflow's
/// story again from the start. Development only.
/// </summary>
public interface IResetDataService
{
    /// <summary>True when the reset is allowed (the app runs in Development).</summary>
    bool IsAllowed { get; }

    Task<Result<bool>> ResetAsync();
}
