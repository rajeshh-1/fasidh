using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Home.HomePvE;
using Origin.State;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200088E RID: 2190
	public class CardLayout : MonoBehaviour
	{
		// Token: 0x06005E95 RID: 24213 RVA: 0x000B4B1D File Offset: 0x000B2D1D
		public CardLayout SetIndexNumber(string number)
		{
			this.indexNumberText.SafeText(number);
			this.indexNumberText.SafeActive(number.IsOk());
			return this;
		}

		// Token: 0x06005E96 RID: 24214 RVA: 0x000B4B40 File Offset: 0x000B2D40
		public CardLayout SetClassSprite(AxieClass characterClass)
		{
			CardLayout.CharacterClassSprite characterClassSprite = this.listSpriteData.FirstOrDefault((CardLayout.CharacterClassSprite x) => x.characterClass == characterClass);
			if (characterClassSprite != null)
			{
				this.classBgImg.sprite = characterClassSprite.descriptionBgSprite;
				this.classIconImg.sprite = characterClassSprite.iconSprite;
			}
			return this;
		}

		// Token: 0x06005E97 RID: 24215 RVA: 0x000B4B98 File Offset: 0x000B2D98
		public CardLayout SetSprite(string key)
		{
			if (this.cardSprite != null)
			{
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(key, delegate(string s, Sprite spr)
				{
					if (spr == null)
					{
						Log.Error("null sprite: " + key, null);
					}
					this.SetSprite(spr);
				}, null);
			}
			return this;
		}

		// Token: 0x06005E98 RID: 24216 RVA: 0x000B4BE5 File Offset: 0x000B2DE5
		public CardLayout SetBackSprite(Sprite spr)
		{
			this.SetSprite(spr);
			return this;
		}

		// Token: 0x06005E99 RID: 24217 RVA: 0x000B4BF0 File Offset: 0x000B2DF0
		private CardLayout SetSprite(Sprite spr)
		{
			this.cardSprite.SafeSprite(spr);
			return this;
		}

		// Token: 0x06005E9A RID: 24218 RVA: 0x000B4BFF File Offset: 0x000B2DFF
		public CardLayout SetDisable(bool b)
		{
			this.disableSlash.SafeActive(b);
			return this;
		}

		// Token: 0x06005E9B RID: 24219 RVA: 0x000B4C0E File Offset: 0x000B2E0E
		public CardLayout SetTitleText(string text)
		{
			this.titleText.SafeText(text);
			return this;
		}

		// Token: 0x06005E9C RID: 24220 RVA: 0x000B4C20 File Offset: 0x000B2E20
		public CardLayout SetCardSkin(int stage)
		{
			if (!HttpConstants.Current.common.enableCardSkin)
			{
				return this;
			}
			AssetDB instance = Locator<AssetDB>.Instance;
			this.cardBGImg.sprite = instance.Get<Sprite>(string.Format("card-skin/frame-{0}", stage));
			this.energyBGImg.sprite = instance.Get<Sprite>(string.Format("card-skin/energy-{0}", stage));
			return this;
		}

		// Token: 0x06005E9D RID: 24221 RVA: 0x000B4C8C File Offset: 0x000B2E8C
		public CardLayout SetAbilityLayout(CardInfo info)
		{
			foreach (CardAttributeView mono in this.listAttributeViews)
			{
				mono.SafeActive(false);
			}
			if (info.attributes.Count == 0)
			{
				return this;
			}
			string address = "card-tag/" + info.attributes[0] + ".png";
			Action<CardAttributeView, Sprite> <>9__1;
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(address, delegate(string _, Sprite abilitySpr)
			{
				int remainDescriptions = 0;
				foreach (CardAttributeView mono2 in this.listAttributeViews)
				{
					mono2.SafeActive(false);
				}
				if (abilitySpr != null && info.attributes.Count > 0)
				{
					CardAttributeView template = this.attributeViewTemplate;
					List<Sprite> list = new List<Sprite>();
					list.Add(abilitySpr);
					IList<CardAttributeView> cacheViews = this.listAttributeViews;
					Action<CardAttributeView, Sprite> setupFunc;
					if ((setupFunc = <>9__1) == null)
					{
						setupFunc = (<>9__1 = delegate(CardAttributeView comp, Sprite spr)
						{
							comp.Setup(spr, info.attributes[0], true);
						});
					}
					Utils.ShowCachedViews<Sprite, CardAttributeView>(template, list, cacheViews, setupFunc);
					remainDescriptions++;
				}
				List<ValueTuple<Sprite, string>> list2 = new List<ValueTuple<Sprite, string>>();
				AssetDB instance = Locator<AssetDB>.Instance;
				for (int i = 1; i < info.attributes.Count; i++)
				{
					string text = info.attributes[i];
					string address2 = "card-tag/" + text;
					Sprite item;
					if (instance.TryGet<Sprite>(address2, out item))
					{
						list2.Add(new ValueTuple<Sprite, string>(item, text));
					}
				}
				remainDescriptions += list2.Count;
				if (remainDescriptions >= 3)
				{
					remainDescriptions = ((abilitySpr != null) ? 0 : 1);
				}
				Utils.ShowCachedViewsAppend<ValueTuple<Sprite, string>, CardAttributeView>(this.attributeViewTemplate, list2, this.listAttributeViews, delegate(CardAttributeView comp, [TupleElementNames(new string[]
				{
					"sprite",
					"description"
				})] ValueTuple<Sprite, string> type)
				{
					int remainDescriptions;
					if (remainDescriptions > 0)
					{
						comp.Setup(type.Item1, type.Item2, true);
						remainDescriptions = remainDescriptions;
						remainDescriptions--;
						return;
					}
					comp.Setup(type.Item1, type.Item2, false);
				});
			}, null);
			return this;
		}

		// Token: 0x06005E9E RID: 24222 RVA: 0x000B4D40 File Offset: 0x000B2F40
		public CardLayout SetMainAbility(CardInfo info)
		{
			string str = info.attributes[0];
			if (info.attributes.Count > 1)
			{
				string b = info.abilityId.ToLower();
				for (int i = 1; i < info.attributes.Count; i++)
				{
					string text = info.attributes[i].ToLower();
					if (text == b)
					{
						str = text;
					}
				}
			}
			string address = "card-tag/" + str + ".png";
			Action<CardAttributeView, Sprite> <>9__1;
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(address, delegate(string _, Sprite abilitySpr)
			{
				foreach (CardAttributeView mono in this.listAttributeViews)
				{
					mono.SafeActive(false);
				}
				if (abilitySpr != null && info.attributes.Count > 0)
				{
					CardAttributeView template = this.attributeViewTemplate;
					List<Sprite> list = new List<Sprite>();
					list.Add(abilitySpr);
					IList<CardAttributeView> cacheViews = this.listAttributeViews;
					Action<CardAttributeView, Sprite> setupFunc;
					if ((setupFunc = <>9__1) == null)
					{
						setupFunc = (<>9__1 = delegate(CardAttributeView comp, Sprite spr)
						{
							comp.Setup(spr, info.attributes[0], true);
						});
					}
					Utils.ShowCachedViews<Sprite, CardAttributeView>(template, list, cacheViews, setupFunc);
				}
			}, null);
			return this;
		}

		// Token: 0x06005E9F RID: 24223 RVA: 0x000B4E06 File Offset: 0x000B3006
		public CardLayout SetNameText(string text)
		{
			this.nameText.SafeText(text);
			return this;
		}

		// Token: 0x06005EA0 RID: 24224 RVA: 0x000B4E15 File Offset: 0x000B3015
		public CardLayout SetLevelText(int level)
		{
			this.levelText.SafeText(level);
			return this;
		}

		// Token: 0x06005EA1 RID: 24225 RVA: 0x000B4E2C File Offset: 0x000B302C
		public CardLayout SetAttributes(int attack, int defense, int healing)
		{
			this.attackText.SafeText(attack);
			this.attackText.transform.parent.SafeActive(attack > 0);
			this.defenceText.SafeText(defense);
			this.defenceText.transform.parent.SafeActive(defense > 0);
			this.healingText.SafeText(healing);
			this.healingText.transform.parent.SafeActive(healing > 0);
			if (this.rtGroupStats != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.rtGroupStats);
			}
			return this;
		}

		// Token: 0x06005EA2 RID: 24226 RVA: 0x000B4ED4 File Offset: 0x000B30D4
		public CardLayout SetEnergyText(int energy)
		{
			if (energy == 99)
			{
				this.energyText.SafeText("∞".ToUpper());
			}
			else
			{
				this.energyText.SafeText(energy);
			}
			if (energy < 0)
			{
				this.energyText.SafeText("X");
			}
			return this;
		}

		// Token: 0x06005EA3 RID: 24227 RVA: 0x000B4F24 File Offset: 0x000B3124
		public CardLayout SetDescText(string text)
		{
			this.descTexts.ForEach(delegate(TextMeshProUGUI x)
			{
				x.SafeText(text);
			});
			return this;
		}

		// Token: 0x06005EA4 RID: 24228 RVA: 0x000B4F56 File Offset: 0x000B3156
		public void ShowPart(bool show)
		{
			this.partIcon.SafeActive(show);
			this.partIconBorder.SafeActive(show);
			this.tmpPartType.SafeActive(show);
		}

		// Token: 0x06005EA5 RID: 24229 RVA: 0x000B4F7C File Offset: 0x000B317C
		public CardLayout SetPartIcon(AxieClass characterClass, PartType axiePartTypeType, int level = 4)
		{
			if (this.partIcon != null && characterClass != AxieClass.None && axiePartTypeType != PartType.None)
			{
				PartLevel partLevel = (PartLevel)Mathf.Max(1, level);
				this.partIcon.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part/{0}_{1}.png", partLevel, axiePartTypeType));
			}
			if (this.partIconBorder != null && axiePartTypeType != PartType.None)
			{
				this.partIconBorder.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part-border/{0}.png", axiePartTypeType));
			}
			this.tmpPartType.SafeText(I2L.SafeGet(string.Format("part.{0}", axiePartTypeType), null, null));
			return this;
		}

		// Token: 0x06005EA6 RID: 24230 RVA: 0x000B502D File Offset: 0x000B322D
		public void ShowAvatar(bool isShowing)
		{
			this.avatar.SafeActive(isShowing);
			this.avatarImage.SafeActive(isShowing);
		}

		// Token: 0x06005EA7 RID: 24231 RVA: 0x000B5048 File Offset: 0x000B3248
		public void ShowCharmInfo(CharmInfo charmInfo, bool isShowing)
		{
			if (this.charmView == null)
			{
				return;
			}
			bool flag = charmInfo != null && isShowing;
			this.charmBorder.SafeActive(flag);
			this.charmView.SafeActive(flag);
			if (flag)
			{
				this.charmView.Setup(charmInfo.Item());
			}
		}

		// Token: 0x06005EA8 RID: 24232 RVA: 0x000B5098 File Offset: 0x000B3298
		public CardLayout SetAvatar(FighterState fighterState)
		{
			string text = (fighterState != null) ? fighterState.FighterId : null;
			string text2 = (fighterState != null) ? fighterState.Info.FighterCode : null;
			this.avatar.freeze = false;
			this.avatar.SafeActive(false);
			this.avatarImage.SafeActive(false);
			if (this.avatar == null || text.IsNotOk() || text2.IsNotOk())
			{
				return null;
			}
			this.currentFighterId = text;
			this.avatar.SafeActive(text2 != "Chimera");
			this.avatarImage.SafeActive(text2 == "Chimera");
			if (text2 == "Axie")
			{
				bool isMorphed = fighterState.Info.GenesMetamorph.IsOk();
				string genes = fighterState.Info.GenesMetamorph.IsOk() ? fighterState.Info.GenesMetamorph : fighterState.Info.Genes;
				Locators.Axie2dSpineGenerator.RenderAxieAsync(this.avatar, text, genes, null, delegate(string _1, Axie2dBuilderResult _2)
				{
					this.<SetAvatar>g__freeze|52_1();
				}, true, "", isMorphed);
			}
			else if (text2 != "Chimera")
			{
				Summoner2dFetcher.RenderAsync(this.avatar, text2, delegate(string id, SkeletonAsset asset)
				{
					this.<SetAvatar>g__freeze|52_1();
				}, true);
			}
			else
			{
				string id2 = text.Split(':', StringSplitOptions.None).First<string>();
				ChimeraInfo chimeraInfo;
				Sprite sprite;
				if (Locators.DataSystem.Get<ChimeraInfos>(null).TryGet(id2, out chimeraInfo) && Locators.AssetDB.TryGet<Sprite>(chimeraInfo.asset, out sprite))
				{
					this.avatarImage.SafeSprite(sprite);
				}
			}
			return this;
		}

		// Token: 0x06005EAC RID: 24236 RVA: 0x000B5243 File Offset: 0x000B3443
		[CompilerGenerated]
		private void <SetAvatar>g__freeze|52_1()
		{
			if (this.avatar != null)
			{
				this.avatar.freeze = true;
				this.avatar.Update(0f);
			}
		}

		// Token: 0x04001FE5 RID: 8165
		public Image cardSprite;

		// Token: 0x04001FE6 RID: 8166
		public UIGrayScale cardSpriteGrayScale;

		// Token: 0x04001FE7 RID: 8167
		public Image classBgImg;

		// Token: 0x04001FE8 RID: 8168
		public Image classIconImg;

		// Token: 0x04001FE9 RID: 8169
		public Image cardBGImg;

		// Token: 0x04001FEA RID: 8170
		public Image energyBGImg;

		// Token: 0x04001FEB RID: 8171
		[Space]
		[Header("Text")]
		public TextMeshProUGUI titleText;

		// Token: 0x04001FEC RID: 8172
		public TextMeshProUGUI energyText;

		// Token: 0x04001FED RID: 8173
		public UIGrayScale energyGrayScale;

		// Token: 0x04001FEE RID: 8174
		public TextMeshProUGUI nameText;

		// Token: 0x04001FEF RID: 8175
		public TextMeshProUGUI levelText;

		// Token: 0x04001FF0 RID: 8176
		public List<TextMeshProUGUI> descTexts;

		// Token: 0x04001FF1 RID: 8177
		public TextMeshProUGUI indexNumberText;

		// Token: 0x04001FF2 RID: 8178
		public RectTransform rtGroupStats;

		// Token: 0x04001FF3 RID: 8179
		public TextMeshProUGUI attackText;

		// Token: 0x04001FF4 RID: 8180
		public TextMeshProUGUI defenceText;

		// Token: 0x04001FF5 RID: 8181
		public TextMeshProUGUI healingText;

		// Token: 0x04001FF6 RID: 8182
		public List<UIGrayScale> stateGrayScales = new List<UIGrayScale>();

		// Token: 0x04001FF7 RID: 8183
		[Space]
		[Header("Part Icon")]
		public Image partIconBorder;

		// Token: 0x04001FF8 RID: 8184
		public Image partIcon;

		// Token: 0x04001FF9 RID: 8185
		public TextMeshProUGUI tmpPartType;

		// Token: 0x04001FFA RID: 8186
		[Space]
		[Header("Others")]
		public Image border;

		// Token: 0x04001FFB RID: 8187
		public Image borderEnergy;

		// Token: 0x04001FFC RID: 8188
		public Image disableSlash;

		// Token: 0x04001FFD RID: 8189
		public UIGrayScale disabledGrayscale;

		// Token: 0x04001FFE RID: 8190
		public SkeletonGraphic avatar;

		// Token: 0x04001FFF RID: 8191
		public Image avatarImage;

		// Token: 0x04002000 RID: 8192
		[SerializeField]
		private List<CardLayout.CharacterClassSprite> listSpriteData;

		// Token: 0x04002001 RID: 8193
		[SerializeField]
		private CardAttributeView attributeViewTemplate;

		// Token: 0x04002002 RID: 8194
		private string currentFighterId;

		// Token: 0x04002003 RID: 8195
		private readonly List<CardAttributeView> listAttributeViews = new List<CardAttributeView>();

		// Token: 0x04002004 RID: 8196
		public Image charmBorder;

		// Token: 0x04002005 RID: 8197
		[SerializeField]
		private CharmView charmView;

		// Token: 0x0200088F RID: 2191
		[Serializable]
		public class CharacterClassSprite
		{
			// Token: 0x04002006 RID: 8198
			public AxieClass characterClass;

			// Token: 0x04002007 RID: 8199
			public Sprite iconSprite;

			// Token: 0x04002008 RID: 8200
			public Sprite descriptionBgSprite;
		}
	}
}
