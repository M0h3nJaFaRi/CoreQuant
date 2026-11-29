namespace Common.Framework.Extentions.Structs.Guids;

/// <summary>
/// Provides extension methods for handling empty and nullable GUID values.
/// </summary>
public static partial class GuidExtensions
{
    /// <summary>
    /// Returns the current GUID if it is not empty;
    /// otherwise, returns Guid.Empty.
    /// </summary>
    public static Guid OrDefault(this Guid guid) => guid.IsEmpty() ? Guid.Empty : guid;

    /// <summary>
    /// Returns the current GUID if it is not empty;
    /// otherwise, returns the specified default value.
    /// </summary>
    public static Guid OrDefault(this Guid guid, Guid defaultValue) => guid.IsEmpty() ? defaultValue : guid;

    /// <summary>
    /// Returns the nullable GUID value if it exists and is not empty;
    /// otherwise, returns Guid.Empty.
    /// </summary>
    public static Guid OrDefault(this Guid? guid) => guid.HasValue && !guid.Value.IsEmpty() ? guid.Value : Guid.Empty;

    /// <summary>
    /// Returns the nullable GUID value if it exists and is not empty;
    /// otherwise, returns the specified default value.
    /// </summary>
    public static Guid OrDefault(this Guid? guid, Guid defaultValue) => guid.HasValue && !guid.Value.IsEmpty() ? guid.Value : defaultValue;
}