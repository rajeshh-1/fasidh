using System;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Origin.State;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000784 RID: 1924
	public class AttackEntryView : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x06005A31 RID: 23089 RVA: 0x000A3156 File Offset: 0x000A1356
		private void Awake()
		{
			if (this.canvasGroup == null)
			{
				this.canvasGroup = base.GetComponent<CanvasGroup>();
			}
			if (this.rectTransform == null)
			{
				this.rectTransform = base.GetComponent<RectTransform>();
			}
		}

		// Token: 0x06005A32 RID: 23090 RVA: 0x000A318C File Offset: 0x000A138C
		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			Action<AttackEntryView> action = this.onPointerEnter;
			if (action != null)
			{
				action(this);
			}
			Tween tween = this.tweenColor;
			if (tween != null)
			{
				tween.Kill(false);
			}
			this.tweenColor = this.background.DOColor(AttackEntryView.colorActive, 0.25f);
		}

		// Token: 0x06005A33 RID: 23091 RVA: 0x000A31D8 File Offset: 0x000A13D8
		public virtual void OnPointerExit(PointerEventData eventData)
		{
			Action<AttackEntryView> action = this.onPointerExit;
			if (action != null)
			{
				action(this);
			}
			Tween tween = this.tweenColor;
			if (tween != null)
			{
				tween.Kill(false);
			}
			this.tweenColor = this.background.DOColor(Color.white, 0.25f);
		}

		// Token: 0x06005A34 RID: 23092 RVA: 0x000A3224 File Offset: 0x000A1424
		public void Setup(CardActionParam param)
		{
			this.battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(param.cardUniqueId);
			bool flag = false;
			if (this.battleCardInfo != null)
			{
				flag = (this.battleCardInfo.master.abilityType == AbilityType.Secret);
				string address = "card-tag/" + this.battleCardInfo.master.abilityType.ToString() + ".png";
				CardState cardState = this.battleCardInfo.cardState;
				if (cardState != null && cardState.Shield > 0U)
				{
					address = "card-tag/Secret.png";
					flag = true;
				}
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(address, delegate(string _, Sprite spr)
				{
					if (spr != null && this.battleCardInfo.master.attributes.Count > 0)
					{
						string attribute = this.battleCardInfo.master.attributes[0];
						CardState cardState2 = this.battleCardInfo.cardState;
						if (cardState2 != null && cardState2.Shield > 0U)
						{
							attribute = "Secret";
						}
						this.cardAttributeView.Setup(spr, attribute, true);
					}
				}, null);
			}
			FighterState attacker = param.attacker;
			FighterState defender = param.defender;
			this.rootRect.anchoredPosition = new Vector2(-this.rootRect.rect.width, 0f);
			this.background.sprite = (param.yourTeam ? this.myTeamBGSprite : this.enemyTeamBGSprite);
			this.background.color = Color.white;
			this.background.transform.localScale = new Vector3((float)(param.yourTeam ? 1 : -1), 1f, 1f);
			this.turnTxt.gameObject.transform.parent.SafeActive(param.isNewTurn);
			this.turnTxt.SafeText(string.Format("{0} {1:D2}", I2L.turn, param.turnNumber));
			bool flag2 = flag && BattleData.instance.liveMode == LiveMode.Live && !param.yourTeam;
			this.axie1.SafeEnable(attacker != null && attacker.Info.FighterCode != "Chimera" && !flag2);
			this.axie2.SafeEnable(defender != null && defender.Info.FighterCode != "Chimera" && !flag2);
			this.axie1Image.SafeActive(attacker != null && attacker.Info.FighterCode == "Chimera");
			this.axie2Image.SafeActive(defender != null && defender.Info.FighterCode == "Chimera");
			if (attacker != null)
			{
				if (attacker.Info.FighterCode == "Axie")
				{
					Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(this.axie1, attacker.FighterId, attacker.Info.MorphedOrOriginGene, null, null, true, "", attacker.Info.IsMorphed());
				}
				else if (attacker.Info.FighterCode != "Chimera")
				{
					Summoner2dFetcher.RenderAsync(this.axie1, attacker.Info.FighterCode, null, true);
				}
				else
				{
					ChimeraInfo chimeraInfo = Locator<DataSystem>.Instance.Get<ChimeraInfos>(null).Get(attacker.Info.Id);
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(chimeraInfo.avatar, delegate(string _, Sprite sprite)
					{
						this.axie1Image.SafeSprite(sprite);
					}, null);
				}
			}
			if (defender != null)
			{
				if (defender.Info.FighterCode == "Axie")
				{
					Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(this.axie2, defender.FighterId, defender.Info.MorphedOrOriginGene, null, null, false, "", defender.Info.IsMorphed());
				}
				else if (defender.Info.FighterCode != "Chimera")
				{
					Summoner2dFetcher.RenderAsync(this.axie2, defender.Info.FighterCode, delegate(string id, SkeletonAsset asset)
					{
					}, false);
				}
				else
				{
					ChimeraInfo chimeraInfo2 = Locator<DataSystem>.Instance.Get<ChimeraInfos>(null).Get(defender.Info.Id);
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(chimeraInfo2.avatar, delegate(string id, Sprite sprite)
					{
						this.axie2Image.SafeSprite(sprite);
					}, null);
				}
			}
			this.axie1.freeze = true;
			this.axie2.freeze = true;
		}

		// Token: 0x06005A35 RID: 23093 RVA: 0x000A3620 File Offset: 0x000A1820
		public void FlyIn(float delay = 0f, bool skipAnimation = false)
		{
			if (skipAnimation)
			{
				this.rootRect.anchoredPosition = new Vector2(0f, this.rootRect.anchoredPosition.y);
				return;
			}
			this.rootRect.anchoredPosition = new Vector2(-this.rootRect.rect.width - 10f, 0f);
			this.rootRect.DOAnchorPosX(0f, 0.4f, false).SetDelay(delay);
		}

		// Token: 0x06005A36 RID: 23094 RVA: 0x000A36A4 File Offset: 0x000A18A4
		public Tweener FlyOut(float delay = 0f)
		{
			this.rootRect.anchoredPosition = new Vector2(0f, 0f);
			return this.rootRect.DOAnchorPosX(-this.rootRect.rect.width - 10f, 0.15f, false).SetDelay(delay);
		}

		// Token: 0x06005A37 RID: 23095 RVA: 0x000A36FC File Offset: 0x000A18FC
		public void SetAlpha(float alpha)
		{
			this.canvasGroup.alpha = alpha;
		}

		// Token: 0x06005A38 RID: 23096 RVA: 0x000A370A File Offset: 0x000A190A
		public void OnClick()
		{
			System.Action action = this.onClick;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04001ACB RID: 6859
		private static readonly Color colorActive = new Color32(byte.MaxValue, 200, 200, byte.MaxValue);

		// Token: 0x04001ACC RID: 6860
		public SkeletonGraphic axie1;

		// Token: 0x04001ACD RID: 6861
		public SkeletonGraphic axie2;

		// Token: 0x04001ACE RID: 6862
		public Image axie1Image;

		// Token: 0x04001ACF RID: 6863
		public Image axie2Image;

		// Token: 0x04001AD0 RID: 6864
		[SerializeField]
		private CardAttributeView cardAttributeView;

		// Token: 0x04001AD1 RID: 6865
		public TextMeshProUGUI turnTxt;

		// Token: 0x04001AD2 RID: 6866
		public CanvasGroup canvasGroup;

		// Token: 0x04001AD3 RID: 6867
		public RectTransform rectTransform;

		// Token: 0x04001AD4 RID: 6868
		public RectTransform rootRect;

		// Token: 0x04001AD5 RID: 6869
		[SerializeField]
		private Sprite myTeamBGSprite;

		// Token: 0x04001AD6 RID: 6870
		[SerializeField]
		private Sprite enemyTeamBGSprite;

		// Token: 0x04001AD7 RID: 6871
		[SerializeField]
		private Image background;

		// Token: 0x04001AD8 RID: 6872
		public BattleCardInfo battleCardInfo;

		// Token: 0x04001AD9 RID: 6873
		public System.Action onClick;

		// Token: 0x04001ADA RID: 6874
		public Action<AttackEntryView> onPointerEnter;

		// Token: 0x04001ADB RID: 6875
		public Action<AttackEntryView> onPointerExit;

		// Token: 0x04001ADC RID: 6876
		private Tween tweenColor;
	}
}
