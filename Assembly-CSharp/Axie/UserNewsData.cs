using System;
using Core;

namespace Axie
{
	// Token: 0x0200110B RID: 4363
	public class UserNewsData : PersistentData
	{
		// Token: 0x04003DFE RID: 15870
		public HashSetList<int> viewedNewIds = new HashSetList<int>();
	}
}
