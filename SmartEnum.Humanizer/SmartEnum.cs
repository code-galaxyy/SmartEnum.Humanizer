using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SmartEnum.Humanizer
{
    public static class EnumExtensions
    {
        // Thread-safe cache to avoid repeated reflection
        private static readonly ConcurrentDictionary<Enum, string> Cache = new ConcurrentDictionary<Enum, string>();

        /// <summary>
        /// Converts an Enum to a friendly string using [Description] or PascalCase splitting.
        /// </summary>
        public static string ToHumanizedString(this Enum value)
        {
            if (value == null) return string.Empty;

            return Cache.GetOrAdd(value, (val) =>
            {
                var fieldInfo = val.GetType().GetField(val.ToString());

                // 1. Check for [Description] attribute
                var descriptionAttribute = fieldInfo?.GetCustomAttribute<DescriptionAttribute>();
                if (descriptionAttribute != null)
                {
                    return descriptionAttribute.Description;
                }

                // 2. Fallback: Split PascalCase into "Pascal Case"
                return SplitPascalCase(val.ToString());
            });
        }

        private static string SplitPascalCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            // Regex to insert space before capital letters (except the first one)
            return Regex.Replace(input, "([a-z])([A-Z])", "$1 $2");
        }
    }
}