namespace App.Repository.Entities
{
    public interface IEntity<T>
    {
        public T Id { get; set; }
    }
}
