using System;
using Axie.Toast.Core;

namespace Axie.Toast.Origin
{
	// Token: 0x020012AA RID: 4778
	public class NotificationToast : ToastData
	{
		// Token: 0x170017FF RID: 6143
		// (get) Token: 0x06008C2F RID: 35887 RVA: 0x0014C19D File Offset: 0x0014A39D
		// (set) Token: 0x06008C30 RID: 35888 RVA: 0x0014C1A5 File Offset: 0x0014A3A5
		public string Message { get; protected set; }

		// Token: 0x06008C31 RID: 35889 RVA: 0x0014C1AE File Offset: 0x0014A3AE
		public NotificationToast(string message, float duration = 4f)
		{
			base.Duration = duration;
			this.Message = message;
		}
	}
}
