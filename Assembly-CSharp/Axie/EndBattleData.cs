using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000685 RID: 1669
	public class EndBattleData
	{
		// Token: 0x040017A7 RID: 6055
		public string message;

		// Token: 0x040017A8 RID: 6056
		public EndBattleData.Data data = new EndBattleData.Data();

		// Token: 0x02000686 RID: 1670
		public class Data
		{
			// Token: 0x040017A9 RID: 6057
			public int? axp;

			// Token: 0x040017AA RID: 6058
			public EndBattleData.RankedData ranked_data;

			// Token: 0x040017AB RID: 6059
			public List<UserItem> items = new List<UserItem>();

			// Token: 0x040017AC RID: 6060
			public int acension_level;
		}

		// Token: 0x02000687 RID: 1671
		public class RankedData
		{
			// Token: 0x040017AD RID: 6061
			public int old_vstar;

			// Token: 0x040017AE RID: 6062
			public int new_vstar;
		}
	}
}
