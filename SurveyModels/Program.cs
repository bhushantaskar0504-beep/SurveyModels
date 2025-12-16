using Survey.BAL.Services;
using Survey.DATA.Data;
using Survey.DATA.Implementations;
using Survey.DATA.Repository;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DB Context
builder.Services.AddScoped<SqlDbContext>();

// ==========================
// REPOSITORIES
// ==========================
builder.Services.AddScoped<ISurveyRepository, SurveyRepository>();
builder.Services.AddScoped<ISectionRepository, SectionRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();

// ==========================
// SERVICES
// ==========================
builder.Services.AddScoped<SurveyService>();
builder.Services.AddScoped<SectionService>();
builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<OptionService>();
builder.Services.AddScoped<SurveyAttemptService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SurveyAttempt}/{action=Start}/{id?}");

app.Run();
