using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E70 RID: 3696
	public class StatusInfo : TooltipRefInfo, IIdentifiable
	{
		// Token: 0x17001562 RID: 5474
		// (get) Token: 0x06007993 RID: 31123 RVA: 0x0010E424 File Offset: 0x0010C624
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04003540 RID: 13632
		public string id;

		// Token: 0x04003541 RID: 13633
		public string image;

		// Token: 0x04003542 RID: 13634
		public bool showTurn;

		// Token: 0x04003543 RID: 13635
		public bool showStack;
	}
}
