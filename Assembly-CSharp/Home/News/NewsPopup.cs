using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Home.News
{
	// Token: 0x02000133 RID: 307
	public class NewsPopup : BaseUIView
	{
		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x000173DD File Offset: 0x000155DD
		private static List<NewsInfo> newsInfos
		{
			get
			{
				return UnitySingleton<NewsService>.instance.newsData.items;
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000173EE File Offset: 0x000155EE
		private void Awake()
		{
			this.togglePrefab.SafeActive(false);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x000173FC File Offset: 0x000155FC
		protected override void OnShown()
		{
			this.toggles.ForEach(delegate(ToggleImageComp x)
			{
				x.RemoveAllListener();
			});
			Utils.ShowCachedViews<NewsInfo, ToggleImageComp>(this.togglePrefab, NewsPopup.newsInfos, this.toggles, delegate(ToggleImageComp comp, NewsInfo info)
			{
				comp.name = string.Format("news-{0}", info.id);
				comp.SetContent(I2L.SafeGet(info.tabName, info.tabName, null));
				comp.AddListener(delegate(bool isOn)
				{
					this.OnValueChange(info, isOn);
				});
			});
			NewsInfo defaultNews = NewsPopup.newsInfos.FirstOrDefault<NewsInfo>();
			using (IEnumerator<NewsInfo> enumerator = (from info in NewsPopup.newsInfos
			where !NewsService.IsRead(info)
			select info).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					NewsInfo defaultNews2 = enumerator.Current;
					defaultNews = defaultNews2;
				}
			}
			if (defaultNews != null)
			{
				this.toggles.First((ToggleImageComp x) => x.gameObject.activeInHierarchy && x.name == string.Format("news-{0}", defaultNews.id)).IsOn = true;
				this.OnValueChange(defaultNews, true);
			}
			if (NewsPopup.newsInfos.Count == 0)
			{
				this.title.SafeText(string.Empty);
				this.content.SafeText(string.Empty);
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00017538 File Offset: 0x00015738
		private void OnValueChange(NewsInfo info, bool isOn)
		{
			if (!isOn)
			{
				return;
			}
			this.title.SafeText(I2L.SafeGet(info.title, info.title, null));
			string text = I2L.SafeGet(info.content, info.content, null);
			text = TimestampUtils.ConvertTimestampToLocal(text, "news");
			this.content.SafeText(text);
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(info.banner, delegate(string _, Sprite sprite)
			{
				if (sprite == null || this.banner == null || base.gameObject == null)
				{
					return;
				}
				this.banner.SafeActive(sprite != null);
				this.banner.sprite = sprite;
			}, null);
			this.scrollRect.verticalNormalizedPosition = 1f;
			NewsService.SetReadIfNot(info);
		}

		// Token: 0x040004DF RID: 1247
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x040004E0 RID: 1248
		[SerializeField]
		private ToggleImageComp togglePrefab;

		// Token: 0x040004E1 RID: 1249
		[SerializeField]
		private TextMeshProUGUI title;

		// Token: 0x040004E2 RID: 1250
		[SerializeField]
		private TextMeshProUGUI content;

		// Token: 0x040004E3 RID: 1251
		[SerializeField]
		private Image banner;

		// Token: 0x040004E4 RID: 1252
		private readonly List<ToggleImageComp> toggles = new List<ToggleImageComp>();
	}
}
