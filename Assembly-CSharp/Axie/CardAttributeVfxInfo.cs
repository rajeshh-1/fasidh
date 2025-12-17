using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DE9 RID: 3561
	public class CardAttributeVfxInfo : IIdentifiable
	{
		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x060078A3 RID: 30883 RVA: 0x0010D58D File Offset: 0x0010B78D
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.attribute;
			}
		}

		// Token: 0x04003358 RID: 13144
		public string attribute;

		// Token: 0x04003359 RID: 13145
		public string vfx;

		// Token: 0x0400335A RID: 13146
		public bool hand;

		// Token: 0x0400335B RID: 13147
		public bool hover;

		// Token: 0x0400335C RID: 13148
		public int priority;
	}
}
