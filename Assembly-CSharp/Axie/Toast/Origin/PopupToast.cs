using System;
using Axie.Toast.Core;

namespace Axie.Toast.Origin
{
	// Token: 0x020012AD RID: 4781
	public class PopupToast : ToastData
	{
		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x06008C3B RID: 35899 RVA: 0x0014C2D1 File Offset: 0x0014A4D1
		// (set) Token: 0x06008C3C RID: 35900 RVA: 0x0014C2D9 File Offset: 0x0014A4D9
		public string Message { get; protected set; }

		// Token: 0x06008C3D RID: 35901 RVA: 0x0014C2E2 File Offset: 0x0014A4E2
		public PopupToast(float duration, string message)
		{
			base.Duration = duration;
			this.Message = message;
		}
	}
}
