using eMoneyXAnalysis.AnalysisRepo;
using eMoneyXAuthen.MoneyXAuthenRepo;
using eMoneyXDataAccess.DataAccess;
using eMoneyXExpense.MoneyXExpenseRepo;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddScoped<IMoneyXAuthen, MoneyXAuthen>();
builder.Services.AddScoped<IMoneyXDataAccess, MoneyXDataAccess>();

// Register repository classes
builder.Services.AddScoped<IMoneyXExpense, MoneyXExpense>();
builder.Services.AddScoped<IMoneyXCurrency, MoneyXCurrency>();
builder.Services.AddScoped<IMoneyXExpenseCategory, MoneyXExpenseCategory>();
builder.Services.AddScoped<IMoneyXAnalysis, MoneyXAnalysis>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
