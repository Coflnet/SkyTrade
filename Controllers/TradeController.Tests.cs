using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.TestHost;
using Moq;
using NUnit.Framework;
using SkyTrade.Models;
using SkyTrade.Services;

namespace SkyTrade.Controllers;

public class TradeControllerTests
{
    [TestCase("", 20, 0, HttpStatusCode.OK)]
    [TestCase("&max=1&page=0", 1, 0, HttpStatusCode.OK)]
    [TestCase("&max=100&page=1000", 100, 1000, HttpStatusCode.OK)]
    [TestCase("&max=0", 0, 0, HttpStatusCode.BadRequest)]
    [TestCase("&max=101", 101, 0, HttpStatusCode.BadRequest)]
    [TestCase("&page=-1", 20, -1, HttpStatusCode.BadRequest)]
    [TestCase("&page=1001", 20, 1001, HttpStatusCode.BadRequest)]
    [TestCase("&max=100&page=2147483647", 100, int.MaxValue, HttpStatusCode.BadRequest)]
    public async Task ReadEndpointsValidatePagination(string query, int max, int page, HttpStatusCode expected)
    {
        var database = new Mock<IDBService>(MockBehavior.Strict);
        var empty = Array.Empty<DbTradeRequest>();
        database.Setup(db => db.GetDbItems(max, page)).ReturnsAsync(empty);
        database.Setup(db => db.GetDbItemsByFilters(It.IsAny<Dictionary<string, string>>(), max, page)).ReturnsAsync(empty);
        database.Setup(db => db.GetDbItemsByUser("test", max, page)).ReturnsAsync(empty);
        var mapper = new MapperConfiguration(config => config.CreateMap<DbTradeRequest, TradeRequestDTO>()).CreateMapper();

        using var host = await new HostBuilder().ConfigureWebHost(web => web.UseTestServer()
            .ConfigureServices(services =>
            {
                services.AddControllers().AddApplicationPart(typeof(TradeController).Assembly);
                services.AddSingleton(database.Object);
                services.AddSingleton(mapper);
            })
            .Configure(app =>
            {
                app.UseRouting();
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            })).StartAsync();
        using var client = host.GetTestClient();

        foreach (var endpoint in new[] { "GetTrades?", "GetTradesByFilters?", "TradesByUser?userId=test" })
        {
            using var response = await client.GetAsync($"/api/Trades/{endpoint}{query}");
            Assert.That(response.StatusCode, Is.EqualTo(expected), endpoint);
        }

        if (expected == HttpStatusCode.BadRequest)
            database.VerifyNoOtherCalls();
    }
}
