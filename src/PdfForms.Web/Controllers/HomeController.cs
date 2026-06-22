using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PdfForms.Core.Sessions;
using PdfForms.Web.Models;
using PdfForms.Web.Services;

namespace PdfForms.Web.Controllers;

public class HomeController : Controller
{
    private readonly IBlankPdfCatalog _catalog;
    private readonly ISessionStore _store;

    public HomeController(IBlankPdfCatalog catalog, ISessionStore store)
    {
        _catalog = catalog;
        _store = store;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(new IndexViewModel
        {
            Blanks = _catalog.List(),
            Sessions = await _store.ListAsync(ct),
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
