public sealed class MethodReference<T> where T : Delegate
{
    public readonly Type? Type;

    public readonly MethodInfo? Method;

    public readonly T? Delegate;

    public MethodReference(MethodInfo? method)
    {
        Type = method?.DeclaringType;
        Method = method;
        Delegate = Method?.CreateDelegate(typeof(T)) as T;
    }

    public MethodReference(Type? type, string methodName)
        : this(type?.GetMethod(methodName)) { }

    public MethodReference(string typeName, string methodName)
        : this(System.Type.GetType(typeName, throwOnError: false), methodName) { }
}
