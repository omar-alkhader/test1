using WebApplication1.services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IUsserService, UserService>();
var app = builder.Build();

// Configure the HTTP request pipelin