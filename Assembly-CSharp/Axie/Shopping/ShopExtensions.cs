using System;

namespace Axie.Shopping
{
	// Token: 0x020012E1 RID: 4833
	public static class ShopExtensions
	{
		// Token: 0x06008D62 RID: 36194 RVA: 0x0014F884 File Offset: 0x0014DA84
		public static string UniqueId(this Product product)
		{
			return product.tabID + "-" + product.id;
		}

		// Token: 0x06008D63 RID: 36195 RVA: 0x0014F89C File Offset: 0x0014DA9C
		public static bool IsNeverExpired(this Product product)
		{
			DateTime endTime = product.endTime;
			return endTime.Year < 2020;
		}

		// Token: 0x06008D64 RID: 36196 RVA: 0x0014F8C0 File Offset: 0x0014DAC0
		public static bool IsExpired(this Product product)
		{
			return !product.IsNeverExpired() && (product.endTime - DateTime.UtcNow).TotalSeconds <= 0.0;
		}

		// Token: 0x06008D65 RID: 36197 RVA: 0x0014F8FD File Offset: 0x0014DAFD
		public static bool IsSelling(this Product product)
		{
			return product.startTime < DateTime.UtcNow & !product.IsExpired();
		}

		// Token: 0x06008D66 RID: 36198 RVA: 0x0014F919 File Offset: 0x0014DB19
		public static bool IsRemaining(this Product product)
		{
			return product.buyLimit == 0 || product.remaining > 0;
		}

		// Token: 0x06008D67 RID: 36199 RVA: 0x0014F92E File Offset: 0x0014DB2E
		public static bool IsLimited(this Product product)
		{
			return product.buyLimitType != Product.LIMIT_TYPE__NO_LIMIT;
		}

		// Token: 0x06008D68 RID: 36200 RVA: 0x0014F940 File Offset: 0x0014DB40
		public static bool IsReachedLimit(this Product product)
		{
			return product.IsLimited() && !product.IsRemaining();
		}

		// Token: 0x06008D69 RID: 36201 RVA: 0x0014F955 File Offset: 0x0014DB55
		public static bool IsFree(this Product product)
		{
			return product.priceType == "free";
		}

		// Token: 0x06008D6A RID: 36202 RVA: 0x0014F967 File Offset: 0x0014DB67
		public static bool IsVisible(this ShopTab tabData)
		{
			return (ShopUtility.IsAnyProductAvailable(tabData.products) || !(tabData.behaviorWhenEmpty == "hide")) && ShopUtility.IsSupported_OS(tabData.osDisplays);
		}
	}
}
