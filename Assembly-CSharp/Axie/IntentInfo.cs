using System;

namespace Axie
{
	// Token: 0x02000E29 RID: 3625
	public class IntentInfo : TooltipRefInfo, IIdentifiable
	{
		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x06007920 RID: 31008 RVA: 0x0010DE07 File Offset: 0x0010C007
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x0400343B RID: 13371
		public string id;

		// Token: 0x0400343C RID: 13372
		public string image;
	}
}
