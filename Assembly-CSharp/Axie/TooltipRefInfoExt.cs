using System;
using Core;

namespace Axie
{
	// Token: 0x02000EB2 RID: 3762
	public static class TooltipRefInfoExt
	{
		// Token: 0x06007A4D RID: 31309 RVA: 0x0010E724 File Offset: 0x0010C924
		public static string LName(this TooltipRefInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liName, LanguageCode.none);
		}

		// Token: 0x06007A4E RID: 31310 RVA: 0x0010E737 File Offset: 0x0010C937
		public static string LDesc(this TooltipRefInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liDesc, LanguageCode.none);
		}

		// Token: 0x06007A4F RID: 31311 RVA: 0x0010E74A File Offset: 0x0010C94A
		public static string EngName(this TooltipRefInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liName, LanguageCode.en);
		}

		// Token: 0x06007A50 RID: 31312 RVA: 0x0010E75D File Offset: 0x0010C95D
		public static string EngDesc(this TooltipRefInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liDesc, LanguageCode.en);
		}
	}
}
