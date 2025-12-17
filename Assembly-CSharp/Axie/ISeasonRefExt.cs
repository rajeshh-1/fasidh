using System;
using Core;

namespace Axie
{
	// Token: 0x02000E95 RID: 3733
	public static class ISeasonRefExt
	{
		// Token: 0x060079E6 RID: 31206 RVA: 0x0010ECF4 File Offset: 0x0010CEF4
		public static SeasonInfo Season(this ISeasonRef seasonRef)
		{
			return Locator<DataSystem>.Instance.Get<SeasonInfos>(null).Get(seasonRef.SeasonId);
		}

		// Token: 0x060079E7 RID: 31207 RVA: 0x0010ED0C File Offset: 0x0010CF0C
		public static bool IsUnused(this ISeasonRef seasonRef)
		{
			return seasonRef.SeasonId >= 999;
		}

		// Token: 0x060079E8 RID: 31208 RVA: 0x0010ED1E File Offset: 0x0010CF1E
		public static bool IsNonSeason(this ISeasonRef seasonRef)
		{
			return seasonRef.SeasonId == -1;
		}

		// Token: 0x060079E9 RID: 31209 RVA: 0x0010ED29 File Offset: 0x0010CF29
		public static bool IsUseful(this ISeasonRef seasonRef)
		{
			return seasonRef.SeasonId >= 0 && seasonRef.SeasonId < 999;
		}
	}
}
