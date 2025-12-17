using System;

namespace Axie
{
	// Token: 0x02000CD5 RID: 3285
	public class ProgressionRewardData
	{
		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x060072ED RID: 29421 RVA: 0x000FC81E File Offset: 0x000FAA1E
		public int Level
		{
			get
			{
				ExpLevelInfo expLevelInfo = this.expLevel;
				if (expLevelInfo == null)
				{
					return 0;
				}
				return expLevelInfo.level;
			}
		}

		// Token: 0x0400302D RID: 12333
		public UserLevelReward userRewardData;

		// Token: 0x0400302E RID: 12334
		public ExpLevelInfo expLevel;
	}
}
