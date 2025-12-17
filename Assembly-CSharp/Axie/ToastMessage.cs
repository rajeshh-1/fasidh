using System;
using System.Collections;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008E1 RID: 2273
	[RequireComponent(typeof(CommonUIEffect))]
	public class ToastMessage : BaseUIView
	{
		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x0600606B RID: 24683 RVA: 0x000BABA0 File Offset: 0x000B8DA0
		public CommonUIEffect uiEffect
		{
			get
			{
				return this._uiEffect;
			}
		}

		// Token: 0x0600606C RID: 24684 RVA: 0x000BABA8 File Offset: 0x000B8DA8
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			ToastMessageViewData toastMessageViewData = initData as ToastMessageViewData;
			if (toastMessageViewData.iconSprite == null)
			{
				this.iconHolder.gameObject.SetActive(false);
			}
			else
			{
				this.iconHolder.gameObject.SetActive(true);
				this.iconImage.sprite = toastMessageViewData.iconSprite;
				float num = this.iconHolder.sizeDelta.y * 0.8f;
				float x = num * toastMessageViewData.iconSprite.textureRect.width / toastMessageViewData.iconSprite.textureRect.height;
				this.iconImage.rectTransform.sizeDelta = new Vector2(x, num);
			}
			this.messageText.text = toastMessageViewData.msg;
			this.uiEffect.TransitionIn(new UnityAction(this.Hide));
		}

		// Token: 0x0600606D RID: 24685 RVA: 0x000BAC87 File Offset: 0x000B8E87
		public void ShowStatic(string message)
		{
			this.messageText.text = message;
			base.gameObject.SetActive(true);
			base.StopCoroutine("WaitToHide");
			base.StartCoroutine(this.WaitToHide());
		}

		// Token: 0x0600606E RID: 24686 RVA: 0x000BACB9 File Offset: 0x000B8EB9
		private IEnumerator WaitToHide()
		{
			yield return new WaitForSeconds(2f);
			base.gameObject.SetActive(false);
			yield break;
		}

		// Token: 0x0400215C RID: 8540
		[SerializeField]
		private RectTransform iconHolder;

		// Token: 0x0400215D RID: 8541
		[SerializeField]
		private Image iconImage;

		// Token: 0x0400215E RID: 8542
		[SerializeField]
		private TextMeshProUGUI messageText;

		// Token: 0x0400215F RID: 8543
		[SerializeField]
		private CommonUIEffect _uiEffect;
	}
}
