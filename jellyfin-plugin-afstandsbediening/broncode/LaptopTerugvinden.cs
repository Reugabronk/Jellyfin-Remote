using System;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Session;
using MediaBrowser.Model.Session;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Afstandsbediening;

/// <summary>
/// Een webclient meldt alleen bij het laden dat hij op afstand te bedienen is, en Jellyfin
/// onthoudt dat alleen in het geheugen. Na een herstart van de server maakt een open webclient
/// wel weer verbinding, maar is hij onvindbaar tot je de pagina ververst. Dit vult die melding aan.
/// </summary>
public sealed class LaptopTerugvinden : IHostedService
{
    private static readonly string[] _webclients = ["Jellyfin Web", "Jellyfin Media Player", "Jellyfin Desktop"];

    private readonly ISessionManager _sessions;
    private readonly ILogger<LaptopTerugvinden> _logger;

    public LaptopTerugvinden(ISessionManager sessions, ILogger<LaptopTerugvinden> logger)
    {
        _sessions = sessions;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _sessions.SessionControllerConnected += BijVerbinding;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _sessions.SessionControllerConnected -= BijVerbinding;
        return Task.CompletedTask;
    }

    private void BijVerbinding(object? sender, SessionEventArgs e)
    {
        var sessie = e.SessionInfo;
        if (sessie.Capabilities?.SupportsMediaControl == true || Array.IndexOf(_webclients, sessie.Client) < 0)
        {
            return;
        }

        try
        {
            // Dezelfde mogelijkheden die de webclient zelf ook opgeeft.
            _sessions.ReportCapabilities(string.Empty, sessie.Id, new ClientCapabilities
            {
                PlayableMediaTypes = [MediaType.Audio, MediaType.Video],
                SupportsMediaControl = true,
                SupportedCommands =
                [
                    GeneralCommandType.MoveUp, GeneralCommandType.MoveDown, GeneralCommandType.MoveLeft, GeneralCommandType.MoveRight,
                    GeneralCommandType.PageUp, GeneralCommandType.PageDown, GeneralCommandType.Select, GeneralCommandType.Back,
                    GeneralCommandType.GoHome, GeneralCommandType.GoToSettings, GeneralCommandType.GoToSearch,
                    GeneralCommandType.VolumeUp, GeneralCommandType.VolumeDown, GeneralCommandType.Mute, GeneralCommandType.Unmute,
                    GeneralCommandType.ToggleMute, GeneralCommandType.SetVolume, GeneralCommandType.SetAudioStreamIndex,
                    GeneralCommandType.SetSubtitleStreamIndex, GeneralCommandType.SendString, GeneralCommandType.DisplayContent,
                    GeneralCommandType.DisplayMessage, GeneralCommandType.SetRepeatMode, GeneralCommandType.SetShuffleQueue,
                    GeneralCommandType.ChannelUp, GeneralCommandType.ChannelDown, GeneralCommandType.PlayMediaSource, GeneralCommandType.PlayTrailers
                ]
            });
            _logger.LogInformation("{Apparaat} is weer op afstand te bedienen", sessie.DeviceName);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Kon {Apparaat} niet opnieuw aanmelden", sessie.DeviceName);
        }
    }
}
