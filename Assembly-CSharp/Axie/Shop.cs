using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x020010DD RID: 4317
	public class Shop : IUserData
	{
		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x060083D7 RID: 33751 RVA: 0x0013062C File Offset: 0x0012E82C
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04003D5E RID: 15710
		public string id;

		// Token: 0x04003D5F RID: 15711
		public string name;

		// Token: 0x04003D60 RID: 15712
		public string icon;

		// Token: 0x04003D61 RID: 15713
		public string banner;

		// Token: 0x04003D62 RID: 15714
		public string defaultState;

		// Token: 0x04003D63 RID: 15715
		public List<string> osDisplays = new List<string>();

		// Token: 0x04003D64 RID: 15716
		public List<ShopTab> tabs = new List<ShopTab>();
	}
}
