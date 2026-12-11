using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get All Assets

        public GetAllAssetsOptions GetAllAssetsOptions { get; } = new GetAllAssetsOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedAsset[]>> IGetAllAssets.GetAllAssetsAsync(GetAssetsRequest request, CancellationToken ct)
            => await GetAllAssetsAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedAsset[]>> GetAllAssetsAsync(GetAssetsRequest request, CancellationToken ct)
        {
            var validationError = GetAllAssetsOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedAsset[]>(Exchange, validationError);

            var result = await _api.ExchangeData.GetAssetsAsync(ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, result.Data.Select(MapAsset).ToArray()) : HttpResult.Fail<SharedAsset[]>(result);
        }

        #endregion

        #region Get Asset

        public GetAssetOptions GetAssetOptions { get; } = new GetAssetOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedAsset>> IGetAsset.GetAssetAsync(GetAssetRequest request, CancellationToken ct)
            => await GetAssetAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedAsset>> GetAssetAsync(GetAssetRequest request, CancellationToken ct)
        {
            var validationError = GetAssetOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedAsset>(Exchange, validationError);

            var result = await _api.ExchangeData.GetAssetsAsync(ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedAsset>(result);

            var asset = result.Data.FirstOrDefault(x => string.Equals(x.Asset, request.Asset, StringComparison.OrdinalIgnoreCase));
            return asset == null ? HttpResult.Fail<SharedAsset>(Exchange, ArgumentError.Invalid(nameof(request.Asset), "Unknown asset")) : HttpResult.Ok(result, MapAsset(asset));
        }

        #endregion

        private static SharedAsset MapAsset(CoinbaseDerivativesAsset asset)
            => new SharedAsset(asset.Asset)
            {
                FullName = asset.CurrencyLong
            };
    }
}
