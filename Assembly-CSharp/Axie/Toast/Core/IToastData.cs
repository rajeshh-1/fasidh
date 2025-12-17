using System;

namespace Axie.Toast.Core
{
	// Token: 0x020012B7 RID: 4791
	public interface IToastData
	{
		// Token: 0x17001808 RID: 6152
		// (get) Token: 0x06008C62 RID: 35938
		string SessionId { get; }

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x06008C63 RID: 35939
		float Duration { get; }

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x06008C64 RID: 35940
		// (set) Token: 0x06008C65 RID: 35941
		float ExpiredTime { get; set; }

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x06008C66 RID: 35942
		// (set) Token: 0x06008C67 RID: 35943
		Type ContainerType { get; set; }
	}
}
