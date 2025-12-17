using System;

namespace Axie
{
	// Token: 0x020010FC RID: 4348
	public class UserItem2 : IIdentifiable
	{
		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06008443 RID: 33859 RVA: 0x00131835 File Offset: 0x0012FA35
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04003DD3 RID: 15827
		public string id;

		// Token: 0x04003DD4 RID: 15828
		public int quantity;
	}
}
