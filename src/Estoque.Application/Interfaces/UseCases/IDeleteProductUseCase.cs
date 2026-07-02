namespace Estoque.Application.Interfaces.UseCases;

public interface IDeleteProductUseCase
{
    Task Execute(Guid id);
}
