using System;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CD7 RID: 3287
	public class LoginDialog_v2 : BaseUIView
	{
		// Token: 0x060072F5 RID: 29429 RVA: 0x000FC9C8 File Offset: 0x000FABC8
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (LoginDialog_v2.ViewData)initData;
			this.txtErrorMessage.SafeActive(false);
			this.imgEmailValidateIndicator.SafeActive(false);
			this.imgPasswordValidateIndicator.SafeActive(false);
			this.inputEmail.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
			this.inputPassword.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
		}

		// Token: 0x060072F6 RID: 29430 RVA: 0x000FCA3D File Offset: 0x000FAC3D
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			LoginDialog_v2.ViewData viewData = this.viewData;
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

		// Token: 0x060072F7 RID: 29431 RVA: 0x000FCA5F File Offset: 0x000FAC5F
		private void OnInputChanged(string text)
		{
			this.txtErrorMessage.SafeActive(false);
			this.imgEmailValidateIndicator.SafeActive(false);
			this.imgPasswordValidateIndicator.SafeActive(false);
		}

		// Token: 0x060072F8 RID: 29432 RVA: 0x000FCA85 File Offset: 0x000FAC85
		public void OnClick_PasswordInfo()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.title_password_requirements, I2L.content_password_requirements, false, null, true);
		}

		// Token: 0x060072F9 RID: 29433 RVA: 0x000FCAA0 File Offset: 0x000FACA0
		public void OnClick_SignIn()
		{
			string email = this.inputEmail.text.Trim().ToLower();
			string text = this.inputPassword.text;
			Action <>9__3;
			LoginPopup.LoginWithEmailPassword(email, text, delegate
			{
				this.Hide();
				LoginDialog_v2.ViewData viewData = this.viewData;
				if (viewData == null)
				{
					return;
				}
				UnityAction<bool> onLoggedIn = viewData.onLoggedIn;
				if (onLoggedIn == null)
				{
					return;
				}
				onLoggedIn(false);
			}, delegate(string token)
			{
				string email = email;
				Action onVerifiedCallback;
				if ((onVerifiedCallback = <>9__3) == null)
				{
					onVerifiedCallback = (<>9__3 = delegate()
					{
						this.Hide();
						LoginDialog_v2.ViewData viewData = this.viewData;
						if (viewData == null)
						{
							return;
						}
						UnityAction<bool> onLoggedIn = viewData.onLoggedIn;
						if (onLoggedIn == null)
						{
							return;
						}
						onLoggedIn(false);
					});
				}
				LoginPopup.ShowVerifyCode(email, token, onVerifiedCallback);
			}, delegate(bool validEmail, bool validPassword, string errorMessage)
			{
				this.txtErrorMessage.text = errorMessage;
				this.txtErrorMessage.SafeActive(true);
				this.imgEmailValidateIndicator.SafeActive(!validEmail);
				this.imgPasswordValidateIndicator.SafeActive(!validPassword);
			});
		}

		// Token: 0x04003035 RID: 12341
		[SerializeField]
		private TMP_InputField inputEmail;

		// Token: 0x04003036 RID: 12342
		[SerializeField]
		private TMP_InputField inputPassword;

		// Token: 0x04003037 RID: 12343
		[SerializeField]
		private TextMeshProUGUI txtErrorMessage;

		// Token: 0x04003038 RID: 12344
		[SerializeField]
		private Image imgEmailValidateIndicator;

		// Token: 0x04003039 RID: 12345
		[SerializeField]
		private Image imgPasswordValidateIndicator;

		// Token: 0x0400303A RID: 12346
		private LoginDialog_v2.ViewData viewData;

		// Token: 0x02000CD8 RID: 3288
		public class ViewData
		{
			// Token: 0x0400303B RID: 12347
			public UnityAction<bool> onLoggedIn;

			// Token: 0x0400303C RID: 12348
			public UnityAction onClose;
		}
	}
}
