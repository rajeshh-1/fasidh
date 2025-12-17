using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200078A RID: 1930
	public class BanishPileView : MonoBehaviour
	{
		// Token: 0x06005A63 RID: 23139 RVA: 0x000A40CC File Offset: 0x000A22CC
		private void OnValidate()
		{
			if (this.text == null)
			{
				this.text = base.GetComponentInChildren<TextMeshProUGUI>();
			}
		}

		// Token: 0x06005A64 RID: 23140 RVA: 0x000A40E8 File Offset: 0x000A22E8
		public void SetValue(int val)
		{
			this.text.SafeText(val);
		}

		// Token: 0x04001AFB RID: 6907
		public TextMeshProUGUI text;
	}
}
