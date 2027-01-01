using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HomeInventory.Core;

public static class ReflectionMethods
{
    [SuppressMessage("Major Code Smell", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields")]
    private const BindingFlags _createInstanceBindingAttr = BindingFlags.Default | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance;

    public static T CreateInstance<T>(params object?[]? args)
        where T : class
    {
        var obj = Activator.CreateInstance(typeof(T), _createInstanceBindingAttr, null, args, null)
                  ?? throw new InvalidOperationException($"Failed to create object of type {typeof(T).AssemblyQualifiedName} with arguments {string.Join(',', args ?? [])}");
        return Unsafe.As<object, T>(ref obj);
    }
}
