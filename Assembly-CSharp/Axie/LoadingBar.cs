using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000EC2 RID: 3778
	public class LoadingBar : MonoBehaviour
	{
		// Token: 0x06007A88 RID: 31368 RVA: 0x001103D6 File Offset: 0x0010E5D6
		public void SetProcess(float progress)
		{
			this.targetProgress = progress;
		}

		// Token: 0x06007A89 RID: 31369 RVA: 0x001103DF File Offset: 0x0010E5DF
		private void Update()
		{
			this.currentProgress += 0.033333335f;
			this.currentProgress = Mathf.Min(this.currentProgress, this.targetProgress);
			this.UpdateUI();
		}

		// Token: 0x06007A8A RID: 31370 RVA: 0x00110410 File Offset: 0x0010E610
		private void UpdateUI()
		{
			Vector2 anchoredPosition = this.fillProcessBar.anchoredPosition;
			anchoredPosition.x = this.currentProgress * this.fillProcessBar.sizeDelta.x;
			this.fillProcessBar.anchoredPosition = anchoredPosition;
			int num = (int)(this.currentProgress * 100f);
			this.processText.text = string.Format("{0}%", num);
		}

		// Token: 0x040035C3 RID: 13763
		[SerializeField]
		private RectTransform fillProcessBar;

		// Token: 0x040035C4 RID: 13764
		[SerializeField]
		private TextMeshProUGUI processText;

		// Token: 0x040035C5 RID: 13765
		private const float kProgressSpeed = 0.033333335f;

		// Token: 0x040035C6 RID: 13766
		private float currentProgress;

		// Token: 0x040035C7 RID: 13767
		private float targetProgress;
	}
}
