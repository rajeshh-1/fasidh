using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000EA0 RID: 3744
	public static class RecipeRarityInfoExt
	{
		// Token: 0x06007A10 RID: 31248 RVA: 0x0010F44C File Offset: 0x0010D64C
		public static Dictionary<Rarity, float> Apply(this RecipeRarityInfo info, params CraftingItemRarityInfo[] typeInfos)
		{
			Dictionary<Rarity, float> result = new Dictionary<Rarity, float>(info.allRarity);
			List<UserPity> source = new List<UserPity>(GameServerAPI.CraftingStats.pities);
			UserPity userPity = source.FirstOrDefault((UserPity x) => x.id == info.pityId);
			if (userPity != null)
			{
				CraftingPityInfo craftingPityInfo = Locator<DataSystem>.Instance.Get<CraftingPityInfos>(null).FirstOrDefault((CraftingPityInfo x) => x.pityId == info.pityId && x.pityPointFrom <= userPity.points && x.pityPointTo >= userPity.points);
				if (craftingPityInfo != null)
				{
					foreach (KeyValuePair<Rarity, float> keyValuePair in craftingPityInfo.allRarity)
					{
						Dictionary<Rarity, float> result2 = result;
						Rarity key3 = keyValuePair.Key;
						result2[key3] += keyValuePair.Value;
					}
				}
			}
			for (int i = 0; i < typeInfos.Length; i++)
			{
				foreach (KeyValuePair<Rarity, float> keyValuePair2 in typeInfos[i].allRarity)
				{
					Dictionary<Rarity, float> result2 = result;
					Rarity key3 = keyValuePair2.Key;
					result2[key3] += keyValuePair2.Value;
				}
			}
			IEnumerable<Rarity> source2 = result.Keys.ToArray<Rarity>();
			Func<Rarity, bool> <>9__2;
			Func<Rarity, bool> predicate;
			if ((predicate = <>9__2) == null)
			{
				predicate = (<>9__2 = ((Rarity key) => result[key] < 0f));
			}
			foreach (Rarity key2 in source2.Where(predicate))
			{
				result[key2] = 0f;
			}
			return result;
		}

		// Token: 0x06007A11 RID: 31249 RVA: 0x0010F63C File Offset: 0x0010D83C
		public static Dictionary<Rarity, float> Apply(this RecipeRarityInfo info, params string[] utilitySlots)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			List<CraftingItemRarityInfo> infos = instance.Get<CraftingItemRarityInfos>(null).ToList<CraftingItemRarityInfo>();
			if (utilitySlots.Length != 0)
			{
				infos = (from x in utilitySlots
				select infos.Find((CraftingItemRarityInfo y) => y.id == x) into x
				where x != null
				select x).ToList<CraftingItemRarityInfo>();
			}
			else
			{
				infos = new List<CraftingItemRarityInfo>();
			}
			return info.Apply(infos.ToArray());
		}
	}
}
