using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000E9E RID: 3742
	public static class RecipeMaterialInfoExt
	{
		// Token: 0x06007A07 RID: 31239 RVA: 0x0010F338 File Offset: 0x0010D538
		public static string LName(this RecipeMaterialInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liName, LanguageCode.none);
		}

		// Token: 0x06007A08 RID: 31240 RVA: 0x0010F34B File Offset: 0x0010D54B
		public static string LDesc(this RecipeMaterialInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liDesc, LanguageCode.none);
		}

		// Token: 0x06007A09 RID: 31241 RVA: 0x0010F35E File Offset: 0x0010D55E
		public static List<ItemPackEntry> GetRequiredMaterials(this RecipeMaterialInfo self)
		{
			ItemPackInfo itemPackInfo = Locator<DataSystem>.Instance.Get<ItemPackInfos>(null).Get(self.materialRequired);
			if (itemPackInfo == null)
			{
				return null;
			}
			return itemPackInfo.entries;
		}

		// Token: 0x06007A0A RID: 31242 RVA: 0x0010F384 File Offset: 0x0010D584
		public static int GetRequiredMaterial(this RecipeMaterialInfo info, string itemId)
		{
			List<ItemPackEntry> requiredMaterials = info.GetRequiredMaterials();
			int? num;
			if (requiredMaterials == null)
			{
				num = null;
			}
			else
			{
				ItemPackEntry itemPackEntry = requiredMaterials.FirstOrDefault((ItemPackEntry item) => item.itemId == itemId);
				num = ((itemPackEntry != null) ? new int?(itemPackEntry.minQuantity) : null);
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}

		// Token: 0x06007A0B RID: 31243 RVA: 0x0010F3E5 File Offset: 0x0010D5E5
		public static bool IsNft(this RecipeMaterialInfo info)
		{
			return info.GetRequiredMaterial("slp") > 0;
		}

		// Token: 0x06007A0C RID: 31244 RVA: 0x0010F3F5 File Offset: 0x0010D5F5
		public static bool IsUnlocked(this RecipeMaterialInfo info)
		{
			return DateTime.UtcNow > info.unlockAt;
		}

		// Token: 0x06007A0D RID: 31245 RVA: 0x0010F408 File Offset: 0x0010D608
		public static bool IsEnable(this RecipeMaterialInfo info)
		{
			DateTime utcNow = DateTime.UtcNow;
			return info.startTime <= utcNow && utcNow <= info.endTime;
		}
	}
}
