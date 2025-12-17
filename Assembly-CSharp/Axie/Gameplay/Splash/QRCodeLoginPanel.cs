using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Gameplay.Splash
{
	// Token: 0x02001248 RID: 4680
	public class QRCodeLoginPanel : BaseUIView
	{
		// Token: 0x06008A9C RID: 35484 RVA: 0x00145A2F File Offset: 0x00143C2F
		public void OnBackButtonClicked()
		{
			this.camImage.texture = this.emptyTexture;
			this.introLayer.gameObject.SetActive(true);
		}

		// Token: 0x06008A9D RID: 35485 RVA: 0x00145A53 File Offset: 0x00143C53
		public void OnLoginButtonClicked()
		{
			this.introLayer.gameObject.SetActive(false);
		}

		// Token: 0x06008A9E RID: 35486 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnPickQRCodeFromGalleryClicked()
		{
		}

		// Token: 0x06008A9F RID: 35487 RVA: 0x00145A66 File Offset: 0x00143C66
		public void OnGotoDashboardButtonClicked()
		{
			Application.OpenURL("https://marketplace.axieinfinity.com/profile/dashboard");
		}

		// Token: 0x06008AA0 RID: 35488 RVA: 0x00145A72 File Offset: 0x00143C72
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (QRCodeLoginPanel.ViewData)initData;
		}

		// Token: 0x06008AA1 RID: 35489 RVA: 0x00145A80 File Offset: 0x00143C80
		protected override void OnShown()
		{
			this.introLayer.gameObject.SetActive(true);
		}

		// Token: 0x06008AA2 RID: 35490 RVA: 0x00145A93 File Offset: 0x00143C93
		private void OnOverideAccesssTokenFailed(string errMsg)
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, errMsg, true, null, true);
			this.introLayer.gameObject.SetActive(true);
		}

		// Token: 0x06008AA3 RID: 35491 RVA: 0x00145ABC File Offset: 0x00143CBC
		private void OnGotAccessToken(string token)
		{
			Debug.Log("token: " + token);
			if (string.IsNullOrEmpty(token))
			{
				this.OnOverideAccesssTokenFailed(I2L.qrcode_invalid_qr);
				return;
			}
			string[] array = token.Split(',', StringSplitOptions.None);
			string accessToken = array[0].Trim();
			string refreshToken = null;
			if (array.Length > 1)
			{
				refreshToken = array[1].Trim();
			}
			this.camImage.texture = this.emptyTexture;
			UnitySingleton<UIManager>.instance.ShowLoading("qrcode", -1f, null);
			Action<FluxAction> <>9__2;
			Action<FluxAction> <>9__1;
			GameServerAPI.Dispatch(FluxActions.VerifyAccessToken(accessToken), delegate(FluxAction verifyAction)
			{
				if (verifyAction.error != null)
				{
					UnitySingleton<UIManager>.instance.HideLoading("qrcode");
					this.OnOverideAccesssTokenFailed(verifyAction.error.errorMessage2L);
					return;
				}
				FluxAction action = FluxActions.OverrideTokens(accessToken, refreshToken);
				Action<FluxAction> callback;
				if ((callback = <>9__1) == null)
				{
					callback = (<>9__1 = delegate(FluxAction _)
					{
						FluxAction myProfile = FluxActions.GetMyProfile();
						Action<FluxAction> callback2;
						if ((callback2 = <>9__2) == null)
						{
							callback2 = (<>9__2 = delegate(FluxAction profileAction)
							{
								this.Hide();
								this.viewData.onLoggedIn(profileAction.error != null);
								UnitySingleton<UIManager>.instance.HideLoading("qrcode");
							});
						}
						GameServerAPI.Dispatch(myProfile, callback2);
					});
				}
				GameServerAPI.Dispatch(action, callback);
			});
		}

		// Token: 0x040041B0 RID: 16816
		[SerializeField]
		private GameObject introLayer;

		// Token: 0x040041B1 RID: 16817
		[SerializeField]
		private GameObject scaningLayer;

		// Token: 0x040041B2 RID: 16818
		[SerializeField]
		private GameObject pickingLayer;

		// Token: 0x040041B3 RID: 16819
		[SerializeField]
		private RawImage camImage;

		// Token: 0x040041B4 RID: 16820
		[SerializeField]
		private Texture2D emptyTexture;

		// Token: 0x040041B5 RID: 16821
		private QRCodeLoginPanel.ViewData viewData;

		// Token: 0x02001249 RID: 4681
		public class ViewData
		{
			// Token: 0x040041B6 RID: 16822
			public UnityAction<bool> onLoggedIn;
		}
	}
}
