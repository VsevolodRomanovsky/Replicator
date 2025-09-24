namespace Application.Base.Services.Contracts;

public interface IChainService<TInput, TOutput>
{
    void SetNext(IChainService<TInput, TOutput> nextService);
    TOutput Execute(TInput settings);
}