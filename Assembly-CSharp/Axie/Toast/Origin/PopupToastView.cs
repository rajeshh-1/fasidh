using System;
using Axie.Toast.Core;
using TMPro;
using UnityEngine;

namespace Axie.Toast.Origin
{
	// Token: 0x020012AE RID: 4782
	public class PopupToastView : ToastViewBase<PopupToast>
	{
		// Token: 0x06008C3E RID: 35902 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x06008C3F RID: 35903 RVA: 0x0014C2F8 File Offset: 0x0014A4F8
		protected override void OnFilledData()
		{
			this.txtMessage.text = this.data.Message;
		}

		// Token: 0x04004307 RID: 17159
		[SerializeField]
		private TextMeshProUGUI txtMessage;
	}
}
