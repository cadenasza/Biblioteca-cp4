namespace Biblioteca_cp4.Service
{
    public interface IMongoDbSettings
    {
        string ConnectionString { get; set; }
        string DatabaseName { get; set; }
        string BooksCollectionName { get; set; }
    }
}
