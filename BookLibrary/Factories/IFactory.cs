using BookLibrary.Models;


namespace BookLibrary.Factories
{
    public interface IFactory<TEntity, TDto> where TEntity : IEntity
    {
        TEntity Create(TDto dto);
        TEntity Reconstitute(TDto dto);
    }
}
