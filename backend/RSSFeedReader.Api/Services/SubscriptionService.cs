using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionService
{
    private readonly List<Subscription> _subscriptions = new();

    public IReadOnlyCollection<Subscription> GetSubscriptions() => _subscriptions.AsReadOnly();

    public Subscription AddSubscription(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("URL must not be empty.", nameof(url));
        }

        var subscription = new Subscription
        {
            Url = url.Trim(),
            AddedAt = DateTime.UtcNow
        };

        _subscriptions.Add(subscription);
        return subscription;
    }
}
