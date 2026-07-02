namespace Estoque.Application.Interfaces.UseCases;

public interface IDeleteUserUseCase
{
    Task Execute(Guid id);
}
