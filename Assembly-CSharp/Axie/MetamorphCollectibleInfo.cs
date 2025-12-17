using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E3C RID: 3644
	public class MetamorphCollectibleInfo : IIdentifiable
	{
		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x06007938 RID: 31032 RVA: 0x0010DEE4 File Offset: 0x0010C0E4
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.axieCollection;
			}
		}

		// Token: 0x04003486 RID: 13446
		public string axieCollection;

		// Token: 0x04003487 RID: 13447
		public int collectionId;

		// Token: 0x04003488 RID: 13448
		public int maxMagicCard;
	}
}
