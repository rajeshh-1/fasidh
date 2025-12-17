using System;

namespace Axie
{
	// Token: 0x020010DC RID: 4316
	public class UserPity : IUserData
	{
		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x060083D5 RID: 33749 RVA: 0x0013061F File Offset: 0x0012E81F
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x04003D5C RID: 15708
		public int id;

		// Token: 0x04003D5D RID: 15709
		public int points;
	}
}
