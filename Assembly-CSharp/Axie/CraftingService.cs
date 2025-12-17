using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;

namespace Axie
{
	// Token: 0x02000A87 RID: 2695
	public class CraftingService
	{
		// Token: 0x06006660 RID: 26208 RVA: 0x000CF460 File Offset: 0x000CD660
		public static int GetMaxSlot()
		{
			return Locator<DataSystem>.Instance.Get<CraftingUtilitySlotInfos>(null).Count;
		}

		// Token: 0x06006661 RID: 26209 RVA: 0x000CF474 File Offset: 0x000CD674
		public static int GetLevel()
		{
			UserItem expItem = GameServerAPI.UserItems.Find("crafting_exp");
			if (expItem == null)
			{
				return 1;
			}
			List<CraftingExpLevelInfo> list = Locator<DataSystem>.Instance.Get<CraftingExpLevelInfos>(null).ToList<CraftingExpLevelInfo>();
			list.Sort((CraftingExpLevelInfo x, CraftingExpLevelInfo y) => y.craftingExp.CompareTo(x.craftingExp));
			CraftingExpLevelInfo craftingExpLevelInfo = list.FirstOrDefault((CraftingExpLevelInfo x) => x.craftingExp <= expItem.quantity);
			if (craftingExpLevelInfo == null)
			{
				return 1;
			}
			return craftingExpLevelInfo.craftingLevel;
		}

		// Token: 0x06006662 RID: 26210 RVA: 0x000CF4F8 File Offset: 0x000CD6F8
		[return: TupleElementNames(new string[]
		{
			"current",
			"total"
		})]
		public static ValueTuple<int, int> GetRemainExp()
		{
			int level = CraftingService.GetLevel();
			int id = level + 1;
			CraftingExpLevelInfos craftingExpLevelInfos = Locator<DataSystem>.Instance.Get<CraftingExpLevelInfos>(null);
			if (craftingExpLevelInfos.Get(id) == null)
			{
				id = level;
			}
			int craftingExp = craftingExpLevelInfos.Get(level).craftingExp;
			int item = craftingExpLevelInfos.Get(id).craftingExp - craftingExp;
			UserItem userItem = GameServerAPI.UserItems.Find("crafting_exp");
			return new ValueTuple<int, int>(((userItem != null) ? userItem.quantity : 0) - craftingExp, item);
		}

		// Token: 0x06006663 RID: 26211 RVA: 0x000CF563 File Offset: 0x000CD763
		public static List<RecipeMaterialInfo> GetRecipeMaterialInfos()
		{
			return (from info in Locator<DataSystem>.Instance.Get<RecipeMaterialInfos>(null)
			where info.IsEnable()
			select info).ToList<RecipeMaterialInfo>();
		}

		// Token: 0x06006664 RID: 26212 RVA: 0x000CF59C File Offset: 0x000CD79C
		public static long GetSecondsToUnlockRecipe(RecipeMaterialInfo info)
		{
			int num = -1;
			SeasonInfo seasonInfo = UnitySingleton<SeasonService>.instance.GetCurrentSeason() ?? UnitySingleton<SeasonService>.instance.GetPreviousSeason();
			if (info != null && seasonInfo != null)
			{
				num = (int)(info.unlockAt - DateTime.UtcNow).TotalSeconds;
			}
			return (long)num;
		}
	}
}
