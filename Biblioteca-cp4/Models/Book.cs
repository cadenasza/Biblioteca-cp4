using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Biblioteca_cp4.Models
{
    public class Book
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Title { get; set; }
        public string Isbn { get; set; }
        public int Year { get; set; }
        public string Publisher { get; set; }

        // Embedding: o Author fica dentro do documento Book
        public Author Author { get; set; }
    }
}
