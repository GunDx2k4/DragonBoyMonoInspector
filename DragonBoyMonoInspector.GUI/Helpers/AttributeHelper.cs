using System.Runtime.CompilerServices;

namespace MonoInspector.GUI.Helpers
{
    public static class AttributeHelper
    {
        public static T? GetDataFormMetadataToken<T>(object obj, [CallerMemberName] string propertyName = "")
        {
            if (obj == null || string.IsNullOrEmpty(propertyName))
                return default;
            var property = obj.GetType().GetProperty(propertyName);
            if (property == null)
                return default;
            var attribute = property.GetCustomAttributes(typeof(T), false).FirstOrDefault() as T;
            return attribute;
        }
    }
}
