using System.Collections.Concurrent;
using System.Reflection;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.ContinueWatching.Core;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.TV;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Querying;

namespace Jellyfin.Plugin.ContinueWatching.Tests;

/// <summary>
/// Jellyfin only loads some fields (provider IDs, and the external links built from
/// them) when the item query itself asks for them. Asking when the DTOs are built is
/// too late: the fields come back empty.
/// </summary>
public class RowQueryOptionsTests
{
    [Fact]
    public async Task RowItemsAreLoadedWithTheCallersFields_AndHistoryStaysLean()
    {
        var itemQueries = new ConcurrentBag<InternalItemsQuery>();
        var nextUpOptions = new ConcurrentBag<DtoOptions>();

        var library = Fake<ILibraryManager>((method, args) =>
        {
            Assert.Equal(nameof(ILibraryManager.GetItemList), method.Name);
            itemQueries.Add(Assert.IsType<InternalItemsQuery>(args[0]));
            return new List<BaseItem>();
        });
        var tv = Fake<ITVSeriesManager>((method, args) =>
        {
            Assert.Equal(nameof(ITVSeriesManager.GetNextUp), method.Name);
            nextUpOptions.Add(args.OfType<DtoOptions>().Single());
            return new QueryResult<BaseItem>([]);
        });
        var userData = Fake<IUserDataManager>((_, _) => new Dictionary<Guid, UserItemData>());
        var dto = Fake<IDtoService>((_, _) => Array.Empty<BaseItemDto>());

        var store = new HiddenStore(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")));
        var service = new ContinueWatchingService(library, tv, userData, dto, store);
        var requested = new DtoOptions(false) { Fields = [ItemFields.ProviderIds, ItemFields.ExternalUrls] };

        await service.GetRowAsync(new User("viewer", "auth", "reset"), 20, requested);

        var resume = Assert.Single(itemQueries, q => q.IsResumable == true);
        Assert.True(resume.DtoOptions.ContainsField(ItemFields.ProviderIds), "Resume must load the requested fields");
        Assert.True(
            Assert.Single(nextUpOptions).ContainsField(ItemFields.ProviderIds),
            "Next Up must load the requested fields");

        // Up to 500 episodes that are only read for their dates, never returned.
        var history = Assert.Single(itemQueries, q => q.IsResumable != true);
        Assert.Empty(history.DtoOptions.Fields);
    }

    private static T Fake<T>(Func<MethodInfo, object?[], object?> answer)
        where T : class
    {
        var proxy = DispatchProxy.Create<T, Recorder>();
        ((Recorder)(object)proxy).Answer = answer;
        return proxy;
    }

    public class Recorder : DispatchProxy
    {
        public Func<MethodInfo, object?[], object?> Answer { get; set; } = (_, _) => null;

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            Answer(targetMethod!, args ?? []);
    }
}
