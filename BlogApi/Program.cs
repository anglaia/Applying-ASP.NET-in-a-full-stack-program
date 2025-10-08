using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
using BlogApi.Models;

// Create a new web application builder
var builder = WebApplication.CreateBuilder(args);

// Add API explorer and Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Blog API", Version = "v1" });
});

// Build the application
var app = builder.Build();

// Configure Swagger middleware for development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blog API V1");
    });
}

// In-memory storage for blog posts
var blogPosts = new List<BlogPost>();

// API Endpoints:

// GET /api/blog - Retrieve all blog posts
app.MapGet("/api/blog", () => blogPosts)
   .WithName("GetAllBlogPosts")
   .WithOpenApi();

// GET /api/blog/{id} - Retrieve a specific blog post by ID
app.MapGet("/api/blog/{id}", (int id) => 
    blogPosts.FirstOrDefault(p => p.Id == id) is BlogPost post 
        ? Results.Ok(post) 
        : Results.NotFound())
   .WithName("GetBlogPostById")
   .WithOpenApi();

// POST /api/blog - Create a new blog post
app.MapPost("/api/blog", (string title, string content, string author) =>
{
    var newPost = new BlogPost
    {
        Id = blogPosts.Count + 1,
        Title = title,
        Content = content,
        Author = author,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    blogPosts.Add(newPost);
    return Results.Created($"/api/blog/{newPost.Id}", newPost);
})
.WithName("CreateBlogPost")
.WithOpenApi();

// PUT /api/blog/{id} - Update an existing blog post
app.MapPut("/api/blog/{id}", (int id, string title, string content, string author) =>
{
    var existingPost = blogPosts.FirstOrDefault(p => p.Id == id);
    if (existingPost == null) return Results.NotFound();
    
    var index = blogPosts.IndexOf(existingPost);
    blogPosts[index] = existingPost with 
    { 
        Title = title,
        Content = content,
        Author = author,
        UpdatedAt = DateTime.UtcNow
    };
    return Results.NoContent();
})
.WithName("UpdateBlogPost")
.WithOpenApi();

// DELETE /api/blog/{id} - Delete a blog post
app.MapDelete("/api/blog/{id}", (int id) =>
{
    var post = blogPosts.FirstOrDefault(p => p.Id == id);
    if (post == null) return Results.NotFound();
    
    blogPosts.Remove(post);
    return Results.NoContent();
})
.WithName("DeleteBlogPost")
.WithOpenApi();

// Run the application
app.Run();
