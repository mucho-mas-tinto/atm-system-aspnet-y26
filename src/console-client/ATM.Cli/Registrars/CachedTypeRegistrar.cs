using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;

namespace ATM.Cli.Registrars;

public class CachedTypeRegistrar : ITypeRegistrar
{
    private readonly ServiceCollectionRegistrar _innerRegistrar;
    private ITypeResolver? _resolver;

    public CachedTypeRegistrar(IServiceCollection collection)
    {
        _innerRegistrar = new ServiceCollectionRegistrar(collection);
    }

    public ITypeResolver Build()
    {
        return _resolver ??= _innerRegistrar.Build();
    }

    public void Register(Type service, Type implementation)
    {
        _innerRegistrar.Register(service, implementation);
    }

    public void RegisterInstance(Type service, object implementation)
    {
        _innerRegistrar.RegisterInstance(service, implementation);
    }

    public void RegisterLazy(Type service, Func<object> factory)
    {
        _innerRegistrar.RegisterLazy(service, factory);
    }
}