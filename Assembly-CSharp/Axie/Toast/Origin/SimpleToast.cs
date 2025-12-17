using System;
using Axie.Toast.Core;

namespace Axie.Toast.Origin
{
	// Token: 0x020012AF RID: 4783
	public class SimpleToast : ToastData
	{
		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x06008C41 RID: 35905 RVA: 0x0014C318 File Offset: 0x0014A518
		// (set) Token: 0x06008C42 RID: 35906 RVA: 0x0014C320 File Offset: 0x0014A520
		public string Message { get; protected set; }

		// Token: 0x06008C43 RID: 35907 RVA: 0x0014C329 File Offset: 0x0014A529
		public SimpleToast(float duration, string message)
		{
			base.Duration = duration;
			this.Message = message;
		}
	}
}
