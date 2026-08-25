using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Motor.Inquiry.Application.Common.Models;
using Motor.Inquiry.Application.DTOs.External;
using Motor.Inquiry.Application.Resources;
using Motor.Inquiry.Application.ServiceContracts;
using Motor.Inquiry.Infrastructure.Options;
using System.Net.Http.Json;


namespace Motor.Inquiry.Infrastructure.ExternalServices
{
    public class YaqeenGateway(HttpClient httpClient, IOptions<YaqeenEndpointOptions> options, IStringLocalizer<SharedResources> localizer) : IYaqeenGateway
    {
        private readonly YaqeenEndpointOptions _endpointOptions = options.Value;
        public async Task<YaqeenCitizenResponseDto> GetCitizenDetailsAsync(YaqeenCitizenRequestDto yaqeenCitizenRequest, CancellationToken cancellationToken)
        {
            var response = await httpClient.PostAsJsonAsync(_endpointOptions.ValidateCitizenEndpoint, yaqeenCitizenRequest, cancellationToken);


            return await response.ReadOrThrowAsync<YaqeenCitizenResponseDto>(
                localizer,
                badRequestMessage: localizer["InvalidCitizen"].Value,
                cancellationToken: cancellationToken);
        }


        public async Task<List<YaqeenAddressResponseDto>> GetAddressesAsync(string nationalId, CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"{_endpointOptions.AddressByNationalIdEndpoint}{nationalId}/Addresses", cancellationToken);

            return await response.ReadOrThrowAsync<List<YaqeenAddressResponseDto>>(
                localizer,
                notFoundMessage: localizer["AddressNotFound"].Value, 
                cancellationToken: cancellationToken);
        }

        public async Task<YaqeenVehicleResponseDto> GetVehicleDetailsBySequenceNumberAsync(string sequenceNumber, CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"{_endpointOptions.VehicleBySequenceNumberEndpoint}{sequenceNumber}", cancellationToken);

            return await response.ReadOrThrowAsync<YaqeenVehicleResponseDto>(
                localizer,
                notFoundMessage: localizer["VehicleNotFoundBySequence"].Value,
                cancellationToken: cancellationToken
                );
        }

        public async Task<YaqeenVehicleResponseDto> GetVehicleDetailsByPlateAsync(string plateNumbers, string plateLetters, CancellationToken cancellationToken)
        {
            var queryString = $"?PlateNumbers={plateNumbers}&PlateLetters={plateLetters}";
            var response = await httpClient.GetAsync($"{_endpointOptions.VehicleByPlateEndpoint}{queryString}", cancellationToken);

            return await response.ReadOrThrowAsync<YaqeenVehicleResponseDto>(
                localizer,
                notFoundMessage: localizer ["VehicleNotFoundByPlate"].Value,
                cancellationToken: cancellationToken
                );
        }
    }
}
