using System;
using TMPro;
using UnityEngine;

namespace Core
{
	// Token: 0x020013DC RID: 5084
	[RequireComponent(typeof(TextMeshProUGUI))]
	[DisallowMultipleComponent]
	public class TMP_Localized : MonoBehaviour
	{
		// Token: 0x060091F1 RID: 37361 RVA: 0x0015DC60 File Offset: 0x0015BE60
		private void Awake()
		{
			this._textComponent = base.GetComponent<TextMeshProUGUI>();
			this.RefreshText(null);
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.RefreshText));
		}

		// Token: 0x060091F2 RID: 37362 RVA: 0x0015DC86 File Offset: 0x0015BE86
		public void SetKey(string key)
		{
			this._key = key;
			this.RefreshText(null);
		}

		// Token: 0x060091F3 RID: 37363 RVA: 0x0015DC98 File Offset: 0x0015BE98
		private void RefreshText(LocalizationUpdateSignal _ = null)
		{
			L10NSystem instance = Locator<L10NSystem>.Instance;
			if (instance == null || this._textComponent == null)
			{
				return;
			}
			this._textComponent.text = instance.GetText(this._key, LanguageCode.none);
		}

		// Token: 0x0400470C RID: 18188
		[SerializeField]
		private string _key;

		// Token: 0x0400470D RID: 18189
		private TextMeshProUGUI _textComponent;
	}
}
