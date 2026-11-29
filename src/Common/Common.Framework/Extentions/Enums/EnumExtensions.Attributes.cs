using System.Reflection;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Common.Framework.Extentions.Enums;
public static partial class EnumExtensions
{
    /// <summary>
    /// Gets the description associated with an enum value.
    /// Returns the enum name when no description attribute is defined.
    /// </summary>
    /// <param name="value">The enum value.</param>
    /// <returns>The description attribute value, or the enum name when no description is available.</returns>
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        if (field == null) return value.ToString();

        var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
        return attribute?.Description ?? value.ToString();
    }

    /// <summary>
    /// Gets the display name of an enum value.
    /// Checks <see cref="DisplayAttribute"/> first, then <see cref="DescriptionAttribute"/>,
    /// and falls back to the enum name.
    /// </summary>
    /// <param name="value">The enum value.</param>
    /// <returns>The display name, description, or enum name.</returns>
    public static string GetDisplayName(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        if (field == null) return value.ToString();

        // Check DisplayAttribute first.
        var displayAttr = field.GetCustomAttribute<DisplayAttribute>();
        if (displayAttr != null && !string.IsNullOrEmpty(displayAttr.Name))
            return displayAttr.Name;

        // Fall back to DescriptionAttribute.
        var descriptionAttr = field.GetCustomAttribute<DescriptionAttribute>();
        if (descriptionAttr != null && !string.IsNullOrEmpty(descriptionAttr.Description))
            return descriptionAttr.Description;

        return value.ToString();
    }

    /// <summary>
    /// Gets a custom attribute applied to the specified enum value.
    /// </summary>
    /// <typeparam name="TAttribute">The attribute type to retrieve.</typeparam>
    /// <param name="value">The enum value.</param>
    /// <returns>The attribute instance, or <see langword="null"/> when it is not defined.</returns>
    public static TAttribute? GetAttribute<TAttribute>(this Enum value) where TAttribute : Attribute
    {
        var field = value.GetType().GetField(value.ToString());
        return field == null ? null : (TAttribute?)Attribute.GetCustomAttribute(field, typeof(TAttribute));
    }

    /// <summary>
    /// Gets the enum member name.
    /// </summary>
    /// <param name="value">The enum value.</param>
    /// <returns>The name of the enum member.</returns>
    public static string? AsName(this Enum value)
    {
        Type type = value.GetType();
        return Enum.GetName(type, value);
    }

    /// <summary>
    /// Gets the description attribute value of an enum member, falling back to its name.
    /// </summary>
    /// <param name="value">The enum value.</param>
    /// <returns>The description attribute value, or the enum member name.</returns>
    public static string? AsDescription(this Enum value)
    {
        Type type = value.GetType();
        string name = Enum.GetName(type, value);

        MemberInfo member = type.GetMembers()
                                .FirstOrDefault(w => w.Name == name);

        DescriptionAttribute attribute = member != null ? 
                                         member.GetCustomAttributes(true)
                                               .FirstOrDefault(w => w.GetType() == typeof(DescriptionAttribute)) as DescriptionAttribute
                                        : null;

        return attribute != null ? attribute.Description : name;
    }
}