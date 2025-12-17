using System;
using Core;

namespace Axie
{
	// Token: 0x02000E94 RID: 3732
	public static class IRankRefExt
	{
		// Token: 0x060079E4 RID: 31204 RVA: 0x0010ECA6 File Offset: 0x0010CEA6
		public static string LRank(this IRankRef @ref)
		{
			return Locator<L10NSystem>.Instance.GetText(string.Format("Ranking/rank.name.{0}", @ref.Rank), LanguageCode.none);
		}

		// Token: 0x060079E5 RID: 31205 RVA: 0x0010ECC8 File Offset: 0x0010CEC8
		public static string LRankTier(this IRankRef @ref)
		{
			if (@ref.Tier != 0)
			{
				return @ref.LRank() + " " + @ref.Tier.ToRoman();
			}
			return @ref.LRank();
		}
	}
}
