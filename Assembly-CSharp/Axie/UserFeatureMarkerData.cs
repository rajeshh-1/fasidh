using System;
using Core;

namespace Axie
{
	// Token: 0x020010FB RID: 4347
	public class UserFeatureMarkerData : PersistentData
	{
		// Token: 0x04003DC8 RID: 15816
		public HashSetList<string> viewedFeatureIds = new HashSetList<string>();

		// Token: 0x04003DC9 RID: 15817
		public long lastShownBlessingDay;

		// Token: 0x04003DCA RID: 15818
		public long lastShownJugglingDay;

		// Token: 0x04003DCB RID: 15819
		public long lastShownJugglingDayInAxies;

		// Token: 0x04003DCC RID: 15820
		public int lastShownExpiredRuneCharmInMyAxieSeasonId = -999;

		// Token: 0x04003DCD RID: 15821
		public int lastShownExpiredCharmSeasonId = -999;

		// Token: 0x04003DCE RID: 15822
		public int lastShownExpiredRuneSeasonId = -999;

		// Token: 0x04003DCF RID: 15823
		public int lastShownBountyBoardNotiWeek = -1;

		// Token: 0x04003DD0 RID: 15824
		public int lastPlayedPvELevel = 1;

		// Token: 0x04003DD1 RID: 15825
		public bool skipRiddleIntro;

		// Token: 0x04003DD2 RID: 15826
		public bool hasSeenHauntedHouseRule;
	}
}
