namespace Common.Framework.Helpers.Structs.Numeric;

/// <summary>
/// Provides byte-order conversion helper methods for integer values.
/// </summary>
public static partial class IntHelper
{
    /// <summary>
    /// Converts the first four bytes of the array into an integer using Big-Endian byte order.
    /// </summary>
    public static int BytesToIntBE(byte[] bytes)
    {
        if (bytes.Length < 4)
            throw new ArgumentException("Byte array must contain at least 4 elements.");

        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes, 0, 4);

        return BitConverter.ToInt32(bytes, 0);
    }

    /// <summary>
    /// Converts the first four bytes of the array into an integer using Little-Endian byte order.
    /// </summary>
    public static int BytesToIntLE(byte[] bytes)
    {
        if (bytes.Length < 4)
            throw new ArgumentException("Byte array must contain at least 4 elements.");

        if (!BitConverter.IsLittleEndian)
            Array.Reverse(bytes, 0, 4);

        return BitConverter.ToInt32(bytes, 0);
    }
}