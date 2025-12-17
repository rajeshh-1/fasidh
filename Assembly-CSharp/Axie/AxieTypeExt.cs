using System;

namespace Axie
{
	// Token: 0x02000EEE RID: 3822
	public static class AxieTypeExt
	{
		// Token: 0x06007B85 RID: 31621 RVA: 0x000C3F9E File Offset: 0x000C219E
		public static bool IsRonin(this AxieType axieType)
		{
			return axieType == AxieType.ronin;
		}

		// Token: 0x06007B86 RID: 31622 RVA: 0x000C3F98 File Offset: 0x000C2198
		public static bool IsStarter(this AxieType axieType)
		{
			return axieType == AxieType.starter;
		}
	}
}
