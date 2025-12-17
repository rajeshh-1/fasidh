using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200093E RID: 2366
	public class ToggleImageComp : MonoBehaviour
	{
		// Token: 0x0600625C RID: 25180 RVA: 0x000C17F3 File Offset: 0x000BF9F3
		private void Awake()
		{
			this.OnSliderValueChange(this.toggle.isOn);
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x0600625D RID: 25181 RVA: 0x000C1806 File Offset: 0x000BFA06
		// (set) Token: 0x0600625E RID: 25182 RVA: 0x000C1813 File Offset: 0x000BFA13
		public bool IsOn
		{
			get
			{
				return this.toggle.isOn;
			}
			set
			{
				this.toggle.isOn = value;
			}
		}

		// Token: 0x0600625F RID: 25183 RVA: 0x000C1821 File Offset: 0x000BFA21
		public void AddListener(UnityAction<bool> onValueChange)
		{
			this.toggle.onValueChanged.AddListener(onValueChange);
		}

		// Token: 0x06006260 RID: 25184 RVA: 0x000C1834 File Offset: 0x000BFA34
		public void RemoveListener(UnityAction<bool> onValueChange)
		{
			this.toggle.onValueChanged.RemoveListener(onValueChange);
		}

		// Token: 0x06006261 RID: 25185 RVA: 0x000C1847 File Offset: 0x000BFA47
		public void RemoveAllListener()
		{
			this.toggle.onValueChanged.RemoveAllListeners();
		}

		// Token: 0x06006262 RID: 25186 RVA: 0x000C1859 File Offset: 0x000BFA59
		public void SetContent(string text)
		{
			this.content.SafeText(text);
		}

		// Token: 0x06006263 RID: 25187 RVA: 0x000C1867 File Offset: 0x000BFA67
		public void OnSliderValueChange(bool isOn)
		{
			this.onImgObj.SafeActive(isOn);
			this.offImgObj.SafeActive(!isOn);
		}

		// Token: 0x040022DD RID: 8925
		[SerializeField]
		private GameObject onImgObj;

		// Token: 0x040022DE RID: 8926
		[SerializeField]
		private GameObject offImgObj;

		// Token: 0x040022DF RID: 8927
		[SerializeField]
		private Toggle toggle;

		// Token: 0x040022E0 RID: 8928
		[SerializeField]
		private TextMeshProUGUI content;
	}
}
