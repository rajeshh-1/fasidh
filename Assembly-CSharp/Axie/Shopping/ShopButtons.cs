using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012D3 RID: 4819
	public class ShopButtons : MonoBehaviour
	{
		// Token: 0x06008D1C RID: 36124 RVA: 0x0014E0EA File Offset: 0x0014C2EA
		private void Awake()
		{
			this.cellPrefab.SafeActive(false);
			if (this.GetBannerData())
			{
				this.ShowBanners();
			}
		}

		// Token: 0x06008D1D RID: 36125 RVA: 0x0014E108 File Offset: 0x0014C308
		private void ShowBanners()
		{
			List<Env.HomeBanner> list = new List<Env.HomeBanner>(this.banners);
			list.Reverse();
			Utils.ShowCachedViews<Env.HomeBanner, ShopBannerCellView>(this.cellPrefab, list, this.bannerCells, delegate(ShopBannerCellView view, Env.HomeBanner banner)
			{
				view.name = "Cell_" + banner.id;
				view.Setup(banner);
				view.transform.SetAsFirstSibling();
			});
		}

		// Token: 0x06008D1E RID: 36126 RVA: 0x0014E158 File Offset: 0x0014C358
		private bool GetBannerData()
		{
			this.banners = new List<Env.HomeBanner>();
			if (HttpConstants.Current.common.enableShop)
			{
				foreach (Shop shop in UnitySingleton<ShopService>.instance.shopsData.Items)
				{
					Env.HomeBanner item = new Env.HomeBanner
					{
						id = shop.id,
						backgroundImage = shop.banner,
						actionType = Env.HomeBanner.ActionType.GotoPath,
						enable = true,
						mainImage = shop.icon,
						title1 = shop.name,
						actionData = ShopUtility.GetActionData(shop.id)
					};
					if (ShopUtility.IsSupported_OS(shop.osDisplays))
					{
						this.banners.Add(item);
					}
				}
			}
			return this.banners != null && this.banners.Count != 0;
		}

		// Token: 0x04004380 RID: 17280
		public ShopBannerCellView cellPrefab;

		// Token: 0x04004381 RID: 17281
		private List<Env.HomeBanner> banners = new List<Env.HomeBanner>();

		// Token: 0x04004382 RID: 17282
		private readonly List<ShopBannerCellView> bannerCells = new List<ShopBannerCellView>();

		// Token: 0x04004383 RID: 17283
		private Coroutine coroutineCarousel;
	}
}
