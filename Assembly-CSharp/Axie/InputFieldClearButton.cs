using System;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011E5 RID: 4581
	public class InputFieldClearButton : Button
	{
		// Token: 0x0600881F RID: 34847 RVA: 0x0013CBBC File Offset: 0x0013ADBC
		protected override void Awake()
		{
			base.Awake();
			if (this.inputField == null)
			{
				this.inputField = base.GetComponentInParent<TMP_InputField>();
				if (this.inputField != null)
				{
					this.inputField.onValueChanged.RemoveListener(new UnityAction<string>(this.OnInputChanged));
					this.inputField.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
				}
			}
		}

		// Token: 0x06008820 RID: 34848 RVA: 0x0013CC2F File Offset: 0x0013AE2F
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			if (!base.targetGraphic.enabled)
			{
				return;
			}
			if (this.inputField != null)
			{
				this.inputField.text = "";
			}
		}

		// Token: 0x06008821 RID: 34849 RVA: 0x0013CC64 File Offset: 0x0013AE64
		private void OnInputChanged(string text)
		{
			base.targetGraphic.enabled = text.IsOk();
		}

		// Token: 0x0400407B RID: 16507
		private TMP_InputField inputField;
	}
}
