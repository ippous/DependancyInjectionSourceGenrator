using System;

namespace InjectionSourceGenerator.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class InjectAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public class RegisterAttribute : Attribute 
    {
        public Type ServiceType { get; }
        public ServiceLifetime Lifetime { get; }
        public RegisterAttribute(Type serviceType, ServiceLifetime lifetime)
        {
            ServiceType = serviceType;
            Lifetime = lifetime;
        }
    }

    public enum ServiceLifetime
    {
        Singleton,
        Scoped,
        Transient
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class ConfigAttribute : Attribute 
    {
        public string Key { get; }
        public ConfigAttribute(string key) => Key = key;
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class ConnectionStringAttribute : Attribute 
    {
        public string Name { get; }
        public ConnectionStringAttribute(string name) => Name = name;
    }

    [AttributeUsage(AttributeTargets.Method)]
    public class PostConstructAttribute : Attribute { }
}
