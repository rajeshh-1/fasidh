using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000EA9 RID: 3753
	public static class RuneInfoExt
	{
		// Token: 0x06007A26 RID: 31270 RVA: 0x0010F96C File Offset: 0x0010DB6C
		public static List<AxieClass> GetClasses(this RuneInfo info)
		{
			List<AxieClass> list = new List<AxieClass>();
			if (info.@class == AxieClass.None)
			{
				list.AddRange(GameDefines.AxieClasses);
			}
			else
			{
				list.Add(info.@class);
			}
			return list;
		}

		// Token: 0x06007A27 RID: 31271 RVA: 0x0010F9A3 File Offset: 0x0010DBA3
		public static bool IsCategory(this RuneInfo info, AxieClass @class)
		{
			return info.@class == @class;
		}

		// Token: 0x06007A28 RID: 31272 RVA: 0x0010F9AE File Offset: 0x0010DBAE
		public static bool IsNoneOrCategory(this RuneInfo info, AxieClass @class)
		{
			return info.@class == AxieClass.None || info.@class == @class;
		}

		// Token: 0x06007A29 RID: 31273 RVA: 0x0010F9C5 File Offset: 0x0010DBC5
		public static UpgradeRuneInfo GetUpgradeInfo(this RuneInfo info)
		{
			return Locators.DataSystem.Get<UpgradeRuneInfos>(null).Get(info.upgradeRefId);
		}

		// Token: 0x06007A2A RID: 31274 RVA: 0x0010F9E0 File Offset: 0x0010DBE0
		public static List<UserItem> GetUpgradeRequiredMaterials(this UpgradeRuneInfo upgradeRuneInfo)
		{
			List<UserItem> list = new List<UserItem>();
			if (upgradeRuneInfo == null)
			{
				return list;
			}
			string materialRequired = upgradeRuneInfo.materialRequired;
			ItemPackInfos itemPackInfos = Locators.DataSystem.Get<ItemPackInfos>(null);
			ItemPackInfo info;
			if (materialRequired.IsOk() && itemPackInfos.TryGet(materialRequired, out info))
			{
				foreach (ItemPackEntry itemPackEntry in info.GetDisplayableEntries().ToList<ItemPackEntry>())
				{
					list.Add(new UserItem
					{
						itemID = itemPackEntry.ItemId,
						quantity = itemPackEntry.minQuantity
					});
				}
			}
			return list;
		}

		// Token: 0x06007A2B RID: 31275 RVA: 0x0010FA8C File Offset: 0x0010DC8C
		public static bool IsBlockingScholar(this RuneInfo runeInfo)
		{
			bool isScholar = GameServerAPI.LoginState.payload.isScholar;
			if (!isScholar)
			{
				return false;
			}
			bool flag = runeInfo.GetUpgradeInfo().GetUpgradeRequiredMaterials().Any((UserItem e) => e.ItemId == "slp");
			return (runeInfo.Item().isNft || flag) && isScholar;
		}

		// Token: 0x06007A2C RID: 31276 RVA: 0x0010FAED File Offset: 0x0010DCED
		public static bool CanUpgrade(this RuneInfo info)
		{
			return info.GetUpgradeInfo() != null;
		}

		// Token: 0x06007A2D RID: 31277 RVA: 0x0010FAF8 File Offset: 0x0010DCF8
		public static string GetRarityText(this RuneInfo runeInfo)
		{
			Rarity rarity = runeInfo.Item().rarity;
			string colorHexFromRarity = GameDefines.GetColorHexFromRarity(rarity);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<color=" + colorHexFromRarity + ">");
			stringBuilder.Append(I2L.SafeGet("rarity_" + rarity.ToString().ToLower(), null, null));
			stringBuilder.Append(" ");
			int num = runeInfo.tier;
			if (num == 3)
			{
				num = 0;
			}
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append(I2L.upgrade_plus_sign);
			}
			stringBuilder.Append("</color>");
			return stringBuilder.ToString();
		}

		// Token: 0x06007A2E RID: 31278 RVA: 0x0010FBA8 File Offset: 0x0010DDA8
		public static Material GetUpgradeMaterial(this RuneInfo runeInfo, string prefix)
		{
			string str = runeInfo.Item().rarity.ToString().ToLower();
			return Locators.AssetDB.Get<Material>("upgrade_rune/" + prefix + "_" + str);
		}

		// Token: 0x06007A2F RID: 31279 RVA: 0x0010FBEC File Offset: 0x0010DDEC
		[return: TupleElementNames(new string[]
		{
			"total",
			"available",
			"equipping"
		})]
		public static ValueTuple<int, int, int> GetQuantities(this RuneInfo runeInfo)
		{
			int quantity = GameServerAPI.UserItems.GetQuantity(runeInfo.itemId);
			int num = GameServerAPI.AxieConfigs.Items.Count((AxieConfig config) => config.runes.Contains(runeInfo.itemId));
			return new ValueTuple<int, int, int>(quantity, quantity - num, num);
		}

		// Token: 0x06007A30 RID: 31280 RVA: 0x0010FC40 File Offset: 0x0010DE40
		[return: TupleElementNames(new string[]
		{
			"quantity",
			"equipping"
		})]
		public static ValueTuple<int, int> GetTotalAndEquippingQuantity(this RuneInfo runeInfo)
		{
			int quantity = GameServerAPI.UserItems.GetQuantity(runeInfo.itemId);
			int item = GameServerAPI.AxieConfigs.Items.Count((AxieConfig config) => config.runes.Contains(runeInfo.itemId));
			return new ValueTuple<int, int>(quantity, item);
		}

		// Token: 0x06007A31 RID: 31281 RVA: 0x0010FC94 File Offset: 0x0010DE94
		public static int GetAvailableQuantity(this RuneInfo runeInfo)
		{
			ValueTuple<int, int> totalAndEquippingQuantity = runeInfo.GetTotalAndEquippingQuantity();
			return totalAndEquippingQuantity.Item1 - totalAndEquippingQuantity.Item2;
		}

		// Token: 0x06007A32 RID: 31282 RVA: 0x0010FCB5 File Offset: 0x0010DEB5
		public static int GetQuantity(this RuneInfo runeInfo)
		{
			return GameServerAPI.UserItems.GetQuantity(runeInfo.ItemId);
		}

		// Token: 0x06007A33 RID: 31283 RVA: 0x0010FCC7 File Offset: 0x0010DEC7
		public static int GetStar(this RuneInfo runeInfo)
		{
			return runeInfo.tier % 3 + 1;
		}

		// Token: 0x06007A34 RID: 31284 RVA: 0x0010FCD4 File Offset: 0x0010DED4
		public static bool IsReadyToUpgrade(this RuneInfo runeInfo)
		{
			RuneInfos runeInfos = Locators.DataSystem.Get<RuneInfos>(null);
			UpgradeRuneInfo upgradeInfo = runeInfo.GetUpgradeInfo();
			List<RuneInfo> source;
			if (upgradeInfo != null && runeInfos.TryGetRunesWithUpgradeRef(runeInfo.upgradeRefId, out source))
			{
				bool flag = source.Sum((RuneInfo info) => info.GetAvailableQuantity()) >= upgradeInfo.copyRequired;
				bool flag2 = DateTime.UtcNow >= upgradeInfo.unlockAt;
				return flag && flag2;
			}
			return false;
		}

		// Token: 0x06007A35 RID: 31285 RVA: 0x0010FD4C File Offset: 0x0010DF4C
		public static bool IsReadyToQuickUpgrade(this RuneInfo runeInfo)
		{
			UpgradeRuneInfo upgradeInfo = runeInfo.GetUpgradeInfo();
			if (upgradeInfo != null)
			{
				bool flag = runeInfo.GetAvailableQuantity() >= upgradeInfo.copyRequired;
				bool flag2 = DateTime.UtcNow >= upgradeInfo.unlockAt;
				return flag && flag2;
			}
			return false;
		}

		// Token: 0x06007A36 RID: 31286 RVA: 0x0010FAED File Offset: 0x0010DCED
		public static bool IsUpgradable(this RuneInfo runeInfo)
		{
			return runeInfo.GetUpgradeInfo() != null;
		}

		// Token: 0x06007A37 RID: 31287 RVA: 0x0010FD89 File Offset: 0x0010DF89
		public static bool IsNotUpgradable(this RuneInfo runeInfo)
		{
			return !runeInfo.IsUpgradable();
		}
	}
}
