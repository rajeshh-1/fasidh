using System;
using System.Collections.Generic;
using Core;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000897 RID: 2199
	[ExecuteInEditMode]
	public class CardView : UIBehaviour
	{
		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06005EBD RID: 24253 RVA: 0x000B55A0 File Offset: 0x000B37A0
		private AssetDB assetDB
		{
			get
			{
				return Locator<AssetDB>.Instance;
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06005EBE RID: 24254 RVA: 0x000B55A7 File Offset: 0x000B37A7
		public CardInfo CardInfo
		{
			get
			{
				return this._cardInfo;
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06005EBF RID: 24255 RVA: 0x000B55AF File Offset: 0x000B37AF
		public CharmInfo CharmInfo
		{
			get
			{
				CardViewOptions options = this._options;
				if (options == null)
				{
					return null;
				}
				return options.charmInfo;
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06005EC0 RID: 24256 RVA: 0x000B55C2 File Offset: 0x000B37C2
		public RectTransform TFRoot
		{
			get
			{
				return this._view.tfRoot;
			}
		}

		// Token: 0x06005EC1 RID: 24257 RVA: 0x000B55D0 File Offset: 0x000B37D0
		public void SetCardInfo(CardInfo cardInfo, CardViewOptions options = null)
		{
			this._options = options;
			this._cardInfo = cardInfo;
			CardViewOptions options2 = this._options;
			if (((options2 != null) ? options2.charmInfo : null) != null)
			{
				this._cardInfo = this.ApplyCharmStageModifier(this._cardInfo, this._options.charmInfo);
				this._cardInfo = this.ApplyCharmStatsModifier(this._cardInfo, this._options.charmInfo);
			}
			CardVisualInfo visualInfo = this._cardInfo.GetVisualInfo(this._options);
			this._view.textName.text = visualInfo.lName;
			this._view.textDesc.text = visualInfo.lDesc;
			this._view.textEnergy.text = this.GetEnergyText(this._cardInfo.energy);
			this._view.imgCardBG.sprite = this.assetDB.Get<Sprite>(string.Format("card-skin/frame-{0}", this.GetSkinId(this._cardInfo)));
			this._view.imgEnergyBG.sprite = this.assetDB.Get<Sprite>(string.Format("card-skin/energy-{0}", this.GetSkinId(this._cardInfo)));
			this._view.imgClassBG.sprite = this.assetDB.Get<Sprite>(string.Format("card-class-bg/{0}", this._cardInfo.partClass));
			this._view.imgClassIcon.sprite = this.assetDB.Get<Sprite>(string.Format("card-class-icon/{0}", this._cardInfo.partClass));
			this._view.imgPartIcon.sprite = this.assetDB.Get<Sprite>(string.Format("part/Golden_{0}", this._cardInfo.partType));
			this._view.SetGrayScale(options != null && options.grayscaleCard);
			this._view.frameMorph.gameObject.SetActive(options != null && options.isMorphed);
			string spriteName = visualInfo.spriteName;
			this._view.imgCard.sprite = this.assetDB.Get<Sprite>(spriteName);
			this._view.textStatsAtk.text = this._cardInfo.attack.ToString();
			this._view.textStatsAtk.transform.parent.gameObject.SetActive(this._cardInfo.attack > 0);
			this._view.textStatsDef.text = this._cardInfo.defense.ToString();
			this._view.textStatsDef.transform.parent.gameObject.SetActive(this._cardInfo.defense > 0);
			this._view.textStatsHeal.text = this._cardInfo.healing.ToString();
			this._view.textStatsHeal.transform.parent.gameObject.SetActive(this._cardInfo.healing > 0);
			GameObject gameObject = this._view.imgCharmBG.gameObject;
			CardViewOptions options3 = this._options;
			gameObject.SetActive(((options3 != null) ? options3.charmInfo : null) != null);
			CardViewOptions options4 = this._options;
			if (((options4 != null) ? options4.charmInfo : null) != null)
			{
				this._view.imgCharmIcon.LoadSpriteAsync(this._options.charmInfo.Item().image, null);
			}
			this.SetupAttributes();
			this.UpdateViewRootScale();
		}

		// Token: 0x06005EC2 RID: 24258 RVA: 0x000B5958 File Offset: 0x000B3B58
		private CardInfo ApplyCharmStageModifier(CardInfo cardInfo, CharmInfo charmInfo)
		{
			if (charmInfo.modifierStage == 0)
			{
				return cardInfo;
			}
			int stage = cardInfo.stage + charmInfo.modifierStage;
			return CardInfoDictionary.Find(cardInfo.abilityId, stage) ?? cardInfo;
		}

		// Token: 0x06005EC3 RID: 24259 RVA: 0x000B5990 File Offset: 0x000B3B90
		private CardInfo ApplyCharmStatsModifier(CardInfo cardInfo, CharmInfo charmInfo)
		{
			CardInfo cardInfo2 = JsonConvert.DeserializeObject<CardInfo>(JsonConvert.SerializeObject(cardInfo));
			cardInfo2.energy += charmInfo.energy;
			cardInfo2.attack += charmInfo.damage;
			cardInfo2.attack += (int)((float)(cardInfo2.attack * charmInfo.dmgPct) / 100f);
			cardInfo2.defense += charmInfo.shield;
			cardInfo2.defense += (int)((float)(cardInfo2.defense * charmInfo.shieldPct) / 100f);
			cardInfo2.healing += charmInfo.heal;
			cardInfo2.healing += (int)((float)(cardInfo2.healing * charmInfo.healPct) / 100f);
			return cardInfo2;
		}

		// Token: 0x06005EC4 RID: 24260 RVA: 0x000B5A5C File Offset: 0x000B3C5C
		private int GetSkinId(CardInfo cardInfo)
		{
			if (HttpConstants.Current.common.enableCardSkin)
			{
				return cardInfo.stage;
			}
			return 0;
		}

		// Token: 0x06005EC5 RID: 24261 RVA: 0x000B5A78 File Offset: 0x000B3C78
		private void SetupAttributes()
		{
			if (this._attrPools == null)
			{
				this._attrPools = new MonoPool<CardAttributeView>(() => UnityEngine.Object.Instantiate<CardAttributeView>(this._view.prefabAttribute, this._view.tfRootAttr));
			}
			this._attrPools.ReleaseActiveItems();
			if (this.CardInfo.attributes.Count == 0)
			{
				return;
			}
			List<string> list = new List<string>(this.CardInfo.attributes);
			list.RemoveAll((string attr) => !this.assetDB.IsLoaded(this.AttributeSprite(attr)));
			for (int i = 0; i < list.Count; i++)
			{
				string attribute = list[i];
				Sprite abilitySprite = this.assetDB.Get<Sprite>(this.AttributeSprite(attribute));
				this._attrPools.Get().Setup(abilitySprite, attribute, i < 1 || list.Count <= 2);
			}
		}

		// Token: 0x06005EC6 RID: 24262 RVA: 0x000B5B37 File Offset: 0x000B3D37
		private string AttributeSprite(string attribute)
		{
			return "card-tag/" + attribute;
		}

		// Token: 0x06005EC7 RID: 24263 RVA: 0x000B5B44 File Offset: 0x000B3D44
		private string GetEnergyText(int energy)
		{
			int num = energy;
			string result;
			if (num == 99)
			{
				result = "∞".ToUpper();
			}
			else if (num < 0)
			{
				result = "X";
			}
			else
			{
				result = energy.ToString();
			}
			return result;
		}

		// Token: 0x06005EC8 RID: 24264 RVA: 0x000B5B7A File Offset: 0x000B3D7A
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			this.UpdateViewRootScale();
		}

		// Token: 0x06005EC9 RID: 24265 RVA: 0x000B5B88 File Offset: 0x000B3D88
		public void Resize(float scale)
		{
			Component parent = this._view.tfRoot.parent;
			Vector2 sizeDelta = this._view.BaseSize * scale;
			parent.GetComponent<RectTransform>().sizeDelta = sizeDelta;
		}

		// Token: 0x06005ECA RID: 24266 RVA: 0x000B5BC4 File Offset: 0x000B3DC4
		private void UpdateViewRootScale()
		{
			Rect rect = this._view.tfRoot.parent.GetRect();
			float a = rect.width / this._view.BaseSize.x;
			float b = rect.height / this._view.BaseSize.y;
			float d = Mathf.Min(a, b);
			this._view.tfRoot.localScale = Vector3.one * d;
		}

		// Token: 0x04002019 RID: 8217
		[SerializeField]
		private CardView.View _view;

		// Token: 0x0400201A RID: 8218
		private CardInfo _cardInfo;

		// Token: 0x0400201B RID: 8219
		private CardViewOptions _options;

		// Token: 0x0400201C RID: 8220
		private MonoPool<CardAttributeView> _attrPools;

		// Token: 0x02000898 RID: 2200
		[Serializable]
		private class View
		{
			// Token: 0x170010BC RID: 4284
			// (get) Token: 0x06005ECE RID: 24270 RVA: 0x000B5C76 File Offset: 0x000B3E76
			public Vector2 BaseSize
			{
				get
				{
					return this._baseSize;
				}
			}

			// Token: 0x170010BD RID: 4285
			// (get) Token: 0x06005ECF RID: 24271 RVA: 0x000B5C7E File Offset: 0x000B3E7E
			public RectTransform tfRoot
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x170010BE RID: 4286
			// (get) Token: 0x06005ED0 RID: 24272 RVA: 0x000B5C8C File Offset: 0x000B3E8C
			public TextMeshProUGUI textEnergy
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x170010BF RID: 4287
			// (get) Token: 0x06005ED1 RID: 24273 RVA: 0x000B5C9A File Offset: 0x000B3E9A
			public TextMeshProUGUI textName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x170010C0 RID: 4288
			// (get) Token: 0x06005ED2 RID: 24274 RVA: 0x000B5CA8 File Offset: 0x000B3EA8
			public TextMeshProUGUI textDesc
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x170010C1 RID: 4289
			// (get) Token: 0x06005ED3 RID: 24275 RVA: 0x000B5CB6 File Offset: 0x000B3EB6
			public Image imgPartIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x170010C2 RID: 4290
			// (get) Token: 0x06005ED4 RID: 24276 RVA: 0x000B5CC4 File Offset: 0x000B3EC4
			public RectTransform tfRootAttr
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(5);
				}
			}

			// Token: 0x170010C3 RID: 4291
			// (get) Token: 0x06005ED5 RID: 24277 RVA: 0x000B5CD2 File Offset: 0x000B3ED2
			public CardAttributeView prefabAttribute
			{
				get
				{
					return this._linker.UnsafeGet<CardAttributeView>(6);
				}
			}

			// Token: 0x170010C4 RID: 4292
			// (get) Token: 0x06005ED6 RID: 24278 RVA: 0x000B5CE0 File Offset: 0x000B3EE0
			public Image imgCharmIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(7);
				}
			}

			// Token: 0x170010C5 RID: 4293
			// (get) Token: 0x06005ED7 RID: 24279 RVA: 0x000B5CEE File Offset: 0x000B3EEE
			public Image imgCharmBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(8);
				}
			}

			// Token: 0x170010C6 RID: 4294
			// (get) Token: 0x06005ED8 RID: 24280 RVA: 0x000B5CFC File Offset: 0x000B3EFC
			public RectTransform tfRootStats
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(9);
				}
			}

			// Token: 0x170010C7 RID: 4295
			// (get) Token: 0x06005ED9 RID: 24281 RVA: 0x000B5D0B File Offset: 0x000B3F0B
			public TextMeshProUGUI textStatsAtk
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(10);
				}
			}

			// Token: 0x170010C8 RID: 4296
			// (get) Token: 0x06005EDA RID: 24282 RVA: 0x000B5D1A File Offset: 0x000B3F1A
			public TextMeshProUGUI textStatsDef
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(11);
				}
			}

			// Token: 0x170010C9 RID: 4297
			// (get) Token: 0x06005EDB RID: 24283 RVA: 0x000B5D29 File Offset: 0x000B3F29
			public TextMeshProUGUI textStatsHeal
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(12);
				}
			}

			// Token: 0x170010CA RID: 4298
			// (get) Token: 0x06005EDC RID: 24284 RVA: 0x000B5D38 File Offset: 0x000B3F38
			public Image imgCard
			{
				get
				{
					return this._linker.UnsafeGet<Image>(13);
				}
			}

			// Token: 0x170010CB RID: 4299
			// (get) Token: 0x06005EDD RID: 24285 RVA: 0x000B5D47 File Offset: 0x000B3F47
			public Image imgClassIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(14);
				}
			}

			// Token: 0x170010CC RID: 4300
			// (get) Token: 0x06005EDE RID: 24286 RVA: 0x000B5D56 File Offset: 0x000B3F56
			public Image imgClassBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(15);
				}
			}

			// Token: 0x170010CD RID: 4301
			// (get) Token: 0x06005EDF RID: 24287 RVA: 0x000B5D65 File Offset: 0x000B3F65
			public Image imgCardBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(16);
				}
			}

			// Token: 0x170010CE RID: 4302
			// (get) Token: 0x06005EE0 RID: 24288 RVA: 0x000B5D74 File Offset: 0x000B3F74
			public Image imgEnergyBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(17);
				}
			}

			// Token: 0x170010CF RID: 4303
			// (get) Token: 0x06005EE1 RID: 24289 RVA: 0x000B5D83 File Offset: 0x000B3F83
			public UIGrayScale grayscaleImgCard
			{
				get
				{
					return this._linker.UnsafeGet<UIGrayScale>(18);
				}
			}

			// Token: 0x170010D0 RID: 4304
			// (get) Token: 0x06005EE2 RID: 24290 RVA: 0x000B5D92 File Offset: 0x000B3F92
			public UIGrayScale grayscaleEnergy
			{
				get
				{
					return this._linker.UnsafeGet<UIGrayScale>(19);
				}
			}

			// Token: 0x170010D1 RID: 4305
			// (get) Token: 0x06005EE3 RID: 24291 RVA: 0x000B5DA1 File Offset: 0x000B3FA1
			public UIGrayScale grayscaleStats
			{
				get
				{
					return this._linker.UnsafeGet<UIGrayScale>(20);
				}
			}

			// Token: 0x170010D2 RID: 4306
			// (get) Token: 0x06005EE4 RID: 24292 RVA: 0x000B5DB0 File Offset: 0x000B3FB0
			public Image frameMorph
			{
				get
				{
					return this._linker.UnsafeGet<Image>(21);
				}
			}

			// Token: 0x06005EE5 RID: 24293 RVA: 0x000B5DBF File Offset: 0x000B3FBF
			public void SetGrayScale(bool value)
			{
				if (this._previousGrayscaleValue == value)
				{
					return;
				}
				this._previousGrayscaleValue = value;
				this.grayscaleImgCard.SetGrayscaleForce(value);
				this.grayscaleEnergy.SetGrayscaleForce(value);
				this.grayscaleStats.SetGrayscaleForce(value);
			}

			// Token: 0x0400201D RID: 8221
			[SerializeField]
			private ComponentLinker _linker;

			// Token: 0x0400201E RID: 8222
			[SerializeField]
			private Vector2 _baseSize;

			// Token: 0x0400201F RID: 8223
			private bool _previousGrayscaleValue;
		}
	}
}
