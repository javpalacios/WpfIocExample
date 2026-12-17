namespace WpfIoC.Services;

public interface IDataService<T>
{
    public T? GetById(int id);
    public List<T> GetAll();
    public void Add(T entity);
    public void Delete(int id);
    public void Update(T entity);
}
