using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D31 RID: 3377
	public class NewAccountDialog_v2 : BaseUIView
	{
		// Token: 0x06007545 RID: 30021 RVA: 0x00104974 File Offset: 0x00102B74
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (NewAccountDialog_v2.ViewData)initData;
			this.buttonClose.SafeActive(this.viewData.closable);
			this.buttonSkip.SafeActive(this.viewData.skipable);
			this.txtErrorMessage.SafeActive(false);
			this.imgEmailValidateIndicator.SafeActive(false);
			this.imgPasswordValidateIndicator.SafeActive(false);
			this.inputName.text = I2L.guest + " " + NameGenerator.Get().ToTitleCase();
			this.UpdateTOCText(null);
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.UpdateTOCText));
		}

		// Token: 0x06007546 RID: 30022 RVA: 0x00104A19 File Offset: 0x00102C19
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			NewAccountDialog_v2.ViewData viewData = this.viewData;
			if (viewData != null)
			{
				UnityAction onClose = viewData.onClose;
				if (onClose != null)
				{
					onClose();
				}
			}
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.UpdateTOCText));
		}

		// Token: 0x06007547 RID: 30023 RVA: 0x00104A50 File Offset: 0x00102C50
		private void UpdateTOCText(LocalizationUpdateSignal _ = null)
		{
			string text = I2L.terms_of_service_and_privacy_policy;
			text = text.Replace("{term_of_service_url}", HttpConstants.Current.termOfServiceUrl);
			text = text.Replace("{privacy_policy_url}", HttpConstants.Current.privacyPolicyUrl);
			this.txtTermsOfService.text = text;
		}

		// Token: 0x06007548 RID: 30024 RVA: 0x00104A9C File Offset: 0x00102C9C
		private void Start()
		{
			this.inputName.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
			this.inputEmail.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
			this.inputPassword.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
		}

		// Token: 0x06007549 RID: 30025 RVA: 0x00104AFD File Offset: 0x00102CFD
		private void OnInputChanged(string text)
		{
			this.txtErrorMessage.SafeActive(false);
			this.imgEmailValidateIndicator.SafeActive(false);
			this.imgPasswordValidateIndicator.SafeActive(false);
		}

		// Token: 0x0600754A RID: 30026 RVA: 0x000FCA85 File Offset: 0x000FAC85
		public void OnClick_PasswordInfo()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.title_password_requirements, I2L.content_password_requirements, false, null, true);
		}

		// Token: 0x0600754B RID: 30027 RVA: 0x00104B23 File Offset: 0x00102D23
		public void OnClick_Register()
		{
			if (this.viewData.registering)
			{
				this.Register();
				return;
			}
			this.LinkAccount();
		}

		// Token: 0x0600754C RID: 30028 RVA: 0x00104B40 File Offset: 0x00102D40
		private void Register()
		{
			string username = this.inputName.text.Trim();
			string email = this.inputEmail.text.Trim().ToLower();
			string text = this.inputPassword.text;
			NewAccountDialog.Register(username, email, text, base.viewProperty, delegate
			{
				this.Hide();
				NewAccountDialog_v2.ViewData viewData = this.viewData;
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
				this.txtErrorMessage.text = errorMessage;
				this.txtErrorMessage.SafeActive(true);
				this.imgEmailValidateIndicator.SafeActive(!validEmail);
				this.imgPasswordValidateIndicator.SafeActive(!validPassword);
			}, delegate
			{
				this.languageSelector.SetupLanguageDropdown();
			});
		}

		// Token: 0x0600754D RID: 30029 RVA: 0x000072EE File Offset: 0x000054EE
		private void LinkAccount()
		{
		}

		// Token: 0x0400316B RID: 12651
		[SerializeField]
		private TMP_InputField inputName;

		// Token: 0x0400316C RID: 12652
		[SerializeField]
		private TMP_InputField inputEmail;

		// Token: 0x0400316D RID: 12653
		[SerializeField]
		private TMP_InputField inputPassword;

		// Token: 0x0400316E RID: 12654
		[SerializeField]
		private TextMeshProUGUI txtErrorMessage;

		// Token: 0x0400316F RID: 12655
		[SerializeField]
		private TextMeshProUGUI txtTermsOfService;

		// Token: 0x04003170 RID: 12656
		[SerializeField]
		private LanguageSelector languageSelector;

		// Token: 0x04003171 RID: 12657
		[SerializeField]
		private Image imgEmailValidateIndicator;

		// Token: 0x04003172 RID: 12658
		[SerializeField]
		private Image imgPasswordValidateIndicator;

		// Token: 0x04003173 RID: 12659
		[SerializeField]
		private Button buttonSkip;

		// Token: 0x04003174 RID: 12660
		[SerializeField]
		private Button buttonClose;

		// Token: 0x04003175 RID: 12661
		private NewAccountDialog_v2.ViewData viewData;

		// Token: 0x02000D32 RID: 3378
		public class ViewData
		{
			// Token: 0x04003176 RID: 12662
			public UnityAction onSuccess;

			// Token: 0x04003177 RID: 12663
			public UnityAction onClose;

			// Token: 0x04003178 RID: 12664
			public UnityAction onSkip;

			// Token: 0x04003179 RID: 12665
			public bool closable;

			// Token: 0x0400317A RID: 12666
			public bool skipable;

			// Token: 0x0400317B RID: 12667
			public bool registering;
		}
	}
}
