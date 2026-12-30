using System;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.Afstandsbediening;

/// <summary>Meldt de plug-in aan bij Jellyfin.</summary>
public class Plugin : BasePlugin<BasePluginConfiguration>
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
    }

    public override string Name => "Afstandsbediening";

    public override Guid Id => Guid.Parse("7c1f5b0e-3a52-4d0b-9a7e-5f2d8c64e1b9");

    public override string Description => "Bedien Jellyfin op je laptop of tv met je telefoon. Open /remote op je telefoon en /tv op je laptop.";
}

/// <summary>Start het onderdeel dat open laptops terugvindt na een herstart.</summary>
public class Registrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
        => serviceCollection.AddHostedService<LaptopTerugvinden>();
}
