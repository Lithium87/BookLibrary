using BookLibrary.Models;


namespace BookLibrary.Factories
{
    internal interface IFactory<TEntity, TDto> where TEntity : IEntity
    {
        TEntity Create(TDto dto);
        TEntity Reconstitute(TDto dto);
    }
}
