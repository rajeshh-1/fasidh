using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000F2F RID: 3887
	[Serializable]
	public class TokenPayload
	{
		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x06007CC9 RID: 31945 RVA: 0x0011655E File Offset: 0x0011475E
		public bool isGuest
		{
			get
			{
				return this.roles.Contains("guest");
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x06007CCA RID: 31946 RVA: 0x00116570 File Offset: 0x00114770
		public bool isScholar
		{
			get
			{
				return this.roles.Contains("scholar");
			}
		}

		// Token: 0x04003798 RID: 14232
		public string id;

		// Token: 0x04003799 RID: 14233
		public List<string> roles = new List<string>();

		// Token: 0x0400379A RID: 14234
		public List<string> scp = new List<string>();

		// Token: 0x0400379B RID: 14235
		public bool act;

		// Token: 0x0400379C RID: 14236
		public string roninAddress = string.Empty;

		// Token: 0x0400379D RID: 14237
		public long exp;

		// Token: 0x0400379E RID: 14238
		public long iat;

		// Token: 0x0400379F RID: 14239
		public string iss;

		// Token: 0x040037A0 RID: 14240
		public string sub;
	}
}
