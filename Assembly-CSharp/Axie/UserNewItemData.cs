using System;
using Core;

namespace Axie
{
	// Token: 0x0200110A RID: 4362
	public class UserNewItemData : PersistentData
	{
		// Token: 0x04003DFD RID: 15869
		public HashSetList<string> itemIds = new HashSetList<string>();
	}
}
