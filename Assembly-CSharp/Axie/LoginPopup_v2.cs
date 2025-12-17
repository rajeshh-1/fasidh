using System;
using Axie.Gameplay.Splash;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000FE2 RID: 4066
	public class LoginPopup_v2 : BaseUIView
	{
		// Token: 0x06007F54 RID: 32596 RVA: 0x0011E512 File Offset: 0x0011C712
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (LoginPopup_v2.ViewData)initData;
			this.onLoggedIn = this.viewData.onLoggedIn;
			this.UpdateTOCText(null);
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.UpdateTOCText));
		}

		// Token: 0x06007F55 RID: 32597 RVA: 0x0011E549 File Offset: 0x0011C749
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.UpdateTOCText));
		}

		// Token: 0x06007F56 RID: 32598 RVA: 0x0011E564 File Offset: 0x0011C764
		private void UpdateTOCText(LocalizationUpdateSignal _ = null)
		{
			string text = I2L.terms_of_service_and_privacy_policy;
			text = text.Replace("{term_of_service_url}", HttpConstants.Current.termOfServiceUrl);
			text = text.Replace("{privacy_policy_url}", HttpConstants.Current.privacyPolicyUrl);
			this.txtTermsOfService.text = text;
		}

		// Token: 0x06007F57 RID: 32599 RVA: 0x0011E5AF File Offset: 0x0011C7AF
		protected override void OnShown()
		{
			base.OnShown();
			this.buttonQRCode.SafeActive(Application.isEditor || (HttpConstants.Current.common.enableQRCode && Application.isMobilePlatform));
		}

		// Token: 0x06007F58 RID: 32600 RVA: 0x0011E5E5 File Offset: 0x0011C7E5
		public void OnClick_Play()
		{
			LoginPopup.LoginAsGuest(delegate
			{
				this.Hide();
				UnityAction<bool> unityAction = this.onLoggedIn;
				if (unityAction == null)
				{
					return;
				}
				unityAction(true);
			});
		}

		// Token: 0x06007F59 RID: 32601 RVA: 0x0011E5F8 File Offset: 0x0011C7F8
		public void OnClick_Register()
		{
			LoginPopup.Register(delegate
			{
				UnityAction<bool> unityAction = this.onLoggedIn;
				if (unityAction != null)
				{
					unityAction(false);
				}
				this.Hide();
			}, delegate
			{
				this.languageSelector.SetupLanguageDropdown();
			});
		}

		// Token: 0x06007F5A RID: 32602 RVA: 0x0011E618 File Offset: 0x0011C818
		public void OnClick_SignIn()
		{
			UnitySingleton<UIManager>.instance.Show("Home/LoginDialog_v2", LayerType.Popup, ViewTransitionType.Active, null, new LoginDialog_v2.ViewData
			{
				onLoggedIn = delegate(bool isGuest)
				{
					UnityAction<bool> unityAction = this.onLoggedIn;
					if (unityAction != null)
					{
						unityAction(isGuest);
					}
					this.Hide();
				},
				onClose = delegate()
				{
					this.languageSelector.SetupLanguageDropdown();
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007F5B RID: 32603 RVA: 0x0011E670 File Offset: 0x0011C870
		public void OnClick_LoginQRCode()
		{
			UnitySingleton<UIManager>.instance.Show("QRCodeLoginPanel", LayerType.Popup, ViewTransitionType.Active, null, new QRCodeLoginPanel.ViewData
			{
				onLoggedIn = delegate(bool isGuest)
				{
					this.Hide();
					UnityAction<bool> unityAction = this.onLoggedIn;
					if (unityAction == null)
					{
						return;
					}
					unityAction(isGuest);
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04003972 RID: 14706
		[SerializeField]
		private Button buttonQRCode;

		// Token: 0x04003973 RID: 14707
		[SerializeField]
		private TextMeshProUGUI txtTermsOfService;

		// Token: 0x04003974 RID: 14708
		[SerializeField]
		private LanguageSelector languageSelector;

		// Token: 0x04003975 RID: 14709
		private LoginPopup_v2.ViewData viewData;

		// Token: 0x04003976 RID: 14710
		private UnityAction<bool> onLoggedIn;

		// Token: 0x02000FE3 RID: 4067
		public class ViewData
		{
			// Token: 0x04003977 RID: 14711
			public UnityAction<bool> onLoggedIn;
		}
	}
}
