using System;
using UIManagement;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000888 RID: 2184
	public class LoginCaptchaPopup : BaseUIView
	{
		// Token: 0x06005E85 RID: 24197 RVA: 0x000B4829 File Offset: 0x000B2A29
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as LoginCaptchaPopup.ViewData);
			this.captchaImg.transform.rotation = quaternion.identity;
			this.buttonClose.SafeActive(false);
		}

		// Token: 0x06005E86 RID: 24198 RVA: 0x000B485D File Offset: 0x000B2A5D
		protected override void OnShown()
		{
			this.captchaImg.texture = Utils.LoadFromBase64String(this.viewData.image);
		}

		// Token: 0x06005E87 RID: 24199 RVA: 0x000B487A File Offset: 0x000B2A7A
		protected override void OnHided()
		{
			if (this.captchaImg.texture != null)
			{
				UnityEngine.Object.Destroy(this.captchaImg.texture);
			}
		}

		// Token: 0x06005E88 RID: 24200 RVA: 0x000B489F File Offset: 0x000B2A9F
		public void OnLeftButtonClicked()
		{
			this.captchaImg.transform.Rotate(0f, 0f, (float)(-(float)HttpConstants.Current.loginCaptcha.rotateStep));
		}

		// Token: 0x06005E89 RID: 24201 RVA: 0x000B48CC File Offset: 0x000B2ACC
		public void OnRightButtonClicked()
		{
			this.captchaImg.transform.Rotate(0f, 0f, (float)HttpConstants.Current.loginCaptcha.rotateStep);
		}

		// Token: 0x06005E8A RID: 24202 RVA: 0x000B48F8 File Offset: 0x000B2AF8
		public void OnSubmitClicked()
		{
			float z = this.captchaImg.transform.eulerAngles.z;
			Action<int> onCompleted = this.viewData.onCompleted;
			if (onCompleted != null)
			{
				onCompleted((int)z);
			}
			this.Hide();
		}

		// Token: 0x06005E8B RID: 24203 RVA: 0x000B493C File Offset: 0x000B2B3C
		public void OnCloseClicked()
		{
			float z = this.captchaImg.transform.eulerAngles.z;
			Action<int> onCompleted = this.viewData.onCompleted;
			if (onCompleted != null)
			{
				onCompleted((int)z);
			}
			this.Hide();
		}

		// Token: 0x04001FD1 RID: 8145
		public RawImage captchaImg;

		// Token: 0x04001FD2 RID: 8146
		public Button buttonClose;

		// Token: 0x04001FD3 RID: 8147
		private LoginCaptchaPopup.ViewData viewData;

		// Token: 0x02000889 RID: 2185
		public class ViewData
		{
			// Token: 0x04001FD4 RID: 8148
			public string id;

			// Token: 0x04001FD5 RID: 8149
			public string image;

			// Token: 0x04001FD6 RID: 8150
			public Action<int> onCompleted;
		}
	}
}
