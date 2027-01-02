namespace Nivaes.App.Rpc.Client;

public sealed class RpcClientOptions
{
    public Uri Url { get; set; } = null!;

    public Uri? Uri
    {
        get => Url;
        set => Url = value!;
    }

    public Uri? ServerUrl
    {
        get => Url;
        set => Url = value!;
    }

    public uint IdRepository { get; set; }

    public uint IdTenant { get; set; }

    public uint IdClient { get; set; }

    public string? RepositoryName { get; set; }

    public string? FilePathDbCache { get; set; }

    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(Url);

        ArgumentNullException.ThrowIfNull(FilePathDbCache);

        if (RepositoryName is not null && IdRepository == 0)
        {
            IdRepository = RepositoryName.RepositoryHash();
        }


    }
}

public sealed class RpcClientOptionsBuilder
{
    private readonly RpcClientOptions options = new();

    public RpcClientOptionsBuilder UseUrl(Uri url)
    {
        options.Url = url ?? throw new ArgumentNullException(nameof(url));
        return this;
    }

    public RpcClientOptionsBuilder UseServerUrl(Uri url) => UseUrl(url);

    public RpcClientOptionsBuilder UseRepository(string repositoryName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(repositoryName);
        options.RepositoryName = repositoryName;
        options.IdRepository = repositoryName.RepositoryHash();
        return this;
    }

    public RpcClientOptionsBuilder UseRepository(uint idRepository)
    {
        options.IdRepository = idRepository;
        return this;
    }

    public RpcClientOptionsBuilder UseRepositoryName(string repositoryName) => UseRepository(repositoryName);

    public RpcClientOptionsBuilder UseRepositoryId(uint idRepository) => UseRepository(idRepository);

    public RpcClientOptionsBuilder UseTenant(uint idTenant)
    {
        options.IdTenant = idTenant;
        return this;
    }

    public RpcClientOptionsBuilder UseTenantId(uint idTenant) => UseTenant(idTenant);

    public RpcClientOptionsBuilder UseClient(uint idClient)
    {
        options.IdClient = idClient;
        return this;
    }

    public RpcClientOptionsBuilder UseClientId(uint idClient) => UseClient(idClient);

    public RpcClientOptionsBuilder UseCache(string filePathDbCache)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePathDbCache);
        options.FilePathDbCache = filePathDbCache;
        return this;
    }

    public RpcClientOptionsBuilder UseFilePathSyncCache(string filePathSyncCache) => UseCache(filePathSyncCache);

    public RpcClientOptions Build()
    {
        options.Validate();
        return options;
    }
}
