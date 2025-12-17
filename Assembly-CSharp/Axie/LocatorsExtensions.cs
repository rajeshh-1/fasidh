using System;
using Core;

namespace Axie
{
	// Token: 0x0200117E RID: 4478
	public static class LocatorsExtensions
	{
		// Token: 0x06008647 RID: 34375 RVA: 0x00136FCD File Offset: 0x001351CD
		public static TooltipInfos GetTooltipInfos(this DataSystem dataSystem)
		{
			return dataSystem.Get<TooltipInfos>(null);
		}

		// Token: 0x06008648 RID: 34376 RVA: 0x00136FD6 File Offset: 0x001351D6
		public static UserNewItemData GetUserNewItemData(this DataSystem dataSystem, string key = "")
		{
			return dataSystem.Get<UserNewItemData>(key);
		}

		// Token: 0x06008649 RID: 34377 RVA: 0x00136FDF File Offset: 0x001351DF
		public static UserNewItemData GetUserNewItemData(this DataSystem dataSystem)
		{
			return dataSystem.Get<UserNewItemData>(null);
		}
	}
}
