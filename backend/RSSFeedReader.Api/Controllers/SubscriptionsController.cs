using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SubscriptionsController : ControllerBase
{
    private readonly SubscriptionService _subscriptionService;

    public SubscriptionsController(SubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<Subscription>> GetSubscriptions()
    {
        return Ok(_subscriptionService.GetSubscriptions());
    }

    [HttpPost]
    public ActionResult<Subscription> AddSubscription([FromBody] CreateSubscriptionRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new { error = "The subscription URL is required." });
        }

        var subscription = _subscriptionService.AddSubscription(request.Url);
        return Created("/api/subscriptions", subscription);
    }
}

public sealed class CreateSubscriptionRequest
{
    public string Url { get; set; } = string.Empty;
}
