using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000DD0 RID: 3536
	public class VerifyCodeDialogBase : BaseUIView
	{
		// Token: 0x0600785C RID: 30812 RVA: 0x0010CECC File Offset: 0x0010B0CC
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (VerifyCodeDialogBase.ViewData)initData;
			this.buttonResend.SafeActive(this.viewData.isShowButtonResend);
			this.txtResendEmail.SafeActive(this.viewData.isShowRemainTime);
			this.codeInputField.SafeText(string.Empty);
		}

		// Token: 0x0600785D RID: 30813 RVA: 0x0010CF21 File Offset: 0x0010B121
		protected override void OnShown()
		{
			base.OnShown();
			this.ResetTimer();
		}

		// Token: 0x0600785E RID: 30814 RVA: 0x0010CF30 File Offset: 0x0010B130
		private void Start()
		{
			this.codeInputField.onSelect.AddListener(delegate(string t)
			{
				this.OnCodeChanged(t);
			});
			this.codeInputField.onValueChanged.AddListener(delegate(string t)
			{
				this.OnCodeChanged(t);
			});
			this.codeInputField.onEndEdit.AddListener(delegate(string t)
			{
				this.OnEndEdit();
			});
		}

		// Token: 0x0600785F RID: 30815 RVA: 0x0010CF94 File Offset: 0x0010B194
		private void Update()
		{
			if (!this.viewData.isShowRemainTime)
			{
				return;
			}
			if (Time.realtimeSinceStartup - this.localTime >= 1f)
			{
				this.localTime = Time.realtimeSinceStartup;
				if (this.remainSecond > 0)
				{
					this.remainSecond--;
				}
			}
			this.UpdateUI();
		}

		// Token: 0x06007860 RID: 30816 RVA: 0x0010CFEC File Offset: 0x0010B1EC
		protected virtual void UpdateUI()
		{
			if (this.remainSecond >= 0)
			{
				this.txtResendEmail.SafeText(I2L.resend_email_after_duration.Replace("{number}", this.remainSecond.ToString()));
			}
			this.buttonResend.SafeInteractable(this.remainSecond <= 0);
		}

		// Token: 0x06007861 RID: 30817 RVA: 0x0010D03E File Offset: 0x0010B23E
		public virtual void VerifySucceed(Action callback)
		{
			this.Hide();
			if (callback != null)
			{
				callback();
			}
		}

		// Token: 0x06007862 RID: 30818 RVA: 0x0010D04F File Offset: 0x0010B24F
		public virtual void ShowErrorMessage(string message)
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, message, true, null, true);
		}

		// Token: 0x06007863 RID: 30819 RVA: 0x0010D065 File Offset: 0x0010B265
		public void OnResend()
		{
			VerifyCodeDialogBase.ViewData viewData = this.viewData;
			if (viewData != null)
			{
				UnityAction<VerifyCodeDialogBase> funcResend = viewData.funcResend;
				if (funcResend != null)
				{
					funcResend(this);
				}
			}
			this.Resend();
		}

		// Token: 0x06007864 RID: 30820 RVA: 0x0010D08C File Offset: 0x0010B28C
		public void OnSubmit()
		{
			string text = this.codeInputField.text;
			if (text.IsNullOrEmpty())
			{
				this.ShowErrorMessage(I2L.this_field_cannot_be_empty);
				return;
			}
			VerifyCodeDialogBase.ViewData viewData = this.viewData;
			if (viewData == null)
			{
				return;
			}
			UnityAction<VerifyCodeDialogBase, string> funcSubmit = viewData.funcSubmit;
			if (funcSubmit == null)
			{
				return;
			}
			funcSubmit(this, text);
		}

		// Token: 0x06007865 RID: 30821 RVA: 0x0010D0D5 File Offset: 0x0010B2D5
		public void OnSelect()
		{
			this.codeInputField.Select();
			this.codeInputField.ActivateInputField();
		}

		// Token: 0x06007866 RID: 30822 RVA: 0x0010D0ED File Offset: 0x0010B2ED
		[Button]
		public void ResetTimer()
		{
			this.remainSecond = 45;
		}

		// Token: 0x06007867 RID: 30823 RVA: 0x0010D0F7 File Offset: 0x0010B2F7
		[Button]
		public void Clear()
		{
			this.codeInputField.SetTextWithoutNotify("");
		}

		// Token: 0x06007868 RID: 30824 RVA: 0x0010D10C File Offset: 0x0010B30C
		private void OnCodeChanged(string text)
		{
			int caretPosition = this.codeInputField.caretPosition;
			for (int i = 0; i < this.highlighters.Count; i++)
			{
				this.highlighters[i].SafeActive(i == text.Length);
			}
			if (text.Length == this.highlighters.Count)
			{
				this.highlighters.Last<Image>().SafeActive(true);
			}
			this.CodeChanged(text);
		}

		// Token: 0x06007869 RID: 30825 RVA: 0x0010D180 File Offset: 0x0010B380
		private void OnEndEdit()
		{
			for (int i = 0; i < this.highlighters.Count; i++)
			{
				this.highlighters[i].SafeActive(false);
			}
		}

		// Token: 0x0600786A RID: 30826 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Resend()
		{
		}

		// Token: 0x0600786B RID: 30827 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void CodeChanged(string text)
		{
		}

		// Token: 0x04003304 RID: 13060
		[SerializeField]
		protected TMP_InputField codeInputField;

		// Token: 0x04003305 RID: 13061
		[SerializeField]
		protected List<Image> highlighters;

		// Token: 0x04003306 RID: 13062
		[SerializeField]
		protected Button buttonResend;

		// Token: 0x04003307 RID: 13063
		[SerializeField]
		protected TextMeshProUGUI txtResendEmail;

		// Token: 0x04003308 RID: 13064
		protected VerifyCodeDialogBase.ViewData viewData;

		// Token: 0x04003309 RID: 13065
		protected int remainSecond = 45;

		// Token: 0x0400330A RID: 13066
		protected const int resendDuration = 45;

		// Token: 0x0400330B RID: 13067
		protected float localTime;

		// Token: 0x02000DD1 RID: 3537
		public class ViewData
		{
			// Token: 0x0400330C RID: 13068
			public string title;

			// Token: 0x0400330D RID: 13069
			public string description;

			// Token: 0x0400330E RID: 13070
			public string email;

			// Token: 0x0400330F RID: 13071
			public bool isShowButtonResend = true;

			// Token: 0x04003310 RID: 13072
			public bool isShowRemainTime = true;

			// Token: 0x04003311 RID: 13073
			public UnityAction<VerifyCodeDialogBase> funcResend;

			// Token: 0x04003312 RID: 13074
			public UnityAction<VerifyCodeDialogBase, string> funcSubmit;

			// Token: 0x04003313 RID: 13075
			public UnityAction onClose;
		}
	}
}
