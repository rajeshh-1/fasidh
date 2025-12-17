using System;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000EAD RID: 3757
	public static class SeasonInfoExt
	{
		// Token: 0x06007A40 RID: 31296 RVA: 0x0010FDE2 File Offset: 0x0010DFE2
		public static string LName(this SeasonInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liName, LanguageCode.none);
		}

		// Token: 0x06007A41 RID: 31297 RVA: 0x0010FDF5 File Offset: 0x0010DFF5
		public static string LShortName(this SeasonInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liShortName, LanguageCode.none);
		}

		// Token: 0x06007A42 RID: 31298 RVA: 0x0010FE08 File Offset: 0x0010E008
		public static string LDesc(this SeasonInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liDesc, LanguageCode.none);
		}

		// Token: 0x06007A43 RID: 31299 RVA: 0x0010FE1C File Offset: 0x0010E01C
		public static Sprite GetSeasonalBGSprite(this ISeasonRef info)
		{
			AssetDB instance = Locator<AssetDB>.Instance;
			string address = string.Format("item-bg/season-{0}", Mathf.Max(0, info.SeasonId));
			Sprite result;
			if (!instance.TryGet<Sprite>(address, out result))
			{
				address = "item-bg/season-0";
				result = instance.Get<Sprite>(address);
			}
			return result;
		}
	}
}
