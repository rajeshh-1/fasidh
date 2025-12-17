using System;
using Axie.Toast.Core;
using TMPro;
using UnityEngine;

namespace Axie.Toast.Origin
{
	// Token: 0x020012A7 RID: 4775
	public class ClickableToastView : ToastViewBase<ClickableToast>
	{
		// Token: 0x06008C27 RID: 35879 RVA: 0x0014C11E File Offset: 0x0014A31E
		protected override void OnFilledData()
		{
			this.txtMessage.text = this.data.Message;
		}

		// Token: 0x06008C28 RID: 35880 RVA: 0x0014C136 File Offset: 0x0014A336
		public void OnClickButton()
		{
			this.data.OnClick.Invoke(this.data);
		}

		// Token: 0x040042FD RID: 17149
		[SerializeField]
		private TextMeshProUGUI txtMessage;
	}
}
