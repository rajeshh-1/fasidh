using System;
using System.Collections;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Axie.Tutorial
{
	// Token: 0x02001272 RID: 4722
	[RequireComponent(typeof(RectTransform))]
	public class BubbleView : MonoBehaviour
	{
		// Token: 0x06008B53 RID: 35667 RVA: 0x00147BB8 File Offset: 0x00145DB8
		[Button]
		public void Show(TextAnchor pivot, string message, TextAlignmentOptions alignment, float hideAfter = -1f)
		{
			base.gameObject.SetActive(true);
			this.text.text = message;
			this.text.alignment = alignment;
			for (int i = 0; i < this.triangleParent.childCount; i++)
			{
				Transform child = this.triangleParent.GetChild(i);
				child.SafeActive(child.name == pivot.ToString());
			}
			base.StartCoroutine(this.WaitToHide(hideAfter));
		}

		// Token: 0x06008B54 RID: 35668 RVA: 0x00147C37 File Offset: 0x00145E37
		private IEnumerator WaitToHide(float delay)
		{
			if (delay < 0.001f)
			{
				yield break;
			}
			yield return new WaitForSeconds(delay);
			this.Hide();
			yield break;
		}

		// Token: 0x06008B55 RID: 35669 RVA: 0x0000804A File Offset: 0x0000624A
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0400422F RID: 16943
		public TextMeshProUGUI text;

		// Token: 0x04004230 RID: 16944
		public Transform triangleParent;
	}
}
