using GalleryWeb.Components;
using GalleryBusiness;
using GalleryRepositories;
using GalleryDataAccess;
using Microsoft.EntityFrameworkCore;
using GalleryWeb;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// DB Context
var connectionString = builder.Configuration.GetConnectionString("LibraryConnection") ?? throw new InvalidOperationException("Connection string 'LibraryConnection' not found.");
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBorrowRecordRepository, BorrowRecordRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();

// Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<BorrowService>();
builder.Services.AddScoped<AppState>();

var app = builder.Build();

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    context.Database.EnsureCreated();
    
    // Seed initial users if none exist
    if (!context.Users.Any())
    {
        context.Users.AddRange(new List<User>
        {
            new User { FullName = "System Admin", Email = "admin@fpt.edu.vn", Password = "123", Role = "Admin" },
            new User { FullName = "John Student", Email = "student@fpt.edu.vn", Password = "123", Role = "Student" }
        });
        
        context.Books.AddRange(new List<Book>
        {
            new Book { Title = "C# in Depth", Author = "Jon Skeet", Category = "Programming", ISBN = "9781617294532", Quantity = 5 },
            new Book { Title = "Clean Code", Author = "Robert C. Martin", Category = "Software Engineering", ISBN = "9780132350884", Quantity = 3 },
            new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Category = "Software Engineering", ISBN = "9780135957059", Quantity = 2 }
        });
        
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
