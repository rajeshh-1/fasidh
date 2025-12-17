using System;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020009EF RID: 2543
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class NewsService : UnitySingleton<NewsService>
	{
		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06006376 RID: 25462 RVA: 0x000C5F3A File Offset: 0x000C413A
		public UnityEvent ChangedEvent { get; } = new UnityEvent();

		// Token: 0x06006377 RID: 25463 RVA: 0x000C5F44 File Offset: 0x000C4144
		public void Fetch(Action<NewsData> callback)
		{
			GameServerAPI.Dispatch(FluxActions.GetNews(0, 50), delegate(FluxAction action)
			{
				if (action.error == null)
				{
					this.newsData = (JsonConvert.DeserializeObject<NewsData>(action.response) ?? new NewsData());
					this.newsData.items.Sort((NewsInfo x, NewsInfo y) => x.id.CompareTo(y.id));
					foreach (NewsInfo newsInfo in this.newsData.items)
					{
						UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(newsInfo.banner, null, "news");
					}
					Action<NewsData> callback2 = callback;
					if (callback2 != null)
					{
						callback2(this.newsData);
					}
				}
				else
				{
					Action<NewsData> callback3 = callback;
					if (callback3 != null)
					{
						callback3(new NewsData());
					}
				}
				this.ChangedEvent.Invoke();
			});
		}

		// Token: 0x06006378 RID: 25464 RVA: 0x000C5F7E File Offset: 0x000C417E
		public bool FeatureAvailable()
		{
			return !HttpConstants.Current.featureSetting.IsHidden("feature_news");
		}

		// Token: 0x06006379 RID: 25465 RVA: 0x000C5F99 File Offset: 0x000C4199
		public bool HasUnread()
		{
			if (this.FeatureAvailable())
			{
				return this.newsData.items.Any((NewsInfo x) => !NewsService.IsRead(x));
			}
			return false;
		}

		// Token: 0x0600637A RID: 25466 RVA: 0x000C5FD4 File Offset: 0x000C41D4
		public int GetUnreadCount()
		{
			if (this.FeatureAvailable())
			{
				return this.newsData.items.Count((NewsInfo e) => !NewsService.IsRead(e));
			}
			return 0;
		}

		// Token: 0x0600637B RID: 25467 RVA: 0x000C600F File Offset: 0x000C420F
		public static bool IsRead(NewsInfo info)
		{
			return Locator<DataSystem>.Instance.Get<UserNewsData>(null).viewedNewIds.Contains(info.id);
		}

		// Token: 0x0600637C RID: 25468 RVA: 0x000C602C File Offset: 0x000C422C
		public static void SetReadIfNot(NewsInfo info)
		{
			UserNewsData userNewsData = Locator<DataSystem>.Instance.Get<UserNewsData>(null);
			userNewsData.viewedNewIds.Add(info.id);
			userNewsData.MarkDirty();
			UnitySingleton<NewsService>.instance.ChangedEvent.Invoke();
		}

		// Token: 0x040025A6 RID: 9638
		public NewsData newsData = new NewsData();
	}
}
