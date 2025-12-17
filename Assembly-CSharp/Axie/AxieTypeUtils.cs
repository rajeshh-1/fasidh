using System;

namespace Axie
{
	// Token: 0x0200098B RID: 2443
	public class AxieTypeUtils
	{
		// Token: 0x060062DE RID: 25310 RVA: 0x000C3F98 File Offset: 0x000C2198
		public static bool IsStarter(AxieType axieType)
		{
			return axieType == AxieType.starter;
		}

		// Token: 0x060062DF RID: 25311 RVA: 0x000C3F9E File Offset: 0x000C219E
		public static bool IsRonin(AxieType axieType)
		{
			return axieType == AxieType.ronin;
		}

		// Token: 0x060062E0 RID: 25312 RVA: 0x000C3FA4 File Offset: 0x000C21A4
		public static bool IsRonin(object axieType)
		{
			return axieType.ToString() == 1.ToString() || axieType.ToString() == "ronin";
		}

		// Token: 0x060062E1 RID: 25313 RVA: 0x000C3FDC File Offset: 0x000C21DC
		public static bool IsStarter(object axieType)
		{
			return axieType.ToString() == 0.ToString() || axieType.ToString() == "starter";
		}

		// Token: 0x060062E2 RID: 25314 RVA: 0x000C4014 File Offset: 0x000C2214
		public static string GetString(object axieType)
		{
			if (!AxieTypeUtils.useString)
			{
				return (AxieTypeUtils.IsStarter(axieType) ? 0 : 1).ToString();
			}
			if (!AxieTypeUtils.IsStarter(axieType))
			{
				return "ronin";
			}
			return "starter";
		}

		// Token: 0x040024D5 RID: 9429
		public const int starter = 0;

		// Token: 0x040024D6 RID: 9430
		public const int ronin = 1;

		// Token: 0x040024D7 RID: 9431
		public static bool useString = true;
	}
}
