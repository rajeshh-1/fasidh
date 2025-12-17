using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E74 RID: 3700
	public class StoryInfo : IItemRef
	{
		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x0600799B RID: 31131 RVA: 0x0010E464 File Offset: 0x0010C664
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x04003548 RID: 13640
		public string id;

		// Token: 0x04003549 RID: 13641
		public string itemId;

		// Token: 0x0400354A RID: 13642
		public string page;

		// Token: 0x0400354B RID: 13643
		public int beginNodeId;

		// Token: 0x0400354C RID: 13644
		public int endNodeId;
	}
}
