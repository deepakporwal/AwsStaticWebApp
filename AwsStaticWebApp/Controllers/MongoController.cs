using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AwsStaticWebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MongoController : ControllerBase
    {
        private readonly IMongoDatabase _database;

        public MongoController(IMongoDatabase database)
        {
            _database = database;
        }

        // GET: api/mongo/collections
        [HttpGet("collections")]
        public async Task<IActionResult> GetCollections()
        {
            var names = await _database.ListCollectionNames().ToListAsync();
            return Ok(names);
        }

        // GET: api/mongo/collections/{collectionName}?limit=100
        [HttpGet("collections/{collectionName}")]
        public async Task<IActionResult> GetCollectionDocuments(string collectionName, [FromQuery] int limit = 100)
        {
            var collectionNames = await _database.ListCollectionNames().ToListAsync();
            if (!collectionNames.Contains(collectionName))
                return NotFound(new { error = "Collection not found" });

            var collection = _database.GetCollection<BsonDocument>(collectionName);
            var docs = await collection.Find(FilterDefinition<BsonDocument>.Empty).Limit(limit).ToListAsync();

            // Convert documents to a single JSON array string and return with application/json content type.
            var json = "[" + string.Join(",", docs.Select(d => d.ToJson())) + "]";
            return Content(json, "application/json");
        }
    }
}
