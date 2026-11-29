namespace Common.Framework.Extentions.Structs.Numeric;

/// <summary>
/// Provides byte-order conversion extension methods for integer values.
/// </summary>
public static partial class IntExtensions
{
    /// <summary>
    /// Converts the integer into a four-byte Big-Endian array.
    /// </summary>
    public static byte[] ToBytesBE(this int value)
    {
        byte[] bytes = BitConverter.GetBytes(value);

        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);

        return bytes;
    }

    /// <summary>
    /// Converts the integer into a four-byte Little-Endian array.
    /// </summary>
    public static byte[] ToBytesLE(this int value)
    {
        byte[] bytes = BitConverter.GetBytes(value);

        if (!BitConverter.IsLittleEndian)
            Array.Reverse(bytes);

        return bytes;
    }
}