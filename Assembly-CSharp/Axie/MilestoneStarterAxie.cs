using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DCD RID: 3533
	public class MilestoneStarterAxie
	{
		// Token: 0x06007858 RID: 30808 RVA: 0x0010CE60 File Offset: 0x0010B060
		public bool IsAllClaimedItem()
		{
			foreach (MilestoneItemAxie milestoneItemAxie in this.milestones)
			{
				if (this.point >= milestoneItemAxie.point && !milestoneItemAxie.isClaimed)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040032FC RID: 13052
		[JsonProperty("milestonePoint")]
		public int point;

		// Token: 0x040032FD RID: 13053
		public List<MilestoneItemAxie> milestones;
	}
}
