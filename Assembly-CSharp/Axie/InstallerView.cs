using System;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F5A RID: 3930
	public class InstallerView : BaseUIView
	{
		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x06007D9F RID: 32159 RVA: 0x00118F04 File Offset: 0x00117104
		// (set) Token: 0x06007DA0 RID: 32160 RVA: 0x00118F0C File Offset: 0x0011710C
		public float Percentage
		{
			get
			{
				return this.percent;
			}
			set
			{
				this.percent = Mathf.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17001631 RID: 5681
		// (set) Token: 0x06007DA1 RID: 32161 RVA: 0x00118F24 File Offset: 0x00117124
		public string title
		{
			set
			{
				this.textTitle.SafeText(value);
			}
		}

		// Token: 0x17001632 RID: 5682
		// (set) Token: 0x06007DA2 RID: 32162 RVA: 0x00118F32 File Offset: 0x00117132
		public string description
		{
			set
			{
				this.textDescription.SafeText(value);
			}
		}

		// Token: 0x17001633 RID: 5683
		// (set) Token: 0x06007DA3 RID: 32163 RVA: 0x00118F40 File Offset: 0x00117140
		public string size
		{
			set
			{
				this.textSize.SafeText(value);
			}
		}

		// Token: 0x06007DA4 RID: 32164 RVA: 0x00118F4E File Offset: 0x0011714E
		private void Update()
		{
			this.uiPercent = Mathf.Lerp(this.uiPercent, this.percent, Time.deltaTime * 4f);
			this.downloadProgress.SetProcess(this.uiPercent);
		}

		// Token: 0x04003832 RID: 14386
		[SerializeField]
		private LoadingBar downloadProgress;

		// Token: 0x04003833 RID: 14387
		[SerializeField]
		private TextMeshProUGUI textTitle;

		// Token: 0x04003834 RID: 14388
		[SerializeField]
		private TextMeshProUGUI textDescription;

		// Token: 0x04003835 RID: 14389
		[SerializeField]
		private TextMeshProUGUI textSize;

		// Token: 0x04003836 RID: 14390
		private float uiPercent;

		// Token: 0x04003837 RID: 14391
		private float percent;
	}
}
