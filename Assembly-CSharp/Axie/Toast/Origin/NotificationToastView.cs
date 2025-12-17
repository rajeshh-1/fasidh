using System;
using System.Collections;
using Axie.Toast.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Toast.Origin
{
	// Token: 0x020012AB RID: 4779
	public class NotificationToastView : ToastViewBase<NotificationToast>
	{
		// Token: 0x06008C32 RID: 35890 RVA: 0x0014C1C4 File Offset: 0x0014A3C4
		protected override void OnFilledData()
		{
			this.txtMessage.text = this.data.Message;
			base.StartCoroutine(this.RebuildLayout());
		}

		// Token: 0x06008C33 RID: 35891 RVA: 0x0014C1E9 File Offset: 0x0014A3E9
		protected IEnumerator RebuildLayout()
		{
			yield return new WaitForEndOfFrame();
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.txtMessage.rectTransform);
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.txtMessage2.rectTransform);
			yield return new WaitForEndOfFrame();
			LayoutGroup[] componentsInParent = this.txtMessage.GetComponentsInParent<LayoutGroup>();
			for (int i = 0; i < componentsInParent.Length; i++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)componentsInParent[i].transform);
			}
			yield break;
		}

		// Token: 0x04004301 RID: 17153
		[SerializeField]
		private TextMeshProUGUI txtMessage;

		// Token: 0x04004302 RID: 17154
		[SerializeField]
		private TextMeshProUGUI txtMessage2;
	}
}
