using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E56 RID: 3670
	public class RoguelikeRewardInfo : IIdentifiable
	{
		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x0600795F RID: 31071 RVA: 0x0010E115 File Offset: 0x0010C315
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x040034DF RID: 13535
		public int id;

		// Token: 0x040034E0 RID: 13536
		public int node;

		// Token: 0x040034E1 RID: 13537
		public int level;

		// Token: 0x040034E2 RID: 13538
		public int axpStamina;

		// Token: 0x040034E3 RID: 13539
		public int ticketStamina;

		// Token: 0x040034E4 RID: 13540
		public int honorMedalStamina;

		// Token: 0x040034E5 RID: 13541
		public int axpNoStamina;

		// Token: 0x040034E6 RID: 13542
		public int ticketNoStamina;

		// Token: 0x040034E7 RID: 13543
		public int honorMedalNoStamina;
	}
}
