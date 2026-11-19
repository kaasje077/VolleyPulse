using DAL.Repo;
using Logic;
using Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

//Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
});

//Dependency Injection

//Logic
builder.Services.AddScoped<IEventLogic, EventLogic>();
builder.Services.AddScoped<IAttendanceLogic, AttendanceLogic>();
builder.Services.AddScoped<ITeamLogic, TeamLogic>();
builder.Services.AddScoped<IMemberLogic, MemberLogic>();

//DAL
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' ontbreekt.");

builder.Services.AddScoped<IEventRepository>(_ => new EventRepository(connectionString));
builder.Services.AddScoped<IAttendanceRepository>(_ => new AttendanceRepository(connectionString));
builder.Services.AddScoped<ITeamRepository>(_ => new TeamRepository(connectionString));
builder.Services.AddScoped<IMemberRepository>(_ => new MemberRepository(connectionString));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.UseSession();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
