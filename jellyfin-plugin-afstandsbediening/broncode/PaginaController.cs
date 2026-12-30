using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Afstandsbediening;

/// <summary>
/// Levert de twee pagina's. Ze bevatten geen gegevens: inloggen en bedienen
/// loopt via de gewone Jellyfin-API, met de rechten van de gebruiker.
/// </summary>
[ApiController]
[AllowAnonymous]
[ApiExplorerSettings(IgnoreApi = true)]
public class PaginaController : ControllerBase
{
    /// <summary>De afstandsbediening, voor op de telefoon.</summary>
    [HttpGet("/remote")]
    public ActionResult Remote() => Bestand("remote.html", "text/html; charset=utf-8");

    /// <summary>De startpagina voor de laptop aan de tv.</summary>
    [HttpGet("/tv")]
    public ActionResult Tv() => Bestand("tv.html", "text/html; charset=utf-8");

    /// <summary>Het icoon voor het beginscherm van de telefoon.</summary>
    [HttpGet("/remote/icoon.png")]
    public ActionResult Icoon() => Bestand("icoon.png", "image/png");

    private ActionResult Bestand(string naam, string type)
    {
        var stream = typeof(PaginaController).Assembly.GetManifestResourceStream(naam);
        if (stream is null)
        {
            return NotFound();
        }

        // Altijd even navragen, zodat een nieuwe versie van de plug-in meteen zichtbaar is.
        Response.Headers.CacheControl = "no-cache";
        return File(stream, type);
    }
}
