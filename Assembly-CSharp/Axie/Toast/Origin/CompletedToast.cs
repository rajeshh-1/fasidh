using System;
using Axie.Toast.Core;

namespace Axie.Toast.Origin
{
	// Token: 0x020012A8 RID: 4776
	public class CompletedToast : ToastData
	{
		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x06008C2A RID: 35882 RVA: 0x0014C156 File Offset: 0x0014A356
		// (set) Token: 0x06008C2B RID: 35883 RVA: 0x0014C15E File Offset: 0x0014A35E
		public string Message { get; protected set; }

		// Token: 0x06008C2C RID: 35884 RVA: 0x0014C167 File Offset: 0x0014A367
		public CompletedToast(string message, float duration = 4f)
		{
			base.Duration = duration;
			this.Message = message;
		}
	}
}
