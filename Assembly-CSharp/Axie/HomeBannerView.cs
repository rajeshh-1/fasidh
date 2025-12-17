using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B47 RID: 2887
	public class HomeBannerView : MonoBehaviour
	{
		// Token: 0x06006ACE RID: 27342 RVA: 0x000E02EC File Offset: 0x000DE4EC
		private void Awake()
		{
			this.cellPrefab.gameObject.SetActive(false);
			if (this.GetBannerData())
			{
				this.ShowBanners();
			}
		}

		// Token: 0x06006ACF RID: 27343 RVA: 0x000E030D File Offset: 0x000DE50D
		private void OnDestroy()
		{
			if (!Main.quitting)
			{
				Runner.StopCoroutine(this.coroutineCarousel, null);
			}
		}

		// Token: 0x06006AD0 RID: 27344 RVA: 0x000E0324 File Offset: 0x000DE524
		private bool GetBannerData()
		{
			this.banners = (from banner in (from banner in HttpConstants.Current.homeBanners
			where banner.enable
			select banner).Where(new Func<Env.HomeBanner, bool>(this.IsBannerTimeValid)).Where(new Func<Env.HomeBanner, bool>(this.IsBannerMatchLanguage))
			orderby banner.priority
			select banner).ToList<Env.HomeBanner>();
			return this.banners != null && this.banners.Count != 0;
		}

		// Token: 0x06006AD1 RID: 27345 RVA: 0x000E03C8 File Offset: 0x000DE5C8
		private void ShowBanners()
		{
			Utils.ShowCachedViews<Env.HomeBanner, HomeBannerCellView>(this.cellPrefab, this.banners, this.bannerCells, delegate(HomeBannerCellView view, Env.HomeBanner banner)
			{
				view.name = "Cell_" + banner.id;
				view.Setup(banner);
			});
		}

		// Token: 0x06006AD2 RID: 27346 RVA: 0x000E0400 File Offset: 0x000DE600
		private bool IsBannerTimeValid(Env.HomeBanner banner)
		{
			DateTime utcNow = DateTime.UtcNow;
			return banner.startDate <= utcNow && utcNow <= banner.endDate;
		}

		// Token: 0x06006AD3 RID: 27347 RVA: 0x000E0430 File Offset: 0x000DE630
		private bool IsBannerMatchLanguage(Env.HomeBanner banner)
		{
			if (banner.languages.IsNullOrEmpty<string>())
			{
				return true;
			}
			LanguageCode currentLanguageCode = Locator<L10NSystem>.Instance.CurrentLanguageCode;
			return banner.languages.Contains(currentLanguageCode.ToString());
		}

		// Token: 0x04002AE6 RID: 10982
		[SerializeField]
		private CanvasGroup canvasGroup;

		// Token: 0x04002AE7 RID: 10983
		[SerializeField]
		private HomeBannerCellView cellPrefab;

		// Token: 0x04002AE8 RID: 10984
		private List<Env.HomeBanner> banners = new List<Env.HomeBanner>();

		// Token: 0x04002AE9 RID: 10985
		private List<HomeBannerCellView> bannerCells = new List<HomeBannerCellView>();

		// Token: 0x04002AEA RID: 10986
		private Coroutine coroutineCarousel;
	}
}
