using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using BlogApi.Models;
using Swashbuckle.AspNetCore.Filters;
using MongoDB.Bson;

var builder = WebApplication.CreateBuilder(args);

// MongoDB Configuration
// Step 1: Read MongoDB settings from appsettings.json
// The settings include connection string, database name, and collection name
var mongoDBSettings = builder.Configuration.GetSection("MongoDBSettings").Get<MongoDBSettings>();

// Step 2: Create MongoDB client instance
// The MongoClient is thread-safe and can be reused across the application
// Connection string format: mongodb://localhost:27017 or mongodb+srv://username:password@cluster.mongodb.net
var mongoClient = new MongoClient(mongoDBSettings?.ConnectionString);

// Step 3: Get database reference
// If the database doesn't exist, MongoDB will create it automatically when first used
var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings?.DatabaseName);

// Step 4: Get collection reference
// Collections in MongoDB are similar to tables in relational databases
// The generic parameter BlogPost specifies the type of documents stored in this collection
var blogPostsCollection = mongoDatabase.GetCollection<BlogPost>(mongoDBSettings?.BlogPostsCollectionName);

// Add Swagger service
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Blog API", Version = "v1" });
    c.ExampleFilters();
});

builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();

// Add CORS service
builder.Services.AddCors(options =>
{
    // Configure default CORS policy
    options.AddDefaultPolicy(builder =>
    {
        // Allow requests only from the frontend running on port 5173
        builder.WithOrigins("http://localhost:5173")
               // Allow any HTTP method (GET, POST, PUT, DELETE, etc.)
               .AllowAnyMethod()
               // Allow any request headers
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Enable CORS middleware, must be enabled before other middleware
app.UseCors(builder =>
{
    builder.WithOrigins("http://localhost:5173")
           .AllowAnyMethod()
           .AllowAnyHeader()
           .AllowCredentials();
});

// Configure Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blog API V1");
    });
}

// API Endpoints:

// GET /api/blog - Retrieve all blog posts
app.MapGet("/api/blog", async () =>
{
    var posts = await blogPostsCollection.Find(_ => true).ToListAsync();
    return Results.Ok(posts);
})
.WithName("GetAllBlogPosts")
.WithOpenApi();

// GET /api/blog/{id} - Retrieve a specific blog post by ID
app.MapGet("/api/blog/{id}", async (string id) =>
{
    var post = await blogPostsCollection.Find(p => p.Id == id).FirstOrDefaultAsync();
    return post is not null ? Results.Ok(post) : Results.NotFound();
})
.WithName("GetBlogPostById")
.WithOpenApi();

// POST /api/blog - Create a new blog post
app.MapPost("/api/blog", async (string title, string content, string author) =>
{
    var newPost = new BlogPost
    {
        Id = ObjectId.GenerateNewId().ToString(),
        Title = title,
        Content = content,
        Author = author,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    await blogPostsCollection.InsertOneAsync(newPost);
    return Results.Created($"/api/blog/{newPost.Id}", newPost);
})
.WithName("CreateBlogPost")
.WithOpenApi();

// PUT /api/blog/{id} - Update an existing blog post
app.MapPut("/api/blog/{id}", async (string id, string title, string content, string author) =>
{
    var filter = Builders<BlogPost>.Filter.Eq(p => p.Id, id);
    var update = Builders<BlogPost>.Update
        .Set(p => p.Title, title)
        .Set(p => p.Content, content)
        .Set(p => p.Author, author)
        .Set(p => p.UpdatedAt, DateTime.UtcNow);

    var result = await blogPostsCollection.UpdateOneAsync(filter, update);
    return result.MatchedCount > 0 ? Results.NoContent() : Results.NotFound();
})
.WithName("UpdateBlogPost")
.WithOpenApi();

// DELETE /api/blog/{id} - Delete a blog post
app.MapDelete("/api/blog/{id}", async (string id) =>
{
    var result = await blogPostsCollection.DeleteOneAsync(p => p.Id == id);
    return result.DeletedCount > 0 ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteBlogPost")
.WithOpenApi();

app.Run();
