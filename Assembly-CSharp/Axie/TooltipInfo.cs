using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E7C RID: 3708
	public class TooltipInfo : TooltipRefInfo, IIdentifiable
	{
		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x060079A6 RID: 31142 RVA: 0x0010E4A4 File Offset: 0x0010C6A4
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.keyword;
			}
		}

		// Token: 0x04003559 RID: 13657
		public string keyword;
	}
}
