using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E78 RID: 3704
	public class SummonerInfo : IIdentifiable
	{
		// Token: 0x17001566 RID: 5478
		// (get) Token: 0x060079A0 RID: 31136 RVA: 0x0010E47C File Offset: 0x0010C67C
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.tag;
			}
		}

		// Token: 0x04003556 RID: 13654
		public string tag;

		// Token: 0x04003557 RID: 13655
		public string asset;
	}
}
