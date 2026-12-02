using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using SkyTrade.Models;
using SkyTrade.Services;
using AutoMapper;
using Coflnet.Sky.Filter;

namespace SkyTrade.Controllers
{
    [ApiController]
    [Route("api/Trades")]
    public class TradeController
    {
        private const int MaxPageSize = 100;
        private const int MaxPage = 1000;

        private readonly IDBService _dbService;
        private readonly IMapper _mapper;

        public TradeController(IDBService dbService, IMapper mapper)
        {
            _dbService = dbService;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("GetTrades")]
        public async Task<IEnumerable<TradeRequestDTO>> GetMax([Range(1, MaxPageSize)] int max = 20, [Range(0, MaxPage)] int page = 0)
        {
            IEnumerable<DbTradeRequest> dbTradeRequests = await _dbService.GetDbItems(max, page);
            return _mapper.Map<IEnumerable<TradeRequestDTO>>(dbTradeRequests);
        }

        [HttpGet]
        [Route("GetTradesByFilters")]
        public async Task<IEnumerable<TradeRequestDTO>> GetByFilters([FromQuery] Dictionary<string, string> filters, [Range(1, MaxPageSize)] int max = 20, [Range(0, MaxPage)] int page = 0)
        {
            if (filters.ContainsKey("max"))
                filters.Remove("max");

            if(filters.ContainsKey("page"))
                filters.Remove("page");
            IEnumerable<DbTradeRequest> dbTradeRequests = await _dbService.GetDbItemsByFilters(filters, max, page);
            return _mapper.Map<IEnumerable<TradeRequestDTO>>(dbTradeRequests);
        }

        [HttpGet]
        [Route("TradesByUser")]
        public async Task<IEnumerable<TradeRequestDTO>> GetByUser(string userId, [Range(1, MaxPageSize)] int max = 20, [Range(0, MaxPage)] int page = 0)
        {
            IEnumerable<DbTradeRequest> dbTradeRequests = await _dbService.GetDbItemsByUser(userId, max, page);
            return _mapper.Map<IEnumerable<TradeRequestDTO>>(dbTradeRequests);
        }

        [HttpPost]
        [Route("InsertTrades")]
        public async Task Insert(TradeRequestDTO[] tradeRequestDTO)
        {
            await _dbService.InsertDbItems(tradeRequestDTO);
        }

        [HttpDelete]
        [Route("trade/{userId}/{id}")]
        public async Task Delete(string userId, long id)
        {
            //TODO Validate parameters
            await _dbService.DeleteTrade(userId,id);
        }

    }
}
