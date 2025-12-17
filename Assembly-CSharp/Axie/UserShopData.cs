using System;
using Core;

namespace Axie
{
	// Token: 0x02001112 RID: 4370
	public class UserShopData : PersistentData
	{
		// Token: 0x04003E0B RID: 15883
		public int viewDay;

		// Token: 0x04003E0C RID: 15884
		public HashSetList<string> viewItemIds = new HashSetList<string>();

		// Token: 0x04003E0D RID: 15885
		public string selectingTabId;
	}
}
