using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using Newtonsoft.Json.Linq;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B43 RID: 2883
	[RequireComponent(typeof(CanvasGroup))]
	public class HomeBannerCellView : MonoBehaviour
	{
		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06006AA8 RID: 27304 RVA: 0x000DFC92 File Offset: 0x000DDE92
		// (set) Token: 0x06006AA9 RID: 27305 RVA: 0x000DFC9A File Offset: 0x000DDE9A
		public Env.HomeBanner banner { get; private set; }

		// Token: 0x06006AAA RID: 27306 RVA: 0x000DFCA3 File Offset: 0x000DDEA3
		private void OnValidate()
		{
			if (this.canvasGroup == null)
			{
				this.canvasGroup = base.GetComponent<CanvasGroup>();
			}
		}

		// Token: 0x06006AAB RID: 27307 RVA: 0x000DFCB9 File Offset: 0x000DDEB9
		protected virtual void Awake()
		{
			this.OnValidate();
		}

		// Token: 0x06006AAC RID: 27308 RVA: 0x000DFCC1 File Offset: 0x000DDEC1
		public void Setup(Env.HomeBanner b)
		{
			this.banner = b;
			this.SetupMainTexts(null);
			this.SetupImages();
			this.SetubSubtitle();
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.SetupMainTexts));
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.SetupMainTexts));
		}

		// Token: 0x06006AAD RID: 27309 RVA: 0x000DFD04 File Offset: 0x000DDF04
		protected virtual void SetupMainTexts(LocalizationUpdateSignal _ = null)
		{
			this.textTitle1.SafeText(I2L.SafeGet(this.banner.title1, this.banner.title1, null));
			this.textTitle2.SafeText(I2L.SafeGet(this.banner.title2, this.banner.title2, null));
			this.textTitle1.SafeActive(!string.IsNullOrEmpty(this.banner.title1));
			this.textTitle2.SafeActive(!string.IsNullOrEmpty(this.banner.title2));
		}

		// Token: 0x06006AAE RID: 27310 RVA: 0x000DFD9C File Offset: 0x000DDF9C
		private void SetupImages()
		{
			this.imgIcon.SafeActive(false);
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.banner.mainImage, delegate(string _, Sprite sprite)
			{
				if (sprite == null)
				{
					return;
				}
				this.imgIcon.SafeActive(sprite != null);
				this.imgIcon.SafeSprite(sprite);
			}, null);
			if (this.banner.backgroundImage.IsOk())
			{
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.banner.backgroundImage, delegate(string _, Sprite sprite)
				{
					if (sprite != null)
					{
						this.imgBackground.SafeSprite(sprite);
					}
				}, null);
			}
		}

		// Token: 0x06006AAF RID: 27311 RVA: 0x000DFE0C File Offset: 0x000DE00C
		private void SetubSubtitle()
		{
			this.imgSubtitleIcon.SafeActive(false);
			if (this.banner.subtitleIcon.IsOk())
			{
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.banner.subtitleIcon, delegate(string _, Sprite sprite)
				{
					if (sprite == null)
					{
						return;
					}
					this.imgSubtitleIcon.SafeActive(true);
					this.imgSubtitleIcon.SafeSprite(sprite);
				}, null);
			}
			this.subtitleGroup.SafeActive(this.banner.subtitleShowType > Env.HomeBanner.SubtitleShowType.None);
			Env.HomeBanner.SubtitleShowType subtitleShowType = this.banner.subtitleShowType;
			if (subtitleShowType == Env.HomeBanner.SubtitleShowType.TimeRemain)
			{
				this.updateRemainTimeCoroutime = Runner.StartCoroutine(this.UpdateTimeRemain(), null);
				return;
			}
			if (subtitleShowType != Env.HomeBanner.SubtitleShowType.CustomText)
			{
				return;
			}
			this.textSubtitle.SafeText(I2L.SafeGet(this.banner.subtitle, this.banner.subtitle, null));
		}

		// Token: 0x06006AB0 RID: 27312 RVA: 0x000DFEC1 File Offset: 0x000DE0C1
		protected virtual void OnDestroy()
		{
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.SetupMainTexts));
			if (!Main.quitting)
			{
				Runner.StopCoroutine(this.updateRemainTimeCoroutime, null);
			}
		}

		// Token: 0x06006AB1 RID: 27313 RVA: 0x000DFEE8 File Offset: 0x000DE0E8
		private IEnumerator UpdateTimeRemain()
		{
			WaitForSeconds waitTime = new WaitForSeconds(1f);
			long remainSeconds = 0L;
			do
			{
				remainSeconds = (long)(this.banner.endDate - DateTimeOffset.UtcNow).TotalSeconds;
				this.textSubtitle.SafeText(I2L.duration_left.Replace("{time}", remainSeconds.GetDayHourFormat(false)));
				yield return waitTime;
			}
			while (remainSeconds > 0L);
			this.subtitleGroup.SafeActive(false);
			yield break;
		}

		// Token: 0x06006AB2 RID: 27314 RVA: 0x000DFEF7 File Offset: 0x000DE0F7
		public IEnumerator Show()
		{
			base.gameObject.SetActive(true);
			this.canvasGroup.alpha = 0f;
			yield return this.canvasGroup.DOFade(1f, 0.25f).WaitForCompletion();
			yield break;
		}

		// Token: 0x06006AB3 RID: 27315 RVA: 0x000DFF06 File Offset: 0x000DE106
		public IEnumerator Hide()
		{
			yield return this.canvasGroup.DOFade(0f, 0.25f).WaitForCompletion();
			base.gameObject.SafeActive(false);
			yield break;
		}

		// Token: 0x06006AB4 RID: 27316 RVA: 0x000DFF18 File Offset: 0x000DE118
		public void OnClicked()
		{
			switch (this.banner.actionType)
			{
			case Env.HomeBanner.ActionType.OpenLink:
			{
				string text = this.banner.actionData as string;
				if (text != null)
				{
					Application.OpenURL(text);
					return;
				}
				break;
			}
			case Env.HomeBanner.ActionType.GotoFeature:
			{
				string text2 = this.banner.actionData as string;
				if (text2 != null)
				{
					Main.GoToFeature(text2);
					return;
				}
				break;
			}
			case Env.HomeBanner.ActionType.GotoPath:
			{
				string text3 = this.banner.actionData as string;
				if (text3 != null)
				{
					this.GotoPath(text3);
					return;
				}
				break;
			}
			case Env.HomeBanner.ActionType.OpenLinks:
			{
				JArray jarray = this.banner.actionData as JArray;
				if (jarray != null)
				{
					this.OpenLinks(jarray.ToObject<List<string>>());
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06006AB5 RID: 27317 RVA: 0x000DFFC0 File Offset: 0x000DE1C0
		private void GotoPath(string rawPath)
		{
			if (!rawPath.Contains("-"))
			{
				Main.GoToFeaturePath(rawPath);
				return;
			}
			string[] array = rawPath.Split('-', StringSplitOptions.None);
			if (array.Length != 2)
			{
				return;
			}
			string id = array[0];
			string featurePath = array[1];
			FeatureInfo featureInfo = Locator<DataSystem>.Instance.Get<FeatureInfos>(null).Get(id);
			if (featureInfo != null && GameServerAPI.UserItems.Find(id) == null)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, featureInfo.unlockGuide2L, true, null, true);
				return;
			}
			Main.GoToFeaturePath(featurePath);
		}

		// Token: 0x06006AB6 RID: 27318 RVA: 0x000E003C File Offset: 0x000DE23C
		private void OpenLinks(List<string> links)
		{
			if (links.IsNullOrEmpty<string>())
			{
				return;
			}
			foreach (string url in links.Distinct<string>())
			{
				Application.OpenURL(url);
			}
		}

		// Token: 0x06006AB7 RID: 27319 RVA: 0x000E0090 File Offset: 0x000DE290
		private string GetDateRange()
		{
			return "";
		}

		// Token: 0x04002AD1 RID: 10961
		[SerializeField]
		private CanvasGroup canvasGroup;

		// Token: 0x04002AD2 RID: 10962
		[SerializeField]
		private Image imgBackground;

		// Token: 0x04002AD3 RID: 10963
		[SerializeField]
		private Image imgIcon;

		// Token: 0x04002AD4 RID: 10964
		[SerializeField]
		protected TMP_Text textTitle1;

		// Token: 0x04002AD5 RID: 10965
		[SerializeField]
		private TMP_Text textTitle2;

		// Token: 0x04002AD6 RID: 10966
		[SerializeField]
		private GameObject subtitleGroup;

		// Token: 0x04002AD7 RID: 10967
		[SerializeField]
		private TMP_Text textSubtitle;

		// Token: 0x04002AD8 RID: 10968
		[SerializeField]
		private Image imgSubtitleIcon;

		// Token: 0x04002ADA RID: 10970
		private Coroutine updateRemainTimeCoroutime;
	}
}
