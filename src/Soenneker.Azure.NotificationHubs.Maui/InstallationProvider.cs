using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using Soenneker.Azure.NotificationHubs.Maui.Abstract;

namespace Soenneker.Azure.NotificationHubs.Maui;

/// <inheritdoc cref="IAzureNotificationHubMauiInstallationProvider" />
internal sealed class InstallationProvider : IAzureNotificationHubMauiInstallationProvider
{
    private readonly IAzureNotificationHubMauiInstallationIdProvider _installationIdProvider;
    private readonly IAzureNotificationHubMauiPushChannelProvider _pushChannelProvider;
    private readonly IOptions<AzureNotificationHubsMauiOptions> _options;

    public InstallationProvider(
        IAzureNotificationHubMauiInstallationIdProvider installationIdProvider,
        IAzureNotificationHubMauiPushChannelProvider pushChannelProvider,
        IOptions<AzureNotificationHubsMauiOptions> options)
    {
        _installationIdProvider = installationIdProvider;
        _pushChannelProvider = pushChannelProvider;
        _options = options;
    }

    public async ValueTask<AzureNotificationHubMauiInstallation> GetCurrentInstallation(CancellationToken cancellationToken = default)
    {
        string installationId = await _installationIdProvider.GetInstallationId(cancellationToken).ConfigureAwait(false);
        AzureNotificationHubMauiPushChannel channel = await _pushChannelProvider.GetPushChannel(cancellationToken).ConfigureAwait(false);

        IAppInfo app = AppInfo.Current;
        IDeviceInfo device = DeviceInfo.Current;
        var metadata = new Dictionary<string, string>(_options.Value.Metadata, System.StringComparer.Ordinal);

        return new AzureNotificationHubMauiInstallation
        {
            InstallationId = installationId,
            Platform = channel.Platform,
            PushChannel = channel.PushChannel,
            AppIdentifier = app.PackageName,
            AppName = app.Name,
            AppVersion = app.VersionString,
            AppBuild = app.BuildString,
            DeviceManufacturer = device.Manufacturer,
            DeviceModel = device.Model,
            DeviceName = device.Name,
            DevicePlatform = device.Platform.ToString(),
            DeviceVersion = device.VersionString,
            DeviceIdiom = device.Idiom.ToString(),
            DeviceType = device.DeviceType.ToString(),
            Metadata = metadata
        };
    }
}
