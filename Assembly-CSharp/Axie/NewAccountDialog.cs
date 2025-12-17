using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AxieCore.Singleton;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D29 RID: 3369
	public class NewAccountDialog : BaseUIView
	{
		// Token: 0x06007518 RID: 29976 RVA: 0x00103CAD File Offset: 0x00101EAD
		private void Start()
		{
			if (UnityEngine.Object.FindObjectOfType<TabNavigator>() == null)
			{
				base.gameObject.AddComponent<TabNavigator>();
			}
		}

		// Token: 0x06007519 RID: 29977 RVA: 0x00103CC8 File Offset: 0x00101EC8
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (NewAccountDialog.ViewData)initData;
			this.buttonSkip.SafeActive(this.viewData.skipable);
			this.buttonClose.SafeActive(this.viewData.closable);
			this.UpdateUI();
		}

		// Token: 0x0600751A RID: 29978 RVA: 0x00103D08 File Offset: 0x00101F08
		private void OnEnable()
		{
			if (this.viewData == null)
			{
				return;
			}
			this.UpdateUI();
		}

		// Token: 0x0600751B RID: 29979 RVA: 0x00103D1C File Offset: 0x00101F1C
		private void UpdateUI()
		{
			if (!this.viewData.registering)
			{
				this.tmpTitle.SafeText(I2L.link_account_title);
				this.tmpDescription.SafeText(I2L.link_account_tip);
				this.tmpButton.SafeText(I2L.link_account);
				this.inputName.transform.parent.SafeActive(false);
				return;
			}
			this.tmpTitle.SafeText(I2L.register_title);
			this.tmpDescription.SafeText(I2L.register_tip);
			this.tmpButton.SafeText(I2L.register);
			this.inputName.transform.parent.SafeActive(true);
		}

		// Token: 0x0600751C RID: 29980 RVA: 0x00103DC3 File Offset: 0x00101FC3
		public void OnClickSubmit()
		{
			if (!this.viewData.registering)
			{
				this.OnClickLinkAccount();
				return;
			}
			this.OnClickRegister();
		}

		// Token: 0x0600751D RID: 29981 RVA: 0x00103DDF File Offset: 0x00101FDF
		public void OnClickSkip()
		{
			this.Hide();
			UnityAction onSkip = this.viewData.onSkip;
			if (onSkip == null)
			{
				return;
			}
			onSkip();
		}

		// Token: 0x0600751E RID: 29982 RVA: 0x00103DFC File Offset: 0x00101FFC
		[Button]
		private void OnClickRegister()
		{
			string username = this.inputName.text.Trim();
			string email = this.inputEmail.text.Trim().ToLower();
			string text = this.inputPassword.text;
			NewAccountDialog.Register(username, email, text, base.viewProperty, delegate
			{
				this.Hide();
				NewAccountDialog.ViewData viewData = this.viewData;
				if (viewData == null)
				{
					return;
				}
				UnityAction onSuccess = viewData.onSuccess;
				if (onSuccess == null)
				{
					return;
				}
				onSuccess();
			}, delegate(bool validEmail, bool validPassword, string errorMessage)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, errorMessage, true, null, true);
			}, null);
		}

		// Token: 0x0600751F RID: 29983 RVA: 0x00103E74 File Offset: 0x00102074
		public static void Register(string username, string email, string password, ViewProperty viewProperty, Action onSuccess, Action<bool, bool, string> onError, Action onClose = null)
		{
			NewAccountDialog.<Register>d__17 <Register>d__;
			<Register>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Register>d__.username = username;
			<Register>d__.email = email;
			<Register>d__.password = password;
			<Register>d__.viewProperty = viewProperty;
			<Register>d__.onSuccess = onSuccess;
			<Register>d__.onError = onError;
			<Register>d__.onClose = onClose;
			<Register>d__.<>1__state = -1;
			<Register>d__.<>t__builder.Start<NewAccountDialog.<Register>d__17>(ref <Register>d__);
		}

		// Token: 0x06007520 RID: 29984 RVA: 0x00103EE0 File Offset: 0x001020E0
		[Button]
		private void OnClickLinkAccount()
		{
			string username = GameServerAPI.ProfileState.name;
			string email = this.inputEmail.text.Trim().ToLower();
			string password = this.inputPassword.text;
			if (username.IsNullOrEmpty() || email.IsNullOrEmpty() || password.IsNullOrEmpty())
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_input, false, null, true);
				return;
			}
			string message = "";
			if (!NewAccountDialog.CheckRulesPassword(password, email, ref message))
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, message, false, null, true);
				return;
			}
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.RegisterStep1(email, password, null), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(this.viewProperty.Name);
				if (action.error == null)
				{
					base.<OnClickLinkAccount>g__showVerifyCode|1();
					return;
				}
				if (action.error.errorCode == 400011 || action.error.errorStatus == "ERR_EMAIL_IS_ALREADY_VERIFIED" || action.error.errorCode == 409002 || action.error.errorStatus == "ERR_EMAIL_REGISTERED")
				{
					base.<OnClickLinkAccount>g__sendLinkAccount|0();
					return;
				}
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
			});
		}

		// Token: 0x06007521 RID: 29985 RVA: 0x00103FE8 File Offset: 0x001021E8
		private static void Submit(string email, string code, VerifyCodeDialogBase verifyDialog, Action callbackSuccess)
		{
			Action <>9__1;
			GameServerAPI.Dispatch(FluxActions.RegisterStep2(email, code), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					verifyDialog.ShowErrorMessage(action.error.errorMessage2L);
					return;
				}
				VerifyCodeDialogBase verifyDialog2 = verifyDialog;
				Action callback;
				if ((callback = <>9__1) == null)
				{
					callback = (<>9__1 = delegate()
					{
						Action callbackSuccess2 = callbackSuccess;
						if (callbackSuccess2 == null)
						{
							return;
						}
						callbackSuccess2();
					});
				}
				verifyDialog2.VerifySucceed(callback);
			});
		}

		// Token: 0x06007522 RID: 29986 RVA: 0x00104024 File Offset: 0x00102224
		private static void Resend(string email, VerifyCodeDialogBase verifyDialog)
		{
			GameServerAPI.Dispatch(FluxActions.ResendVerifyEmail(email), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					if (action.error.errorCode == 400011 || action.error.errorStatus == "ERR_EMAIL_IS_ALREADY_VERIFIED")
					{
						verifyDialog.ResetTimer();
					}
					else
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					}
				}
				else
				{
					verifyDialog.ResetTimer();
				}
				verifyDialog.Clear();
			});
		}

		// Token: 0x06007523 RID: 29987 RVA: 0x00104058 File Offset: 0x00102258
		private static bool CheckRulesPassword(string password, string email, ref string errorMessage)
		{
			List<string> list = new List<string>
			{
				I2L.notice_reject_password
			};
			if (!NewAccountDialog.CheckMailIsValid(email))
			{
				list.Add(I2L.notice_reject_invalid_email);
			}
			if (password.Length < 8 || password.Length > 64)
			{
				list.Add(I2L.notice_reject_password_length);
			}
			if (!new Regex("^(?=.*\\d)").IsMatch(password))
			{
				list.Add(I2L.notice_reject_password_number);
			}
			Regex regex = new Regex("(?=.*[a-z])");
			Regex regex2 = new Regex("(?=.*[A-Z])");
			if (!regex.IsMatch(password) || !regex2.IsMatch(password))
			{
				list.Add(I2L.notice_reject_password_letter);
			}
			if (!new Regex("(?=.*[!\\\"#$%&\\'()*+,\\-\\.\\/:;<=>\\?@\\[\\\\\\]^_`{|}~])").IsMatch(password))
			{
				list.Add(I2L.notice_reject_password_special_character);
			}
			if (list.Count <= 1)
			{
				return true;
			}
			errorMessage = string.Join("\n", list);
			return false;
		}

		// Token: 0x06007524 RID: 29988 RVA: 0x0010412C File Offset: 0x0010232C
		private static bool CheckMailIsValid(string emailAddress)
		{
			bool result;
			try
			{
				new MailAddress(emailAddress);
				result = true;
			}
			catch (FormatException)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06007525 RID: 29989 RVA: 0x000FCA85 File Offset: 0x000FAC85
		public void ShowInfoPasswordRequirements()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.title_password_requirements, I2L.content_password_requirements, false, null, true);
		}

		// Token: 0x04003141 RID: 12609
		public TextMeshProUGUI tmpTitle;

		// Token: 0x04003142 RID: 12610
		public TextMeshProUGUI tmpDescription;

		// Token: 0x04003143 RID: 12611
		public TextMeshProUGUI tmpButton;

		// Token: 0x04003144 RID: 12612
		public TMP_InputField inputName;

		// Token: 0x04003145 RID: 12613
		public TMP_InputField inputEmail;

		// Token: 0x04003146 RID: 12614
		public TMP_InputField inputPassword;

		// Token: 0x04003147 RID: 12615
		public Button buttonSkip;

		// Token: 0x04003148 RID: 12616
		public Button buttonClose;

		// Token: 0x04003149 RID: 12617
		private NewAccountDialog.ViewData viewData;

		// Token: 0x02000D2A RID: 3370
		public class ViewData
		{
			// Token: 0x0400314A RID: 12618
			public UnityAction onSuccess;

			// Token: 0x0400314B RID: 12619
			public UnityAction onSkip;

			// Token: 0x0400314C RID: 12620
			public bool closable;

			// Token: 0x0400314D RID: 12621
			public bool skipable;

			// Token: 0x0400314E RID: 12622
			public bool registering;
		}
	}
}
