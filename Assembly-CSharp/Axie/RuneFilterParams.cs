using System;
using System.Collections.Generic;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x0200098F RID: 2447
	[Serializable]
	public class RuneFilterParams
	{
		// Token: 0x060062EA RID: 25322 RVA: 0x000C429C File Offset: 0x000C249C
		public bool IsMatched(RuneInfo runeInfo)
		{
			bool flag = UnitySingleton<UserItemService>.instance.IsOwned(runeInfo.itemId);
			return (this.selectRarities.IsNullOrEmpty<string>() || this.selectRarities.IndexOf(runeInfo.Item().rarity.ToString()) >= 0) && (this.isOwned || !flag) && (this.isUnowned || flag) && (this.isNft || !runeInfo.Item().isNft) && (this.isNonNft || runeInfo.Item().isNft) && (this.isCraftable || !runeInfo.craftable) && (this.isUncraftable || runeInfo.craftable) && (this.isDisenchantable || !runeInfo.disenchantable) && (this.isDisenchantable || runeInfo.disenchantable);
		}

		// Token: 0x060062EB RID: 25323 RVA: 0x000C4380 File Offset: 0x000C2580
		public int GetTotalFiltersApply()
		{
			int num = 0;
			if (!this.selectRarities.IsNullOrEmpty<string>())
			{
				num++;
			}
			if (!this.isOwned || !this.isUnowned)
			{
				num++;
			}
			if (!this.isNft || !this.isNonNft)
			{
				num++;
			}
			if (!this.isCraftable || !this.isUncraftable)
			{
				num++;
			}
			return num;
		}

		// Token: 0x040024E5 RID: 9445
		public List<string> selectRarities = new List<string>();

		// Token: 0x040024E6 RID: 9446
		public bool isOwned = true;

		// Token: 0x040024E7 RID: 9447
		public bool isUnowned = true;

		// Token: 0x040024E8 RID: 9448
		public bool isNft = true;

		// Token: 0x040024E9 RID: 9449
		public bool isNonNft = true;

		// Token: 0x040024EA RID: 9450
		public bool isCraftable = true;

		// Token: 0x040024EB RID: 9451
		public bool isUncraftable = true;

		// Token: 0x040024EC RID: 9452
		public bool isDisenchantable = true;
	}
}
