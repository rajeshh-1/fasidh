using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011CD RID: 4557
	public class ButtonText : MonoBehaviour
	{
		// Token: 0x06008787 RID: 34695 RVA: 0x0013B5DC File Offset: 0x001397DC
		private void OnValidate()
		{
			if (this._button == null)
			{
				this._button = base.GetComponent<Button>();
			}
			if (this._text == null)
			{
				this._text = base.GetComponentInChildren<TMP_Text>();
			}
		}

		// Token: 0x06008788 RID: 34696 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x06008789 RID: 34697 RVA: 0x0013B612 File Offset: 0x00139812
		public Button Button
		{
			get
			{
				return this._button;
			}
		}

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x0600878A RID: 34698 RVA: 0x0013B61A File Offset: 0x0013981A
		public TMP_Text Text
		{
			get
			{
				return this._text;
			}
		}

		// Token: 0x0600878B RID: 34699 RVA: 0x0013B622 File Offset: 0x00139822
		public void SetText(string text)
		{
			this._text.SafeText(text);
		}

		// Token: 0x0600878C RID: 34700 RVA: 0x0013B630 File Offset: 0x00139830
		public void SetClickListener(UnityAction listener)
		{
			this._button.onClick.RemoveAllListeners();
			this._button.onClick.AddListener(listener);
		}

		// Token: 0x04004021 RID: 16417
		[SerializeField]
		private Button _button;

		// Token: 0x04004022 RID: 16418
		[SerializeField]
		private TMP_Text _text;
	}
}
