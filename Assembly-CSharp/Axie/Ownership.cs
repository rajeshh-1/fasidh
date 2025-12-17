using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000EF4 RID: 3828
	public class Ownership
	{
		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x06007B92 RID: 31634 RVA: 0x00113F96 File Offset: 0x00112196
		[JsonIgnore]
		public long ExpiredTime
		{
			get
			{
				return this.delegationExpireAt;
			}
		}

		// Token: 0x04003677 RID: 13943
		public string delegatorID;

		// Token: 0x04003678 RID: 13944
		public string delegateeID;

		// Token: 0x04003679 RID: 13945
		public long delegationExpireAt;

		// Token: 0x0400367A RID: 13946
		public long lastDelegateTime;

		// Token: 0x0400367B RID: 13947
		public long lastTransferTime;

		// Token: 0x0400367C RID: 13948
		public long updatedAt;

		// Token: 0x0400367D RID: 13949
		[JsonIgnore]
		public DelegateeMorphPermission delegateeMorphPermission;

		// Token: 0x0400367E RID: 13950
		[JsonIgnore]
		public long morphPermissionFetchTime;
	}
}
