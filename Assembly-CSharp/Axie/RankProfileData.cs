using System;

namespace Axie
{
	// Token: 0x02000F2C RID: 3884
	public class RankProfileData : IProfileData, IUserData
	{
		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x06007CBD RID: 31933 RVA: 0x001163B4 File Offset: 0x001145B4
		public string Id
		{
			get
			{
				return base.userID;
			}
		}

		// Token: 0x04003784 RID: 14212
		public int vstar;

		// Token: 0x04003785 RID: 14213
		public int topRank;
	}
}
