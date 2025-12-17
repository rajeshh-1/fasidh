using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000A25 RID: 2597
	public static class GlobalFlags
	{
		// Token: 0x06006456 RID: 25686 RVA: 0x000C9BB3 File Offset: 0x000C7DB3
		public static bool ShouldUpdateToVersion(int requireVersion)
		{
			return !Application.isEditor && GlobalFlags.BuildNumber < requireVersion;
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06006457 RID: 25687 RVA: 0x000C9BC6 File Offset: 0x000C7DC6
		public static int BuildNumber
		{
			get
			{
				return 1475;
			}
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06006458 RID: 25688 RVA: 0x000C9BCD File Offset: 0x000C7DCD
		public static string BuildVersion
		{
			get
			{
				return Application.version ?? "";
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06006459 RID: 25689 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		// (set) Token: 0x0600645A RID: 25690 RVA: 0x000C9BDD File Offset: 0x000C7DDD
		public static bool RandomAccessories
		{
			get
			{
				return false;
			}
			set
			{
				PlayerPrefs.SetInt(Application.productName + "_RandomAccessories", value ? 1 : 0);
			}
		}

		// Token: 0x0400263F RID: 9791
		public static bool NetworkAvailable = true;
	}
}
