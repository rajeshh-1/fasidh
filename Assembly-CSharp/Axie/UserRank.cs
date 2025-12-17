using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200110C RID: 4364
	public class UserRank : IIdentifiable, IRankRef
	{
		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x0600846A RID: 33898 RVA: 0x00131B89 File Offset: 0x0012FD89
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.userID;
			}
		}

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x0600846B RID: 33899 RVA: 0x00131B91 File Offset: 0x0012FD91
		[JsonIgnore]
		public SeasonRank Rank
		{
			get
			{
				return this.rank;
			}
		}

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x0600846C RID: 33900 RVA: 0x00131B99 File Offset: 0x0012FD99
		[JsonIgnore]
		public int Tier
		{
			get
			{
				return this.tier;
			}
		}

		// Token: 0x0600846D RID: 33901 RVA: 0x00131BA1 File Offset: 0x0012FDA1
		public override string ToString()
		{
			return string.Format("{0}-{1}-{2}", this.Rank, this.tier, this.vstar);
		}

		// Token: 0x04003DFF RID: 15871
		public string userID;

		// Token: 0x04003E00 RID: 15872
		public string name;

		// Token: 0x04003E01 RID: 15873
		public SeasonRank rank;

		// Token: 0x04003E02 RID: 15874
		public int tier;

		// Token: 0x04003E03 RID: 15875
		public int topRank;

		// Token: 0x04003E04 RID: 15876
		public int vstar;
	}
}
