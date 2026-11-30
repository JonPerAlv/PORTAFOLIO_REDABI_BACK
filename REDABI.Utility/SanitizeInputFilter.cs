using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace REDABI.Utility
{
    public class SanitizeInputFilter : IActionFilter
    {
        private static readonly HashSet<string> ExcludedPropertyNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "cPassword", "Password", "cContrasena", "Contrasena", "cToken", "Token", 
            "cSecretKey", "SecretKey", "Key", "Hash", "Salt", "RefreshToken"
        };

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments == null || context.ActionArguments.Count == 0)
                return;

            foreach (var key in context.ActionArguments.Keys.ToList())
            {
                var val = context.ActionArguments[key];
                if (val == null) continue;

                if (val is string strVal)
                {
                    if (!ExcludedPropertyNames.Contains(key))
                    {
                        context.ActionArguments[key] = SanitizerHelper.SanitizeText(strVal);
                    }
                }
                else if (val.GetType().IsClass && !(val is string))
                {
                    SanitizeObjectProperties(val, new HashSet<object>());
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // No se requiere acción posterior a la ejecución
        }

        private void SanitizeObjectProperties(object obj, HashSet<object> visited)
        {
            if (obj == null || visited.Contains(obj))
                return;

            visited.Add(obj);

            var type = obj.GetType();

            if (obj is IEnumerable enumerable && !(obj is string))
            {
                foreach (var item in enumerable)
                {
                    if (item != null && item.GetType().IsClass && !(item is string))
                    {
                        SanitizeObjectProperties(item, visited);
                    }
                }
                return;
            }

            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var prop in properties)
            {
                if (!prop.CanRead) continue;

                if (ExcludedPropertyNames.Contains(prop.Name))
                    continue;

                if (prop.PropertyType == typeof(string) && prop.CanWrite)
                {
                    var currentVal = prop.GetValue(obj) as string;
                    if (!string.IsNullOrEmpty(currentVal))
                    {
                        prop.SetValue(obj, SanitizerHelper.SanitizeText(currentVal));
                    }
                }
                else if (prop.PropertyType.IsClass && prop.PropertyType != typeof(string))
                {
                    var childVal = prop.GetValue(obj);
                    if (childVal != null)
                    {
                        SanitizeObjectProperties(childVal, visited);
                    }
                }
            }
        }
    }
}
