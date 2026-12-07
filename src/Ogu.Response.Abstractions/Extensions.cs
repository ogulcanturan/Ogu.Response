using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace Ogu.Response.Abstractions
{
    public static class Extensions
    {
        public static TAttribute GetAttribute<TEnum, TAttribute>(string enumName)
            where TEnum : struct, Enum
            where TAttribute : Attribute
        {
            return EnumAttributeCache<TEnum, TAttribute>.Attributes
                .TryGetValue(enumName, out var attribute)
                ? attribute
                : null;
        }

        public static object GetValue<TEnum>(TEnum value)
            where TEnum : struct, Enum
        {
            return EnumValueCache<TEnum>.Values.TryGetValue(value, out var result)
                ? result
                : Convert.ChangeType(value, EnumValueCache<TEnum>.UnderlyingType);
        }

        public static string GetTitleFromEnum<TEnum>(string enumName) where TEnum : struct, Enum
        {
            return GetAttribute<TEnum, TitleAttribute>(enumName)?.Title;
        }

        public static string GetDescriptionFromEnum<TEnum>(string enumName) where TEnum : struct, Enum
        {
            return GetAttribute<TEnum, DescriptionAttribute>(enumName)?.Description;
        }

        public static string GetTracesFromEnum<TEnum>(string enumName) where TEnum : struct, Enum
        {
            return GetAttribute<TEnum, TracesAttribute>(enumName)?.Traces;
        }

        public static string GetHelpLinkFromEnum<TEnum>(string enumName) where TEnum : struct, Enum
        {
            return GetAttribute<TEnum, HelpLinkAttribute>(enumName)?.HelpLink;
        }

        public static ErrorAttribute GetErrorAttributeFromEnum<TEnum>(string enumName) where TEnum : struct, Enum
        {
            return GetAttribute<TEnum, ErrorAttribute>(enumName);
        }

        private static class EnumValueCache<TEnum>
            where TEnum : struct, Enum
        {
            internal static readonly Type UnderlyingType =
                Enum.GetUnderlyingType(typeof(TEnum));

            internal static readonly Dictionary<TEnum, object> Values = CreateCache();

            private static Dictionary<TEnum, object> CreateCache()
            {
                var values = Enum.GetValues(typeof(TEnum));
                var dictionary = new Dictionary<TEnum, object>(values.Length);

                foreach (var value in values)
                {
                    dictionary[(TEnum)value] = Convert.ChangeType(value, UnderlyingType);
                }

                return dictionary;
            }
        }

        private static class EnumAttributeCache<TEnum, TAttribute>
            where TEnum : struct, Enum
            where TAttribute : Attribute
        {
            internal static readonly Dictionary<string, TAttribute> Attributes = CreateCache();

            private static Dictionary<string, TAttribute> CreateCache()
            {
                var fields = typeof(TEnum).GetFields(
                    BindingFlags.Public | BindingFlags.Static);

                var dictionary = new Dictionary<string, TAttribute>(
                    fields.Length,
                    StringComparer.Ordinal);

                foreach (var field in fields)
                {
                    dictionary[field.Name] = field.GetCustomAttribute<TAttribute>();
                }

                return dictionary;
            }
        }
    }
}