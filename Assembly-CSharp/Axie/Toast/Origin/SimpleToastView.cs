using System;
using Axie.Toast.Core;
using TMPro;
using UnityEngine;

namespace Axie.Toast.Origin
{
	// Token: 0x020012B0 RID: 4784
	public class SimpleToastView : ToastViewBase<SimpleToast>
	{
		// Token: 0x06008C44 RID: 35908 RVA: 0x0014C33F File Offset: 0x0014A53F
		protected override void OnFilledData()
		{
			this.txtMessage.text = this.data.Message;
		}

		// Token: 0x04004309 RID: 17161
		[SerializeField]
		private TextMeshProUGUI txtMessage;
	}
}
