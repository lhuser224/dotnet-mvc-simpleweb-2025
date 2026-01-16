using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using static FNHouseChoreShop.Identity.Address;

namespace FNHouseChoreShop.AddressAPI
{
    public class AddressService
    {
        private readonly HttpClient _httpClient;

        public AddressService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://provinces.open-api.vn/api/")
            };
        }

        public async Task<List<ProvinceApiDto>> GetProvinces()
        {
            var response = await _httpClient.GetAsync("?depth=1");
            return await response.Content.ReadAsAsync<List<ProvinceApiDto>>();
        }

        public async Task<List<DistrictApiDto>> GetDistricts(string provinceCode)
        {
            var response = await _httpClient.GetAsync($"p/{provinceCode}?depth=2");
            var data = await response.Content.ReadAsAsync<ProvinceApiDto>();
            return data.districts;
        }

        public async Task<List<WardApiDto>> GetWards(string districtCode)
        {
            var response = await _httpClient.GetAsync($"d/{districtCode}?depth=2");
            var data = await response.Content.ReadAsAsync<DistrictApiDto>();
            return data.wards;
        }
    }
}