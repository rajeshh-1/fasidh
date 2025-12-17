using System;

namespace Axie.Toast.Core
{
	// Token: 0x020012B9 RID: 4793
	public interface IToastManager
	{
		// Token: 0x06008C70 RID: 35952
		void SetMaxShowingToast(int amount);

		// Token: 0x06008C71 RID: 35953
		void SetMaxShowingToast(int amount, Type containerType);

		// Token: 0x06008C72 RID: 35954
		void DoQueue(IToastData toastData);

		// Token: 0x06008C73 RID: 35955
		void DoLock();

		// Token: 0x06008C74 RID: 35956
		void DoUnlock();
	}
}
