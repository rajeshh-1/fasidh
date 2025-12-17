using System;
using Axie.Toast.Core;
using TMPro;
using UnityEngine;

namespace Axie.Toast.Origin
{
	// Token: 0x020012A9 RID: 4777
	public class CompletedToastView : ToastViewBase<CompletedToast>
	{
		// Token: 0x06008C2D RID: 35885 RVA: 0x0014C17D File Offset: 0x0014A37D
		protected override void OnFilledData()
		{
			this.txtMessage.text = this.data.Message;
		}

		// Token: 0x040042FF RID: 17151
		[SerializeField]
		private TextMeshProUGUI txtMessage;
	}
}
