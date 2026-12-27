// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Text.Json;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.UI.Xaml.View.Dialog;
using Snap.Hutao.Extended.Web.Hoyolab.Passport;

namespace Snap.Hutao.Extended.Service.User;

[Service(ServiceLifetime.Transient, typeof(IUserVerificationService))]
public sealed partial class UserVerificationService : IUserVerificationService
{
    private static readonly JsonSerializerOptions CompactJsonOptions = JsonOptions.CreateCompact();

    private readonly IContentDialogFactory contentDialogFactory;
    private readonly JsonSerializerOptions jsonOptions;
    private readonly IServiceProvider serviceProvider;

    [GeneratedConstructor]
    public partial UserVerificationService(IServiceProvider serviceProvider);

    public async ValueTask<bool> TryVerifyAsync(IVerifyProvider provider, string? rawRisk, bool isOversea, CancellationToken token = default)
    {
        if (string.IsNullOrEmpty(rawRisk))
        {
            return false;
        }

        Risk? risk = JsonSerialize.Deserialize<Risk>(rawRisk, jsonOptions);
        ArgumentNullException.ThrowIfNull(risk?.VerifyString);

        RiskVerify? riskVerify = JsonSerialize.Deserialize<RiskVerify>(risk.VerifyString, jsonOptions);
        ArgumentNullException.ThrowIfNull(riskVerify);

        using (IServiceScope scope = serviceProvider.CreateScope())
        {
            UserAccountVerificationDialog verificationDialog = await contentDialogFactory
                .CreateInstanceAsync<UserAccountVerificationDialog>(scope.ServiceProvider)
                .ConfigureAwait(false);

            if (await verificationDialog.TryValidateAsync(riskVerify.Ticket, isOversea).ConfigureAwait(false))
            {
                risk.VerifyString = default;
                provider.Verify = JsonSerialize.Serialize(risk, CompactJsonOptions); // newline-less string is required
                return true;
            }

            return false;
        }
    }
}