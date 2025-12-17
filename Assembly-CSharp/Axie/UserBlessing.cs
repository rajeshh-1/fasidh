using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010F8 RID: 4344
	public class UserBlessing : IBlessingRef, IIdentifiable
	{
		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x0600843C RID: 33852 RVA: 0x00131794 File Offset: 0x0012F994
		[JsonIgnore]
		public string BlessingId
		{
			get
			{
				return this.blessingID;
			}
		}

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x0600843D RID: 33853 RVA: 0x00131794 File Offset: 0x0012F994
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.blessingID;
			}
		}

		// Token: 0x0600843E RID: 33854 RVA: 0x0013179C File Offset: 0x0012F99C
		public string LDesc()
		{
			return I2L.SafeGet(string.Format("Blessing/{0}_{1}.desc", this.blessingID, this.stack), null, null);
		}

		// Token: 0x04003DC3 RID: 15811
		public string blessingID;

		// Token: 0x04003DC4 RID: 15812
		public int stack;

		// Token: 0x04003DC5 RID: 15813
		public long expiredAt;
	}
}
