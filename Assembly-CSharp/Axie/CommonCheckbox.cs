using System;
using TMPro;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200091B RID: 2331
	public class CommonCheckbox : MyToggle
	{
		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06006195 RID: 24981 RVA: 0x000BEF69 File Offset: 0x000BD169
		// (set) Token: 0x06006196 RID: 24982 RVA: 0x000BEF71 File Offset: 0x000BD171
		public object Data { get; private set; }

		// Token: 0x06006197 RID: 24983 RVA: 0x000BEF7A File Offset: 0x000BD17A
		public void SetInfo(object data, string txtDisplay, bool isTurnOn)
		{
			this.Data = data;
			base.isOn = isTurnOn;
			this.txt.SafeText(txtDisplay);
			this.OnValidate();
		}

		// Token: 0x04002259 RID: 8793
		public Image icon;

		// Token: 0x0400225A RID: 8794
		public TextMeshProUGUI txt;
	}
}
