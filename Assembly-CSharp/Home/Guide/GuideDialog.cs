using System;
using System.Collections;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Home.Guide
{
	// Token: 0x0200013D RID: 317
	public class GuideDialog : BaseUIView
	{
		// Token: 0x06000892 RID: 2194 RVA: 0x000107B1 File Offset: 0x0000E9B1
		public void OnButtonCloseClicked()
		{
			this.Hide();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00017A3E File Offset: 0x00015C3E
		private void OnEnable()
		{
			this.ShowContent(false);
			base.StartCoroutine(this.ForceUpdateLayout());
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00017A54 File Offset: 0x00015C54
		private IEnumerator ForceUpdateLayout()
		{
			ScrollRect scrollRect = base.GetComponentInChildren<ScrollRect>();
			if (scrollRect == null)
			{
				this.ShowContent(true);
				yield break;
			}
			yield return null;
			LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
			yield return null;
			this.ShowContent(true);
			yield break;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00017A64 File Offset: 0x00015C64
		private void ShowContent(bool show)
		{
			CanvasGroup componentInChildren = base.GetComponentInChildren<CanvasGroup>();
			if (componentInChildren == null)
			{
				return;
			}
			componentInChildren.alpha = (show ? 1f : 0f);
		}
	}
}
