using System;

namespace Axie
{
	// Token: 0x02000DDC RID: 3548
	public class AxieCheckinRewardInfo : IIdentifiable
	{
		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x0600788E RID: 30862 RVA: 0x0010D4D7 File Offset: 0x0010B6D7
		public string Id
		{
			get
			{
				return string.Format("{0}", this.id);
			}
		}

		// Token: 0x04003330 RID: 13104
		public int id;

		// Token: 0x04003331 RID: 13105
		public int eventId;

		// Token: 0x04003332 RID: 13106
		public string collection;

		// Token: 0x04003333 RID: 13107
		public int collectionId;

		// Token: 0x04003334 RID: 13108
		public string baseRewardPack;

		// Token: 0x04003335 RID: 13109
		public string reclaimRewardPack;

		// Token: 0x04003336 RID: 13110
		public string reclaimFee;

		// Token: 0x04003337 RID: 13111
		public int allowVstarBonusPercent;

		// Token: 0x04003338 RID: 13112
		public int allowVstarBonusStat;

		// Token: 0x04003339 RID: 13113
		public int allowCollectiblePartBonusPercent;

		// Token: 0x0400333A RID: 13114
		public int allowCollectiblePartBonusStat;
	}
}
