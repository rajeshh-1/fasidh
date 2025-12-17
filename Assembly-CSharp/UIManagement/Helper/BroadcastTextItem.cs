using System;
using MobileConsole;
using TMPro;
using UnityEngine;

namespace UIManagement.Helper
{
	// Token: 0x020001E0 RID: 480
	public class BroadcastTextItem : BroadcastItem
	{
		// Token: 0x06000BFE RID: 3070 RVA: 0x000225DB File Offset: 0x000207DB
		public override void Init(BroadCastItemData theData)
		{
			base.Init(theData);
			this.txtMessage.gameObject.SetActive(false);
			this.txtMessage.text = theData.message;
			this.data = (theData as BroadCastTextItemData);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00022612 File Offset: 0x00020812
		[Button]
		public override void Run()
		{
			base.Run();
			this.beginTime = Time.realtimeSinceStartup;
			this.txtMessage.alpha = 0f;
			this.txtMessage.gameObject.SetActive(true);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00022648 File Offset: 0x00020848
		private void Update()
		{
			if (!base.IsRunning || this.data == null)
			{
				return;
			}
			float num = Time.realtimeSinceStartup - this.beginTime;
			float num2 = this.data.duration - num;
			this.txtMessage.alpha = num2 / this.data.duration;
			if (num2 <= 0f)
			{
				base.IsRunning = false;
			}
		}

		// Token: 0x04000742 RID: 1858
		[SerializeField]
		private TextMeshProUGUI txtMessage;

		// Token: 0x04000743 RID: 1859
		public BroadCastTextItemData data;

		// Token: 0x04000744 RID: 1860
		private float beginTime;
	}
}
