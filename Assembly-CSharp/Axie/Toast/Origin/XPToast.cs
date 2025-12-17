using System;
using Axie.Toast.Core;
using UnityEngine.Events;

namespace Axie.Toast.Origin
{
	// Token: 0x020012B1 RID: 4785
	public class XPToast : ToastData
	{
		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06008C46 RID: 35910 RVA: 0x0014C35F File Offset: 0x0014A55F
		public UnityEvent<XPToast> OnClick { get; } = new UnityEvent<XPToast>();

		// Token: 0x06008C47 RID: 35911 RVA: 0x0014C367 File Offset: 0x0014A567
		public XPToast(PubNubMessage.XPData xpData)
		{
			this.data = xpData;
			base.Duration = 4f;
		}

		// Token: 0x0400430A RID: 17162
		public PubNubMessage.XPData data;
	}
}
