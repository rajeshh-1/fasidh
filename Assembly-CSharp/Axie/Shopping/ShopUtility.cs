using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012E0 RID: 4832
	public class ShopUtility
	{
		// Token: 0x06008D57 RID: 36183 RVA: 0x0014F4D9 File Offset: 0x0014D6D9
		public static string GetActionData(string shopId)
		{
			return "Panel:ShopView:" + shopId;
		}

		// Token: 0x06008D58 RID: 36184 RVA: 0x0014F4E8 File Offset: 0x0014D6E8
		public static bool IsAnyProductAvailable(List<Product> products)
		{
			DateTime utcNow = DateTime.UtcNow;
			using (List<Product>.Enumerator enumerator = products.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsSelling())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06008D59 RID: 36185 RVA: 0x0014F544 File Offset: 0x0014D744
		public static bool IsSupported_OS(List<string> osDisplays)
		{
			string item = "";
			if (osDisplays.IsNullOrEmpty<string>())
			{
				return false;
			}
			RuntimePlatform platform = Application.platform;
			switch (platform)
			{
			case RuntimePlatform.OSXEditor:
			case RuntimePlatform.WindowsEditor:
				break;
			case RuntimePlatform.OSXPlayer:
			case RuntimePlatform.WindowsPlayer:
				item = "pc";
				goto IL_66;
			case RuntimePlatform.OSXWebPlayer:
			case RuntimePlatform.OSXDashboardPlayer:
			case RuntimePlatform.WindowsWebPlayer:
			case (RuntimePlatform)6:
				goto IL_66;
			case RuntimePlatform.IPhonePlayer:
				item = "ios";
				goto IL_66;
			default:
				if (platform == RuntimePlatform.Android)
				{
					item = "android";
					goto IL_66;
				}
				if (platform != RuntimePlatform.LinuxEditor)
				{
					goto IL_66;
				}
				break;
			}
			return true;
			IL_66:
			return osDisplays.Contains(item);
		}

		// Token: 0x06008D5A RID: 36186 RVA: 0x0014F5BE File Offset: 0x0014D7BE
		public static ShopView.ProductSize GetProductSize(string frameSize)
		{
			if (frameSize == "regular")
			{
				return ShopView.ProductSize.Size_1x1;
			}
			if (frameSize == "feature_normal")
			{
				return ShopView.ProductSize.Size_1x2;
			}
			if (frameSize == "feature_compact")
			{
				return ShopView.ProductSize.Size_2x1;
			}
			return ShopView.ProductSize.Size_2x2;
		}

		// Token: 0x06008D5B RID: 36187 RVA: 0x0014F5EE File Offset: 0x0014D7EE
		public static bool HasNotification(Product product)
		{
			return true & product.IsSelling() & product.IsFree() & product.IsRemaining();
		}

		// Token: 0x06008D5C RID: 36188 RVA: 0x0014F608 File Offset: 0x0014D808
		public static bool HasNotification(ShopTab shopTab)
		{
			if (shopTab == null)
			{
				return false;
			}
			bool flag = false;
			bool flag2 = false;
			List<Product> products = shopTab.products;
			flag2 |= !UnitySingleton<ShopService>.instance.IsShowed(shopTab.id);
			foreach (Product product in products)
			{
				if (product.IsSelling())
				{
					flag2 |= ShopUtility.HasNotification(product);
					flag = true;
				}
			}
			return flag && flag2;
		}

		// Token: 0x06008D5D RID: 36189 RVA: 0x0014F68C File Offset: 0x0014D88C
		public static bool HasNotification(Shop shop)
		{
			if (shop == null)
			{
				return false;
			}
			bool flag = false;
			foreach (ShopTab shopTab in shop.tabs)
			{
				flag |= ShopUtility.HasNotification(shopTab);
			}
			return flag;
		}

		// Token: 0x06008D5E RID: 36190 RVA: 0x0014F6EC File Offset: 0x0014D8EC
		public static bool IsSameExpireTime(List<Product> products, ref DateTime endTime)
		{
			bool result = true;
			DateTime dateTime = DateTime.MinValue;
			foreach (Product product in products)
			{
				if (!product.IsNeverExpired())
				{
					endTime = product.endTime;
					if (dateTime == DateTime.MinValue)
					{
						dateTime = endTime;
					}
					else if (endTime.Year > 2020 && endTime != dateTime)
					{
						endTime = DateTime.MinValue;
						result = false;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06008D5F RID: 36191 RVA: 0x0014F790 File Offset: 0x0014D990
		public static bool IsSameResetTime(List<Product> products, ref DateTime resetTime)
		{
			bool result = true;
			resetTime = DateTime.MinValue;
			foreach (Product product in products)
			{
				DateTime resetTime2 = product.resetTime;
				if (resetTime == DateTime.MinValue)
				{
					resetTime = resetTime2;
				}
				else if (resetTime != resetTime2)
				{
					resetTime = DateTime.MinValue;
					result = false;
					break;
				}
			}
			return result;
		}

		// Token: 0x06008D60 RID: 36192 RVA: 0x0014F824 File Offset: 0x0014DA24
		public static bool IsAllLimited(List<Product> products)
		{
			using (List<Product>.Enumerator enumerator = products.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.buyLimitType != Product.LIMIT_TYPE__ACCOUNT)
					{
						return false;
					}
				}
			}
			return true;
		}
	}
}
