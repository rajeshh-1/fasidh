using System;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001134 RID: 4404
	[RequireComponent(typeof(Button))]
	public class ButtonSound : MonoBehaviour
	{
		// Token: 0x06008523 RID: 34083 RVA: 0x001338C2 File Offset: 0x00131AC2
		private void Awake()
		{
			this.OnValidate();
			this.button.onClick.AddListener(new UnityAction(this.PlaySound));
		}

		// Token: 0x06008524 RID: 34084 RVA: 0x001338E6 File Offset: 0x00131AE6
		private void OnValidate()
		{
			if (this.button == null)
			{
				this.button = base.GetComponent<Button>();
			}
		}

		// Token: 0x06008525 RID: 34085 RVA: 0x00133902 File Offset: 0x00131B02
		public void PlaySound()
		{
			UnitySingleton<AudioManager>.instance.PlaySfxSound("positive_click", null);
		}

		// Token: 0x04003E82 RID: 16002
		public Button button;
	}
}
