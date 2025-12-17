using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000DD3 RID: 3539
	public class VerifyCodeDialog_v2 : VerifyCodeDialogBase
	{
		// Token: 0x06007873 RID: 30835 RVA: 0x0010D22C File Offset: 0x0010B42C
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this.dialogVerify.SafeActive(true);
			this.dialogSuccess.SafeActive(false);
			this.txtResendEmail.text = I2L.resend_verify_email_tip;
			this.txtSuccess.text = I2L.account_create_success;
			this.txtPlayWithEmail.text = I2L.play_with_email.Replace("{email}", this.viewData.email);
		}

		// Token: 0x06007874 RID: 30836 RVA: 0x0010D29D File Offset: 0x0010B49D
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			VerifyCodeDialogBase.ViewData viewData = this.viewData;
			if (viewData == null)
			{
				return;
			}
			UnityAction onClose = viewData.onClose;
			if (onClose == null)
			{
				return;
			}
			onClose();
		}

		// Token: 0x06007875 RID: 30837 RVA: 0x0010D2C0 File Offset: 0x0010B4C0
		protected override void UpdateUI()
		{
			this.buttonResend.SafeInteractable(this.remainSecond <= 0);
			if (this.remainSecond <= 0)
			{
				this.txtResend.text = I2L.resend;
				return;
			}
			this.txtResend.text = I2L.resend_email_after_duration.Replace("{number}", this.remainSecond.ToString() ?? "");
		}

		// Token: 0x06007876 RID: 30838 RVA: 0x0010D32C File Offset: 0x0010B52C
		public override void VerifySucceed(Action callback)
		{
			this.dialogVerify.SafeActive(false);
			this.dialogSuccess.SafeActive(true);
			this.txtPlayWithEmail.text = I2L.play_with_email.Replace("{email}", this.viewData.email);
			this._callback = callback;
		}

		// Token: 0x06007877 RID: 30839 RVA: 0x0010D37D File Offset: 0x0010B57D
		public override void ShowErrorMessage(string message)
		{
			this.txtErrorMessage.SafeActive(message.IsOk());
			this.txtErrorMessage.text = message;
		}

		// Token: 0x06007878 RID: 30840 RVA: 0x0010D39C File Offset: 0x0010B59C
		public void OnClick_Play()
		{
			this.Hide();
			Action callback = this._callback;
			if (callback == null)
			{
				return;
			}
			callback();
		}

		// Token: 0x06007879 RID: 30841 RVA: 0x0010D3B4 File Offset: 0x0010B5B4
		protected override void CodeChanged(string text)
		{
			if (text.Length < this.highlighters.Count)
			{
				this.txtErrorMessage.SafeActive(false);
			}
		}

		// Token: 0x0600787A RID: 30842 RVA: 0x0010D3D5 File Offset: 0x0010B5D5
		protected override void Resend()
		{
			this.txtErrorMessage.SafeActive(false);
		}

		// Token: 0x04003316 RID: 13078
		[SerializeField]
		private Transform dialogVerify;

		// Token: 0x04003317 RID: 13079
		[SerializeField]
		private Transform dialogSuccess;

		// Token: 0x04003318 RID: 13080
		[SerializeField]
		private TextMeshProUGUI txtSuccess;

		// Token: 0x04003319 RID: 13081
		[SerializeField]
		private TextMeshProUGUI txtPlayWithEmail;

		// Token: 0x0400331A RID: 13082
		[SerializeField]
		private TextMeshProUGUI txtErrorMessage;

		// Token: 0x0400331B RID: 13083
		[SerializeField]
		private TextMeshProUGUI txtResend;

		// Token: 0x0400331C RID: 13084
		private Action _callback;
	}
}
