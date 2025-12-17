using System;
using AxieCore.Singleton;
using Core;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200091A RID: 2330
	public class CommonAxieAvatar : MonoBehaviour
	{
		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06006185 RID: 24965 RVA: 0x000BEB69 File Offset: 0x000BCD69
		// (set) Token: 0x06006186 RID: 24966 RVA: 0x000BEB71 File Offset: 0x000BCD71
		public string axieId { get; protected set; }

		// Token: 0x06006187 RID: 24967 RVA: 0x000BEB7A File Offset: 0x000BCD7A
		private void Awake()
		{
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnDataStoreChanged));
			this.button.onClick.AddListener(new UnityAction(this.OnButtonClicked));
			this.SetActiveButton(false, null);
		}

		// Token: 0x06006188 RID: 24968 RVA: 0x000BEBB1 File Offset: 0x000BCDB1
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnDataStoreChanged));
		}

		// Token: 0x06006189 RID: 24969 RVA: 0x000BEBCC File Offset: 0x000BCDCC
		public virtual void SetInfo(string axieId, bool isEnemy = false)
		{
			this.axieAvatar.enabled = false;
			this.axieId = axieId;
			this.bgImage.color = ColorConstants.GetColorAvatar(axieId, isEnemy);
			this.FillAvatar();
			this.OnFillData();
		}

		// Token: 0x0600618A RID: 24970 RVA: 0x000BEC00 File Offset: 0x000BCE00
		private void FillAvatar()
		{
			if (this.avatarSkeleton == null)
			{
				RectTransform rectTransform = UnityEngine.Object.Instantiate<RectTransform>(this.axieAvatar.rectTransform, this.axieAvatar.rectTransform.parent);
				UnityEngine.Object.DestroyImmediate(rectTransform.GetComponent<Image>());
				rectTransform.localScale = 64f * new Vector3(-1f, 1f, 1f);
				rectTransform.anchoredPosition = new Vector2(-12f, -48f);
				rectTransform.sizeDelta = Vector2.one;
				rectTransform.SetSiblingIndex(this.axieAvatar.rectTransform.GetSiblingIndex() + 1);
				this.avatarSkeleton = rectTransform.gameObject.AddComponent<SkeletonGraphic>();
			}
			this.avatarSkeleton.SafeActive(false);
			Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(this.avatarSkeleton, this.axieId, 0, null, delegate(string id, Axie2dBuilderResult result)
			{
				this.avatarSkeleton.freeze = true;
			}, false, "", false);
		}

		// Token: 0x0600618B RID: 24971 RVA: 0x000BECF4 File Offset: 0x000BCEF4
		public void OnDataStoreChanged(ResponseData oldData, ResponseData newData)
		{
			AxiesData axiesData = (AxiesData)oldData;
			AxiesData axiesData2 = (AxiesData)newData;
			if (!string.IsNullOrEmpty(this.axieId) && axiesData != axiesData2 && axiesData.Find(this.axieId) != axiesData2.Find(this.axieId))
			{
				this.OnFillData();
			}
			if (!string.IsNullOrEmpty(this.axieId) && axiesData != axiesData2)
			{
				AxieData axieData = axiesData.Find(this.axieId);
				AxieData axieData2 = axiesData2.Find(this.axieId);
				int? num = (axieData != null) ? new int?(axieData.xp.currentLevel) : null;
				int? num2 = (axieData2 != null) ? new int?(axieData2.xp.currentLevel) : null;
				if (!(num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null)))
				{
					this.OnFillData();
				}
			}
		}

		// Token: 0x0600618C RID: 24972 RVA: 0x000BEDDC File Offset: 0x000BCFDC
		protected virtual void OnFillData()
		{
			AxieData axieData = GameServerAPI.AxiesData.Find(this.axieId);
			if (axieData != null)
			{
				this.levelText.text = I2L.level_number.Replace("{number}", axieData.xp.currentLevel.ToString());
				this.classIcon.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", axieData.@class));
				this.classIcon.rectTransform.sizeDelta = new Vector2(20f, 20f);
				this.classHolder.color = GameDefines.ColorFromClass(axieData.@class);
				return;
			}
			this.levelText.text = "";
			this.classHolder.color = Color.clear;
		}

		// Token: 0x0600618D RID: 24973 RVA: 0x000BEEAA File Offset: 0x000BD0AA
		public void SetHighlight(string highlightId)
		{
			this.SetHighlight(highlightId.Equals(this.axieId));
		}

		// Token: 0x0600618E RID: 24974 RVA: 0x000BEEBE File Offset: 0x000BD0BE
		public void SetHighlight(bool b)
		{
			this.highlight.SetActive(b);
		}

		// Token: 0x0600618F RID: 24975 RVA: 0x000BEECC File Offset: 0x000BD0CC
		public void SetActiveButton(bool b, UnityAction onClicked = null)
		{
			this.button.enabled = b;
			if (b)
			{
				this.onClicked = onClicked;
				return;
			}
			this.onClicked = null;
			this.SetHighlight(false);
		}

		// Token: 0x06006190 RID: 24976 RVA: 0x000BEEF3 File Offset: 0x000BD0F3
		public void SetCompactInfo()
		{
			this.titleHolder.gameObject.SetActive(false);
		}

		// Token: 0x06006191 RID: 24977 RVA: 0x000BEF06 File Offset: 0x000BD106
		public void OnButtonClicked()
		{
			UnityAction unityAction = this.onClicked;
			if (unityAction == null)
			{
				return;
			}
			unityAction();
		}

		// Token: 0x06006192 RID: 24978 RVA: 0x000BEF18 File Offset: 0x000BD118
		public void SetNativeSize(float sizeX, float sizeY)
		{
			float num = sizeY / 120f;
			this.rootRT.localScale = Vector3.one * num;
			this.rootRT.sizeDelta = new Vector2(sizeX / num, 120f);
		}

		// Token: 0x0400224D RID: 8781
		[SerializeField]
		private RectTransform rootRT;

		// Token: 0x0400224E RID: 8782
		[SerializeField]
		private Image bgImage;

		// Token: 0x0400224F RID: 8783
		[SerializeField]
		private Image axieAvatar;

		// Token: 0x04002250 RID: 8784
		[SerializeField]
		private SkeletonGraphic avatarSkeleton;

		// Token: 0x04002251 RID: 8785
		[SerializeField]
		private RectTransform titleHolder;

		// Token: 0x04002252 RID: 8786
		[SerializeField]
		private Image classHolder;

		// Token: 0x04002253 RID: 8787
		[SerializeField]
		private Image classIcon;

		// Token: 0x04002254 RID: 8788
		[SerializeField]
		private GameObject highlight;

		// Token: 0x04002255 RID: 8789
		[SerializeField]
		private TextMeshProUGUI levelText;

		// Token: 0x04002256 RID: 8790
		[SerializeField]
		private Button button;

		// Token: 0x04002257 RID: 8791
		private UnityAction onClicked;
	}
}
