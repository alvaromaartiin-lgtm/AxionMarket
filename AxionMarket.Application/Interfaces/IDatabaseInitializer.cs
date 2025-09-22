namespace AxionMarket.Application.Interfaces;

public interface IDatabaseInitializer
{
    Task InitialiseAsync(CancellationToken cancellationToken = default);
}
