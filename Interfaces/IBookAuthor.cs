namespace codefirstapproachday2.Interfaces
{
    public interface IBookAuthor<T> where T : class
    {
        //Index-GetAll
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task Edit(int id,T e);
        Task Create(T entity);
        Task Delete(T t);
    }
}
