using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000EFF RID: 3839
	public class BattleHistoriesData : ResponseData
	{
		// Token: 0x06007BE0 RID: 31712 RVA: 0x00114CE4 File Offset: 0x00112EE4
		public BattleHistoryInfo Find(string battleId)
		{
			for (int i = 0; i < this.battles.Count; i++)
			{
				if (string.CompareOrdinal(this.battles[i].uuid, battleId) == 0)
				{
					return this.battles[i];
				}
			}
			return null;
		}

		// Token: 0x040036B9 RID: 14009
		public readonly List<BattleHistoryInfo> battles = new List<BattleHistoryInfo>();
	}
}
