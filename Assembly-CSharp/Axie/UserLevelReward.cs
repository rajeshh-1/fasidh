using System;

namespace Axie
{
	// Token: 0x020010D5 RID: 4309
	public class UserLevelReward : IUserData
	{
		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x060083BF RID: 33727 RVA: 0x001301F3 File Offset: 0x0012E3F3
		public string Id
		{
			get
			{
				return this.level.ToString();
			}
		}

		// Token: 0x04003D45 RID: 15685
		public int level;

		// Token: 0x04003D46 RID: 15686
		public bool isClaimed;

		// Token: 0x04003D47 RID: 15687
		public string packID;

		// Token: 0x04003D48 RID: 15688
		public int exp;
	}
}
