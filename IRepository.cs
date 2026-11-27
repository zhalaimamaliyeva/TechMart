
public interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);

    List<T> GetAll();

    T? GetById(int id);

    bool Remove(int id);
}
