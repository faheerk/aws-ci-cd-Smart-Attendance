using MongoDB.Driver;
using SmartAttendance.API.Models;

namespace SmartAttendance.API.Services
{
    public class MongoDbService
    {
        private readonly IMongoDatabase _database;

        public MongoDbService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDbConnection");
            var mongoUrl = MongoUrl.Create(connectionString);
            var mongoClient = new MongoClient(mongoUrl);
            _database = mongoClient.GetDatabase(mongoUrl.DatabaseName);
        }

        // Collection for Students
        public IMongoCollection<Student> Students => _database.GetCollection<Student>("Students");

        // --- ADD THIS LINE ---
        // Collection for Teachers
        public IMongoCollection<Teacher> Teachers => _database.GetCollection<Teacher>("Teachers");
    }
}