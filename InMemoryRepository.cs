
public class InMemoryRepository<T> : IRepository<T>
    where T : class, IEntity
{
    private readonly List<T> entities = new();

    public void Add(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }

        if (GetById(entity.Id) != null)
        {
            throw new InvalidOperationException(
                "An entity with this ID already exists.");
        }

        entities.Add(entity);
    }

    public List<T> GetAll()
    {
        return new List<T>(entities);
    }

    public T? GetById(int id)
    {
        return entities.Find(entity => entity.Id == id);
    }

    public bool Remove(int id)
    {
        T? entity = GetById(id);

        if (entity == null)
        {
            return false;
        }

        return entities.Remove(entity);
    }
}
