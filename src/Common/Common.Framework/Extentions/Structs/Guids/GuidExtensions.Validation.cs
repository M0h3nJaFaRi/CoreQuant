namespace Common.Framework.Extentions.Structs.Guids;

/// <summary>
/// Provides extension methods for validating GUID values.
/// </summary>
public static partial class GuidExtensions
{
    /// <summary>
    /// Determines whether the GUID is empty.
    /// </summary>
    public static bool IsEmpty(this Guid guid) => guid == Guid.Empty;
}