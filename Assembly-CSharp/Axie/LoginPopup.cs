using System;
using System.Runtime.CompilerServices;
using Axie.Gameplay.Splash;
using AxieCore.Singleton;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000FD7 RID: 4055
	public class LoginPopup : BaseUIView
	{
		// Token: 0x06007F2A RID: 32554 RVA: 0x0011DBD2 File Offset: 0x0011BDD2
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (LoginPopup.ViewData)initData;
			this.onLoggedIn = this.viewData.onLoggedIn;
		}

		// Token: 0x06007F2B RID: 32555 RVA: 0x0011DBF4 File Offset: 0x0011BDF4
		protected override void OnShown()
		{
			this.canvasGroup.alpha = 0f;
			this.canvasGroup.blocksRaycasts = true;
			Tween tween = this.fadeTween;
			if (tween != null)
			{
				tween.Kill(false);
			}
			this.fadeTween = this.canvasGroup.DOFade(1f, 0.5f);
			this.toggleShowPassword.isOn = false;
			this.buttonQRCode.SafeActive(Application.isEditor || (HttpConstants.Current.common.enableQRCode && Application.isMobilePlatform));
		}

		// Token: 0x06007F2C RID: 32556 RVA: 0x0011DC84 File Offset: 0x0011BE84
		public void OnToggleHidePasswordValueChange(bool isShow)
		{
			this.inputPassword.inputType = (isShow ? TMP_InputField.InputType.Standard : TMP_InputField.InputType.Password);
			this.inputPassword.ForceLabelUpdate();
		}

		// Token: 0x06007F2D RID: 32557 RVA: 0x0011DCA3 File Offset: 0x0011BEA3
		public override void Hide()
		{
			Tween tween = this.fadeTween;
			if (tween != null)
			{
				tween.Kill(false);
			}
			this.fadeTween = this.canvasGroup.DOFade(0f, 0.5f).OnComplete(delegate
			{
				base.Hide();
			});
		}

		// Token: 0x06007F2E RID: 32558 RVA: 0x0010D04F File Offset: 0x0010B24F
		public void OnLoginFailed(string error)
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, error, true, null, true);
		}

		// Token: 0x06007F2F RID: 32559 RVA: 0x0011DCE3 File Offset: 0x0011BEE3
		public void OnRegister()
		{
			LoginPopup.Register(delegate
			{
				this.Hide();
				UnityAction<bool> unityAction = this.onLoggedIn;
				if (unityAction == null)
				{
					return;
				}
				unityAction(false);
			}, null);
		}

		// Token: 0x06007F30 RID: 32560 RVA: 0x0011DCF8 File Offset: 0x0011BEF8
		public static void Register(Action successCallback, Action closeCallback = null)
		{
			LoginPopup.<>c__DisplayClass15_0 CS$<>8__locals1 = new LoginPopup.<>c__DisplayClass15_0();
			CS$<>8__locals1.successCallback = successCallback;
			CS$<>8__locals1.closeCallback = closeCallback;
			UnitySingleton<UIManager>.instance.Show("Home/NewAccount_v2", LayerType.Popup, ViewTransitionType.Active, null, new NewAccountDialog_v2.ViewData
			{
				closable = true,
				skipable = false,
				registering = true,
				onSuccess = new UnityAction(CS$<>8__locals1.<Register>g__OnSuccess|0),
				onClose = new UnityAction(CS$<>8__locals1.<Register>g__OnClose|1)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007F31 RID: 32561 RVA: 0x0011DD78 File Offset: 0x0011BF78
		public void OnLoginEmailPassword()
		{
			string email = this.inputEmail.text.Trim().ToLower();
			string text = this.inputPassword.text;
			Action <>9__3;
			LoginPopup.LoginWithEmailPassword(email, text, delegate
			{
				this.Hide();
				UnityAction<bool> unityAction = this.onLoggedIn;
				if (unityAction == null)
				{
					return;
				}
				unityAction(false);
			}, delegate(string token)
			{
				this.mfaToken = token;
				string email = email;
				string token2 = this.mfaToken;
				Action onVerifiedCallback;
				if ((onVerifiedCallback = <>9__3) == null)
				{
					onVerifiedCallback = (<>9__3 = delegate()
					{
						this.Hide();
						UnityAction<bool> unityAction = this.onLoggedIn;
						if (unityAction == null)
						{
							return;
						}
						unityAction(false);
					});
				}
				LoginPopup.ShowVerifyCode(email, token2, onVerifiedCallback);
			}, delegate(bool validEmail, bool validPassword, string errorMessage)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, errorMessage, true, null, true);
			});
		}

		// Token: 0x06007F32 RID: 32562 RVA: 0x0011DDFC File Offset: 0x0011BFFC
		public static void LoginWithEmailPassword(string email, string password, Action onLogonCallback, Action<string> onRequired2FACallback, Action<bool, bool, string> onError)
		{
			LoginPopup.<LoginWithEmailPassword>d__17 <LoginWithEmailPassword>d__;
			<LoginWithEmailPassword>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<LoginWithEmailPassword>d__.email = email;
			<LoginWithEmailPassword>d__.password = password;
			<LoginWithEmailPassword>d__.onLogonCallback = onLogonCallback;
			<LoginWithEmailPassword>d__.onRequired2FACallback = onRequired2FACallback;
			<LoginWithEmailPassword>d__.onError = onError;
			<LoginWithEmailPassword>d__.<>1__state = -1;
			<LoginWithEmailPassword>d__.<>t__builder.Start<LoginPopup.<LoginWithEmailPassword>d__17>(ref <LoginWithEmailPassword>d__);
		}

		// Token: 0x06007F33 RID: 32563 RVA: 0x0011DE54 File Offset: 0x0011C054
		public static void ShowVerifyCode(string email, string token, Action onVerifiedCallback)
		{
			LoginPopup.<>c__DisplayClass18_0 CS$<>8__locals1 = new LoginPopup.<>c__DisplayClass18_0();
			CS$<>8__locals1.token = token;
			CS$<>8__locals1.onVerifiedCallback = onVerifiedCallback;
			object initData = new VerifyCodeDialogBase.ViewData
			{
				title = I2L.title_verify_authen,
				description = I2L.content_verify_authen,
				email = email,
				isShowButtonResend = false,
				isShowRemainTime = false,
				funcResend = null,
				funcSubmit = new UnityAction<VerifyCodeDialogBase, string>(CS$<>8__locals1.<ShowVerifyCode>g__submit|0)
			};
			UnitySingleton<UIManager>.instance.Show("Home/VerifyCode_v2", LayerType.Popup, ViewTransitionType.Active, null, initData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007F34 RID: 32564 RVA: 0x0011DEE0 File Offset: 0x0011C0E0
		public static void LoginAsGuest(Action successCallback)
		{
			LoginPopup.<LoginAsGuest>d__19 <LoginAsGuest>d__;
			<LoginAsGuest>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<LoginAsGuest>d__.successCallback = successCallback;
			<LoginAsGuest>d__.<>1__state = -1;
			<LoginAsGuest>d__.<>t__builder.Start<LoginPopup.<LoginAsGuest>d__19>(ref <LoginAsGuest>d__);
		}

		// Token: 0x06007F35 RID: 32565 RVA: 0x0011DF17 File Offset: 0x0011C117
		public void OnLoginAsGuest()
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

		// Token: 0x06007F36 RID: 32566 RVA: 0x0011DF2C File Offset: 0x0011C12C
		public void OnLoginQRCode()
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

		// Token: 0x0400394A RID: 14666
		public CanvasGroup canvasGroup;

		// Token: 0x0400394B RID: 14667
		public Button buttonQRCode;

		// Token: 0x0400394C RID: 14668
		public TMP_InputField inputEmail;

		// Token: 0x0400394D RID: 14669
		public TMP_InputField inputPassword;

		// Token: 0x0400394E RID: 14670
		private UnityAction<bool> onLoggedIn;

		// Token: 0x0400394F RID: 14671
		[SerializeField]
		private Toggle toggleShowPassword;

		// Token: 0x04003950 RID: 14672
		private string mfaToken;

		// Token: 0x04003951 RID: 14673
		private Tween fadeTween;

		// Token: 0x04003952 RID: 14674
		private LoginPopup.ViewData viewData;

		// Token: 0x02000FD8 RID: 4056
		public class ViewData
		{
			// Token: 0x04003953 RID: 14675
			public UnityAction<bool> onLoggedIn;
		}
	}
}
