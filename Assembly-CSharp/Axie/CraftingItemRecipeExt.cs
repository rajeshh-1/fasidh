using System;
using System.Linq;

namespace Axie
{
	// Token: 0x02000E8F RID: 3727
	public static class CraftingItemRecipeExt
	{
		// Token: 0x060079DC RID: 31196 RVA: 0x0010EBF9 File Offset: 0x0010CDF9
		public static bool IsUnlocked(this CraftingItemRecipeInfo info)
		{
			return DateTime.UtcNow > info.unlockAt;
		}

		// Token: 0x060079DD RID: 31197 RVA: 0x0010EC0B File Offset: 0x0010CE0B
		public static bool IsNFT(this CraftingItemRecipeInfo info)
		{
			ItemPackEntry itemPackEntry = info.ItemPack().entries.FirstOrDefault((ItemPackEntry entry) => entry.itemId == "slp");
			return ((itemPackEntry != null) ? itemPackEntry.minQuantity : 0) > 0;
		}
	}
}
