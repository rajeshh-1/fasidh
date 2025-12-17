using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E65 RID: 3685
	public class StarterAxieInfo : IIdentifiable, IItemRef
	{
		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x0600797D RID: 31101 RVA: 0x0010E2C3 File Offset: 0x0010C4C3
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.axieId.ToString();
			}
		}

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x0600797E RID: 31102 RVA: 0x0010E2D0 File Offset: 0x0010C4D0
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x04003510 RID: 13584
		public int axieId;

		// Token: 0x04003511 RID: 13585
		public string genes;

		// Token: 0x04003512 RID: 13586
		public string itemId;

		// Token: 0x04003513 RID: 13587
		public string name;

		// Token: 0x04003514 RID: 13588
		public AxieClass @class;

		// Token: 0x04003515 RID: 13589
		public string eyesId;

		// Token: 0x04003516 RID: 13590
		public string earsId;

		// Token: 0x04003517 RID: 13591
		public string mouthId;

		// Token: 0x04003518 RID: 13592
		public string hornId;

		// Token: 0x04003519 RID: 13593
		public string backId;

		// Token: 0x0400351A RID: 13594
		public string tailId;
	}
}
