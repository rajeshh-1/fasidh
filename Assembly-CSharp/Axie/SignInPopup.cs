using System;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008DB RID: 2267
	public class SignInPopup : BaseUIView
	{
		// Token: 0x0600605C RID: 24668 RVA: 0x000BA890 File Offset: 0x000B8A90
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (SignInPopup.ViewData)initData;
			if (this.viewData.type == SignInPopup.Type.SaveProgress)
			{
				this.textSkip.text = I2L.SafeGet("skip", null, null);
				this.textTitle.text = I2L.SafeGet("save_progress", null, null);
				this.textDescription.text = I2L.SafeGet("request_player_sign_in_description", null, null);
			}
			else if (this.viewData.type == SignInPopup.Type.SignIn)
			{
				this.textSkip.text = I2L.SafeGet("cancel", null, null);
				this.textTitle.text = I2L.SafeGet("sign_in", null, null);
				this.textDescription.text = I2L.SafeGet("request_player_sign_in_description", null, null);
			}
			else
			{
				this.textTitle.text = I2L.SafeGet("warning", null, null);
				this.textDescription.text = I2L.SafeGet("warning_not_sign_in_player_log_out_description", null, null);
			}
			this.buttonSkip.SafeActive(this.viewData.type == SignInPopup.Type.SignIn || this.viewData.type == SignInPopup.Type.SaveProgress);
			this.buttonLogout.SafeActive(this.viewData.type == SignInPopup.Type.Logout);
		}

		// Token: 0x0600605D RID: 24669 RVA: 0x000BA9C6 File Offset: 0x000B8BC6
		protected override void OnHided()
		{
			base.OnHided();
			SignInPopup.ViewData viewData = this.viewData;
			if (viewData == null)
			{
				return;
			}
			UnityAction onClosed = viewData.onClosed;
			if (onClosed == null)
			{
				return;
			}
			onClosed();
		}

		// Token: 0x0600605E RID: 24670 RVA: 0x000107B1 File Offset: 0x0000E9B1
		public void OnButtonSkip()
		{
			this.Hide();
		}

		// Token: 0x0600605F RID: 24671 RVA: 0x000BA9E8 File Offset: 0x000B8BE8
		public void OnButtonLinkAccount()
		{
			string email = this.inputEmail.text.Trim().ToLower();
			string password = this.inputPassword.text;
			if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
			{
				return;
			}
			UnitySingleton<UIManager>.instance.ShowLoading("link_account", -1f, null);
			GameServerAPI.Dispatch(FluxActions.AnonymousLinkEmail(GameServerAPI.ProfileState.name, email, password), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("link_account");
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				this.Hide();
				GameServerAPI.Dispatch(FluxActions.LoginByEmail(email, password, null), delegate(FluxAction _)
				{
					HomeController.AfterLinkAccount();
				});
			});
		}

		// Token: 0x06006060 RID: 24672 RVA: 0x000BAA8C File Offset: 0x000B8C8C
		public void OnButtonRegister()
		{
			UIManager instance = UnitySingleton<UIManager>.instance;
			string viewName = "Home/NewAccount";
			LayerType layerType = LayerType.Popup;
			ViewTransitionType transitionType = ViewTransitionType.Active;
			UnityAction<BaseUIView> onShownCompleted = null;
			NewAccountDialog.ViewData viewData = new NewAccountDialog.ViewData();
			viewData.closable = true;
			viewData.skipable = false;
			viewData.registering = false;
			viewData.onSuccess = delegate()
			{
				HomeController.AfterRegisterAccount(FluxActions.Type.LoginByEmail);
			};
			instance.Show(viewName, layerType, transitionType, onShownCompleted, viewData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006061 RID: 24673 RVA: 0x000BAAF7 File Offset: 0x000B8CF7
		public void OnButtonLogout()
		{
			HomeController.Logout(null);
		}

		// Token: 0x04002146 RID: 8518
		[SerializeField]
		private TMP_InputField inputPassword;

		// Token: 0x04002147 RID: 8519
		[SerializeField]
		private TMP_InputField inputEmail;

		// Token: 0x04002148 RID: 8520
		[SerializeField]
		private TMP_Text textTitle;

		// Token: 0x04002149 RID: 8521
		[SerializeField]
		private TMP_Text textDescription;

		// Token: 0x0400214A RID: 8522
		[SerializeField]
		private TMP_Text textSkip;

		// Token: 0x0400214B RID: 8523
		[SerializeField]
		private Button buttonSkip;

		// Token: 0x0400214C RID: 8524
		[SerializeField]
		private Button buttonLogout;

		// Token: 0x0400214D RID: 8525
		private SignInPopup.ViewData viewData;

		// Token: 0x020008DC RID: 2268
		public enum Type
		{
			// Token: 0x0400214F RID: 8527
			SaveProgress,
			// Token: 0x04002150 RID: 8528
			SignIn,
			// Token: 0x04002151 RID: 8529
			Logout
		}

		// Token: 0x020008DD RID: 2269
		public class ViewData
		{
			// Token: 0x04002152 RID: 8530
			public SignInPopup.Type type;

			// Token: 0x04002153 RID: 8531
			public UnityAction onClosed;
		}
	}
}
