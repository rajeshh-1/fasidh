using System;

namespace Axie
{
	// Token: 0x02000D3E RID: 3390
	public interface INotificationView
	{
		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x0600758A RID: 30090
		bool IsShow { get; }

		// Token: 0x0600758B RID: 30091
		void CheckNotify();

		// Token: 0x0600758C RID: 30092
		void DoCheckNotify();

		// Token: 0x0600758D RID: 30093
		void OnCheckedNotify();
	}
}
