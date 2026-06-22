using PdfForms.Core.Pdf;
using PdfForms.Core.Sessions;
using PdfForms.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Harness options (folders for blank PDFs and saved sessions).
var options = builder.Configuration.GetSection("PdfForms").Get<PdfFormsOptions>() ?? new PdfFormsOptions();
builder.Services.AddSingleton(options);

builder.Services.AddSingleton<IBlankPdfCatalog, BlankPdfCatalog>();

// Reusable PdfForms.Core services.
builder.Services.AddSingleton<IPdfFlattener, PdfSharpFlattener>();
builder.Services.AddSingleton<ISessionStore>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var dir = Path.IsPathRooted(options.SessionDir)
        ? options.SessionDir
        : Path.Combine(env.ContentRootPath, options.SessionDir);
    return new FileSessionStore(dir);
});

// Install the bundled-font resolver once for PdfSharp.
EmbeddedFontResolver.EnsureRegistered();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
