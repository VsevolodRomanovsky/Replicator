namespace Replicator.CommandLine;

public class CombinedServiceProvider: IServiceProvider
{
    private readonly IServiceProvider _scopedServices;
    private readonly IServiceProvider _dynamicServiceProvider;


    public CombinedServiceProvider(IServiceProvider scopedServices, IServiceProvider dynamicServiceProvider)
    {
        _scopedServices = scopedServices ?? throw new ArgumentNullException(nameof(scopedServices));
        _dynamicServiceProvider = dynamicServiceProvider ?? throw new ArgumentNullException(nameof(dynamicServiceProvider));
    }
    
    public object? GetService(Type serviceType)
    {

        return _dynamicServiceProvider.GetService(serviceType) ?? _scopedServices.GetService(serviceType);
    }
}