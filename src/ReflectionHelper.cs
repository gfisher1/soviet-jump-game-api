using System;
using System.Reflection;

namespace Sjg.Api
{
    /// <summary>
    /// Helpers for reaching into the game's private members. The game is a fixed,
    /// retired build, so reflection is stable, but keeping it here means a single
    /// place to update if anything moves.
    /// </summary>
    public static class ReflectionHelper
    {
        public const BindingFlags All =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        public static FieldInfo Field(Type type, string name) =>
            type.GetField(name, All);

        public static PropertyInfo Property(Type type, string name) =>
            type.GetProperty(name, All);

        public static MethodInfo Method(Type type, string name, params Type[] args) =>
            type.GetMethod(name, All, null, args, null);

        public static object GetFieldValue(object target, string name)
        {
            var f = Field(target.GetType(), name);
            return f == null ? null : f.GetValue(target);
        }

        public static void SetFieldValue(object target, string name, object value)
        {
            var f = Field(target.GetType(), name);
            f?.SetValue(target, value);
        }

        /// <summary>Find a type by simple name across all loaded assemblies.</summary>
        public static Type FindType(string simpleName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var t = asm.GetType(simpleName, false);
                    if (t != null) return t;
                }
                catch { }
            }
            return null;
        }
    }
}
