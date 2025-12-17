using System;
using Axie.Toast.Core;
using UnityEngine.Events;

namespace Axie.Toast.Origin
{
	// Token: 0x020012A6 RID: 4774
	public class ClickableToast : ToastData
	{
		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x06008C23 RID: 35875 RVA: 0x0014C0D8 File Offset: 0x0014A2D8
		// (set) Token: 0x06008C24 RID: 35876 RVA: 0x0014C0E0 File Offset: 0x0014A2E0
		public string Message { get; protected set; }

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x06008C25 RID: 35877 RVA: 0x0014C0E9 File Offset: 0x0014A2E9
		public UnityEvent<ClickableToast> OnClick { get; } = new UnityEvent<ClickableToast>();

		// Token: 0x06008C26 RID: 35878 RVA: 0x0014C0F1 File Offset: 0x0014A2F1
		public ClickableToast(float duration, string message, UnityAction<ClickableToast> onClick)
		{
			base.Duration = duration;
			this.Message = message;
			this.OnClick.AddListener(onClick);
		}
	}
}
