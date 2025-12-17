using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x020010DA RID: 4314
	public sealed class CraftingStats : ResponseData
	{
		// Token: 0x060083D0 RID: 33744 RVA: 0x0013057C File Offset: 0x0012E77C
		public CraftingStats MergeOldPities(CraftingStats oldData)
		{
			foreach (UserPity item in oldData.pities)
			{
				this.pities.AddIfNotExist(item, (UserPity x) => x.Id);
			}
			return this;
		}

		// Token: 0x04003D59 RID: 15705
		public List<UserPity> pities = new List<UserPity>();
	}
}
