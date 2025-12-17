using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using JetBrains.Annotations;
using Origin;
using Origin.State;
using SkyMavis.AxieMixer;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200089B RID: 2203
	public class CommonCard : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x06005EEE RID: 24302 RVA: 0x000B5FB2 File Offset: 0x000B41B2
		public void SetHoverCard(bool value)
		{
			this.isHoverCard = value;
		}

		// Token: 0x06005EEF RID: 24303 RVA: 0x000B5FBC File Offset: 0x000B41BC
		public void SetBorder(List<string> types)
		{
			if (!HttpConstants.Current.battle.enableAttributeVFX)
			{
				return;
			}
			if (this.border == null || types == null || types.Count == 0)
			{
				CardAttributeVFXManager instance = CardAttributeVFXManager.Instance;
				if (instance == null)
				{
					return;
				}
				instance.Deregister(this.border);
				return;
			}
			else
			{
				CardAttributeVfxInfo attributeVFX = this.GetAttributeVFX(types);
				if (attributeVFX != null)
				{
					CardAttributeVFXManager instance2 = CardAttributeVFXManager.Instance;
					if (instance2 == null)
					{
						return;
					}
					instance2.Register(this.border, attributeVFX.vfx);
					return;
				}
				else
				{
					CardAttributeVFXManager instance3 = CardAttributeVFXManager.Instance;
					if (instance3 == null)
					{
						return;
					}
					instance3.Deregister(this.border);
					return;
				}
			}
		}

		// Token: 0x06005EF0 RID: 24304 RVA: 0x000B6048 File Offset: 0x000B4248
		private CardAttributeVfxInfo GetAttributeVFX(List<string> types)
		{
			IEnumerable<CardAttributeVfxInfo> source = from config in Locator<DataSystem>.Instance.Get<CardAttributeVfxInfos>(null)
			where types.Contains(config.attribute)
			select config;
			IEnumerable<CardAttributeVfxInfo> enumerable;
			if (!this.isHoverCard)
			{
				enumerable = from config in source
				where config.hand
				select config;
			}
			else
			{
				enumerable = from config in source
				where config.hover
				select config;
			}
			source = enumerable;
			if (source.Count<CardAttributeVfxInfo>() > 0)
			{
				return (from config in source
				orderby config.priority descending
				select config).ElementAt(0);
			}
			return null;
		}

		// Token: 0x06005EF1 RID: 24305 RVA: 0x000B610A File Offset: 0x000B430A
		[UsedImplicitly]
		public void SetAlphaString(string alpha)
		{
			this.SetAlpha(alpha);
		}

		// Token: 0x06005EF2 RID: 24306 RVA: 0x000B6114 File Offset: 0x000B4314
		public void SetAlpha(string alpha)
		{
			float alpha2;
			if (float.TryParse(alpha, NumberStyles.Float, CultureInfo.InvariantCulture, out alpha2))
			{
				Tweener tweener = this.fadeTweener;
				if (tweener != null)
				{
					tweener.Kill(true);
				}
				this.canvasGroup.alpha = alpha2;
			}
		}

		// Token: 0x06005EF3 RID: 24307 RVA: 0x000B6153 File Offset: 0x000B4353
		[Button]
		public void SetCastableBool(bool shouldCast)
		{
			this.castable = shouldCast;
		}

		// Token: 0x06005EF4 RID: 24308 RVA: 0x000B615C File Offset: 0x000B435C
		[UsedImplicitly]
		public void SetCastableString(string shouldCast)
		{
			this.SetCastable(shouldCast);
		}

		// Token: 0x06005EF5 RID: 24309 RVA: 0x000B6168 File Offset: 0x000B4368
		public void SetCastable(string shouldCast)
		{
			bool flag;
			if (bool.TryParse(shouldCast, out flag))
			{
				this.castable = flag;
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06005EF6 RID: 24310 RVA: 0x000B6186 File Offset: 0x000B4386
		public bool isDisableState
		{
			get
			{
				return this.visualState == CardVisualState.Disabled;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06005EF7 RID: 24311 RVA: 0x000B6191 File Offset: 0x000B4391
		// (set) Token: 0x06005EF8 RID: 24312 RVA: 0x000B61AF File Offset: 0x000B43AF
		public CardInfo cardInfo
		{
			get
			{
				BattleCardInfo battleCardInfo = this.battleCardInfo;
				return ((battleCardInfo != null) ? battleCardInfo.master : null) ?? this._cardInfo;
			}
			set
			{
				this._cardInfo = value;
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06005EF9 RID: 24313 RVA: 0x000B61B8 File Offset: 0x000B43B8
		// (set) Token: 0x06005EFA RID: 24314 RVA: 0x000B61D4 File Offset: 0x000B43D4
		public string uniqueId
		{
			get
			{
				if (this.battleCardInfo != null)
				{
					return this.battleCardInfo.uniqueId;
				}
				return this._uniqueId;
			}
			set
			{
				this._uniqueId = value;
			}
		}

		// Token: 0x06005EFB RID: 24315 RVA: 0x000B61E0 File Offset: 0x000B43E0
		[Button]
		private void Awake()
		{
			this.rootTransform.pivot = Vector2.one / 2f;
			this.rootTransform.anchorMin = Vector2.one / 2f;
			this.rootTransform.anchorMax = Vector2.one / 2f;
			this.rootTransform.sizeDelta = new Vector2(160f, 250f);
		}

		// Token: 0x06005EFC RID: 24316 RVA: 0x000B6255 File Offset: 0x000B4455
		private void OnDestroy()
		{
			CardAttributeVFXManager instance = CardAttributeVFXManager.Instance;
			if (instance == null)
			{
				return;
			}
			instance.Deregister(this.border);
		}

		// Token: 0x06005EFD RID: 24317 RVA: 0x000B626C File Offset: 0x000B446C
		public void Reset()
		{
			this.isHoverCard = false;
			this.battleCardInfo = null;
			this.cardInfo = null;
			this.CharmInfo = null;
			this.vfxAttributes = null;
			this.SetBorder(null);
			this.ShowOutlineMorph(false);
			if (this.rootTransform != null)
			{
				base.StopAllCoroutines();
				this.isDragging = false;
				this.rootTransform.anchoredPosition = Vector2.zero;
				this.rootTransform.gameObject.SafeActive(true);
			}
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x000B62E8 File Offset: 0x000B44E8
		private void Update()
		{
			if (this.isDragging)
			{
				Vector2 vector = this.rootTransform.position;
				vector = Vector2.MoveTowards(vector, this.dragPos, Time.unscaledDeltaTime * 4000f);
				this.rootTransform.position = new Vector3(vector.x, vector.y, 0f);
				return;
			}
			if (this.moveFactor > 0f)
			{
				this.moveFactor -= Time.deltaTime * this.moveSpeed;
				float num = this.moveFactor;
				if (this.moveFactor <= 0f)
				{
					this.moveFactor = -1f;
					num = 0f;
				}
				Vector2 anchoredPosition = Vector2.Lerp(this.dragPos, Vector2.zero, 1f - num);
				this.rootTransform.anchoredPosition = anchoredPosition;
			}
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x000B63B7 File Offset: 0x000B45B7
		public void OnPointerClick(PointerEventData eventData)
		{
			if (this.clickable)
			{
				Action<CommonCard> onClick = this.OnClick;
				if (onClick == null)
				{
					return;
				}
				onClick(this);
			}
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x000B63D2 File Offset: 0x000B45D2
		public void ActiveTrail(bool active)
		{
			this.trail.SetActive(active);
		}

		// Token: 0x06005F01 RID: 24321 RVA: 0x000B63E0 File Offset: 0x000B45E0
		public void SetSelected(bool selected)
		{
			this.ActiveOutline(selected);
		}

		// Token: 0x06005F02 RID: 24322 RVA: 0x000B63E9 File Offset: 0x000B45E9
		public void ActiveBackglow(bool active, Color color)
		{
			this.backglow.color = color;
			this.backglow.gameObject.SetActive(active);
		}

		// Token: 0x06005F03 RID: 24323 RVA: 0x000B6408 File Offset: 0x000B4608
		private void ActiveOutline(bool active)
		{
			this.outline.SafeActive(active);
		}

		// Token: 0x06005F04 RID: 24324 RVA: 0x000B6416 File Offset: 0x000B4616
		public void ShowOutlineMorph(bool active)
		{
			this.outlineMorph.SafeActive(active && HttpConstants.Current.metamorph.enableMorphedCardOutlineInBattle);
		}

		// Token: 0x06005F05 RID: 24325 RVA: 0x000B6438 File Offset: 0x000B4638
		public void SetIndexNumber(string number)
		{
			this.indexNumber = number;
			this.layoutLayers.ForEach(delegate(CardLayout x)
			{
				x.SetIndexNumber(number);
			});
		}

		// Token: 0x06005F06 RID: 24326 RVA: 0x000B6478 File Offset: 0x000B4678
		public void SetVisualState(CardVisualState state, List<string> theVfxAttributes)
		{
			this.visualState = state;
			this.vfxAttributes = theVfxAttributes;
			this.SetBorder(this.vfxAttributes);
			int num = (state <= CardVisualState.Playable) ? 0 : 1;
			foreach (CardLayout cardLayout in this.layoutLayers)
			{
				if (cardLayout.disabledGrayscale)
				{
					cardLayout.disabledGrayscale.SetGrayscaleForce(1f);
				}
				if (cardLayout.energyGrayScale)
				{
					cardLayout.energyGrayScale.SetGrayscaleForce((float)num);
				}
				if (cardLayout.cardSpriteGrayScale)
				{
					cardLayout.cardSpriteGrayScale.SetGrayscaleForce((float)num);
				}
				foreach (UIGrayScale uigrayScale in from x in cardLayout.stateGrayScales
				where x
				select x)
				{
					uigrayScale.SetGrayscaleForce((float)num);
				}
				cardLayout.SetDisable(state == CardVisualState.Disabled);
			}
		}

		// Token: 0x06005F07 RID: 24327 RVA: 0x000B658C File Offset: 0x000B478C
		public void SetAlphaFloat(float alpha)
		{
			Tweener tweener = this.fadeTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			this.canvasGroup.alpha = alpha;
		}

		// Token: 0x06005F08 RID: 24328 RVA: 0x000B65AC File Offset: 0x000B47AC
		public Tweener DOFade(float alpha, float time)
		{
			Tweener tweener = this.fadeTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			this.fadeTweener = this.canvasGroup.DOFade(alpha, time);
			return this.fadeTweener;
		}

		// Token: 0x06005F09 RID: 24329 RVA: 0x000B65D9 File Offset: 0x000B47D9
		public void SetScale(float s)
		{
			Tweener tweener = this.scaleTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			base.transform.localScale = s * Vector3.one;
		}

		// Token: 0x06005F0A RID: 24330 RVA: 0x000B6603 File Offset: 0x000B4803
		public Tweener DOScale(float s, float time)
		{
			Tweener tweener = this.scaleTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			this.scaleTweener = base.transform.DOScale(s, time);
			return this.scaleTweener;
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x000B6630 File Offset: 0x000B4830
		public void SetPosition(Vector3 pos)
		{
			Tweener tweener = this.moveTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			base.transform.position = pos;
		}

		// Token: 0x06005F0C RID: 24332 RVA: 0x000B6650 File Offset: 0x000B4850
		public Tweener DOMove(Vector3 pos, float duration)
		{
			this.CancelDrag(true);
			Tweener tweener = this.moveTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			this.moveTweener = base.transform.DOMove(pos, duration, false);
			return this.moveTweener;
		}

		// Token: 0x06005F0D RID: 24333 RVA: 0x000B6685 File Offset: 0x000B4885
		public void SetRotate(float z)
		{
			Tweener tweener = this.rotateTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			base.transform.localRotation = Quaternion.Euler(0f, 0f, z);
		}

		// Token: 0x06005F0E RID: 24334 RVA: 0x000B66B4 File Offset: 0x000B48B4
		public Tweener DORotate(Vector3 rotate, float time, bool completeLastOne = true)
		{
			Tweener tweener = this.rotateTweener;
			if (tweener != null)
			{
				tweener.Kill(completeLastOne);
			}
			this.rotateTweener = base.transform.DOLocalRotate(rotate, time, RotateMode.Fast);
			return this.rotateTweener;
		}

		// Token: 0x06005F0F RID: 24335 RVA: 0x000B66E2 File Offset: 0x000B48E2
		public void SetVisible(bool b)
		{
			this.rootTransform.gameObject.SetActive(b);
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x000B66F8 File Offset: 0x000B48F8
		public CommonCard ShowPart(bool isShowing)
		{
			CardLayout[] array = this.layoutLayers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ShowPart(isShowing);
			}
			return this;
		}

		// Token: 0x06005F11 RID: 24337 RVA: 0x000B6724 File Offset: 0x000B4924
		public CommonCard ShowAvatar(bool isShowing)
		{
			CardLayout[] array = this.layoutLayers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ShowAvatar(isShowing);
			}
			return this;
		}

		// Token: 0x06005F12 RID: 24338 RVA: 0x000B6750 File Offset: 0x000B4950
		public CommonCard ShowCharmInfo(bool isShowing)
		{
			CardLayout[] array = this.layoutLayers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ShowCharmInfo(this.CharmInfo, isShowing);
			}
			return this;
		}

		// Token: 0x06005F13 RID: 24339 RVA: 0x000B6784 File Offset: 0x000B4984
		[Button]
		public void ResizeByHeight(float preferHeight)
		{
			float num = preferHeight / 250f;
			this.rectTransform.sizeDelta = new Vector2(160f * num, 250f * num);
			this.rootTransform.localScale = Vector3.one * num;
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x000B67D0 File Offset: 0x000B49D0
		public void SetBattleCardInfo(BattleCardInfo info)
		{
			this.battleCardInfo = info;
			this.SetCharmInfo(null);
			if (info == null || info.IsDummyCard())
			{
				base.name = "card_dummy";
				this.FillDummyLayout();
				this.ShowCharmInfo(false);
				return;
			}
			string format = "card_{0}_{1}_{2}";
			object uniqueId = info.uniqueId;
			object arg = info.master.partType;
			CardInfo master = info.master;
			base.name = string.Format(format, uniqueId, arg, (master != null) ? master.abilityId : null);
			this.FillAbilityLayout(info);
			if (info.cardState != null && info.cardState.Info.EnhanceCardId.IsSome)
			{
				string valueOrDefault = info.cardState.Info.EnhanceCardId.ValueOrDefault;
				CharmInfo charmInfo;
				Locator<DataSystem>.Instance.Get<CharmInfos>(null).TryGet(valueOrDefault, out charmInfo);
				this.SetCharmInfo(charmInfo);
			}
			this.ShowCharmInfo(true);
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x000B68A8 File Offset: 0x000B4AA8
		private void FillAbilityLayout(BattleCardInfo info)
		{
			if (info.master == null)
			{
				return;
			}
			for (int i = 0; i < this.layoutLayers.Length; i++)
			{
				this.layoutLayers[i].SafeActive(i == 0);
			}
			string titleText = I2L.axie_id.Replace("{id}", info.fighterId);
			CardVisualInfo battleCardVisualInfo = this.GetBattleCardVisualInfo(info);
			AxieClass axieClass = (info.fighterState != null) ? info.fighterState.Info.CharacterClass.AxieClass : AxieClass.None;
			AxieClass classSprite = (info.fighterState != null && info.fighterState.Info.FighterCode == "Chimera") ? axieClass : info.master.partClass;
			this.layoutLayers[0].SetDisable(false).SetClassSprite(classSprite).SetSprite(battleCardVisualInfo.spriteName).SetTitleText(titleText).SetNameText(battleCardVisualInfo.lName).SetEnergyText(info.energy).SetAttributes(info.attack, info.defense, info.healing).SetDescText(battleCardVisualInfo.lDesc).SetLevelText(info.stage).SetCardSkin(info.stage).SetAbilityLayout(info.master).SetPartIcon(info.master.partClass, info.master.partType, 4).SetAvatar(info.fighterState);
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x000B6A04 File Offset: 0x000B4C04
		public void SetCardInfo(CardInfo info, string axieType = null, int skin = -1)
		{
			this.battleCardInfo = null;
			this.cardInfo = info;
			CardMode cardMode = CardMode.AbilityNormal;
			for (int i = 0; i < this.layoutLayers.Length; i++)
			{
				this.layoutLayers[i].SafeActive(i == (int)cardMode);
			}
			CardVisualInfo visualInfo = info.GetVisualInfo(axieType, skin);
			this.layoutLayers[(int)cardMode].SetDisable(false).SetClassSprite(info.partClass).SetSprite(visualInfo.spriteName).SetTitleText(string.Empty).SetNameText(visualInfo.lName).SetEnergyText(info.energy).SetAttributes(info.attack, info.defense, info.healing).SetDescText(visualInfo.lDesc).SetLevelText(info.stage).SetCardSkin(info.stage).SetAbilityLayout(info).SetPartIcon(info.partClass, info.partType, 4).SetAvatar(null);
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x000B6AEC File Offset: 0x000B4CEC
		private void FillDummyLayout()
		{
			for (int i = 0; i < this.layoutLayers.Length; i++)
			{
				this.layoutLayers[i].SafeActive(i == 1);
			}
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x000B6B1D File Offset: 0x000B4D1D
		public void SetCharmInfo(CharmInfo info)
		{
			this.CharmInfo = info;
		}

		// Token: 0x06005F19 RID: 24345 RVA: 0x000B6B28 File Offset: 0x000B4D28
		private CardVisualInfo GetBattleCardVisualInfo(BattleCardInfo cardInfo)
		{
			FighterState fighterState = cardInfo.fighterState;
			bool? flag;
			if (fighterState == null)
			{
				flag = null;
			}
			else
			{
				FighterInfo info = fighterState.Info;
				if (info == null)
				{
					flag = null;
				}
				else
				{
					string id = info.Id;
					flag = ((id != null) ? new bool?(id.StartsWith("ronin")) : null);
				}
			}
			bool? flag2 = flag;
			string axieType = flag2.GetValueOrDefault() ? "ronin" : "starter";
			FighterState fighterState2 = cardInfo.fighterState;
			AxieBodyStructure axieBodyStructure;
			if (fighterState2 == null)
			{
				axieBodyStructure = null;
			}
			else
			{
				FighterInfo info2 = fighterState2.Info;
				axieBodyStructure = ((info2 != null) ? info2.BodyStructure : null);
			}
			AxieBodyStructure axieBodyStructure2 = axieBodyStructure;
			AxiePartStructure axiePartStructure;
			if (axieBodyStructure2 != null && axieBodyStructure2.parts != null && axieBodyStructure2.parts.TryGetValue((AxiePartType)cardInfo.master.partType, out axiePartStructure))
			{
				return cardInfo.master.GetVisualInfo(axieType, (axiePartStructure != null) ? axiePartStructure.skin : 0);
			}
			return cardInfo.master.GetVisualInfo(axieType, 0);
		}

		// Token: 0x06005F1A RID: 24346 RVA: 0x000B6C04 File Offset: 0x000B4E04
		public void BeginDrag(Vector2 toughPos)
		{
			base.StopAllCoroutines();
			if (Camera.main != null)
			{
				this.dragPos = Camera.main.ScreenToWorldPoint(toughPos);
				this.rootTransform.position = this.dragPos;
				if (!this.isDragging)
				{
					this.isDragging = true;
				}
			}
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x000B6C64 File Offset: 0x000B4E64
		public void CancelDrag(bool isForce = false)
		{
			this.isDragging = false;
			if (isForce)
			{
				base.StopAllCoroutines();
				this.rootTransform.anchoredPosition = Vector2.zero;
			}
			this.dragPos = this.rootTransform.anchoredPosition;
			float magnitude = this.dragPos.magnitude;
			this.moveSpeed = Mathf.Clamp(10f - magnitude / 100f, 4f, 10f);
			this.moveFactor = 1f;
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x000B6CDC File Offset: 0x000B4EDC
		public float AutoReturn()
		{
			base.StopAllCoroutines();
			this.isDragging = false;
			this.dragPos = this.rootTransform.anchoredPosition;
			float magnitude = this.dragPos.magnitude;
			this.moveSpeed = Mathf.Clamp(10f - magnitude / 100f, 4f, 10f);
			this.moveFactor = 1f;
			return this.moveFactor / this.moveSpeed;
		}

		// Token: 0x06005F1D RID: 24349 RVA: 0x000B6D4D File Offset: 0x000B4F4D
		public void DragTo(Vector2 toughPos)
		{
			if (Camera.main != null)
			{
				this.dragPos = Camera.main.ScreenToWorldPoint(toughPos);
				this.rootTransform.position = this.dragPos;
			}
		}

		// Token: 0x06005F1E RID: 24350 RVA: 0x000072EE File Offset: 0x000054EE
		[Button]
		public void Emphasize()
		{
		}

		// Token: 0x06005F1F RID: 24351 RVA: 0x000072EE File Offset: 0x000054EE
		[Button]
		private void LogCardInfo()
		{
		}

		// Token: 0x06005F20 RID: 24352 RVA: 0x000B6D8D File Offset: 0x000B4F8D
		public void ResetPosition()
		{
			this.rootTransform.anchoredPosition = Vector2.zero;
			this.dragPos = Vector2.zero;
		}

		// Token: 0x06005F21 RID: 24353 RVA: 0x000B6DAA File Offset: 0x000B4FAA
		private void OnEnable()
		{
			if (!this.zoomInitialized)
			{
				this.zoomOriginScale = base.transform.localScale;
				this.zoomInitialized = true;
			}
			this.expandTouch.SafeActive(this.enableHoverMoveUp);
		}

		// Token: 0x06005F22 RID: 24354 RVA: 0x000B6DDD File Offset: 0x000B4FDD
		private void OnDisable()
		{
			base.transform.DOKill(true);
			base.transform.localScale = this.zoomOriginScale;
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06005F23 RID: 24355 RVA: 0x000B6DFD File Offset: 0x000B4FFD
		// (set) Token: 0x06005F24 RID: 24356 RVA: 0x000B6E05 File Offset: 0x000B5005
		public UnityEvent<CommonCard> ZoomEvent { get; private set; } = new UnityEvent<CommonCard>();

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06005F25 RID: 24357 RVA: 0x000B6E0E File Offset: 0x000B500E
		// (set) Token: 0x06005F26 RID: 24358 RVA: 0x000B6E16 File Offset: 0x000B5016
		public UnityEvent<CommonCard> ZoomRevertEvent { get; private set; } = new UnityEvent<CommonCard>();

		// Token: 0x06005F27 RID: 24359 RVA: 0x000B6E1F File Offset: 0x000B501F
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform && this.zoomOnClick)
			{
				this.ZoomRevert();
			}
		}

		// Token: 0x06005F28 RID: 24360 RVA: 0x000B6E36 File Offset: 0x000B5036
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.Zoom();
		}

		// Token: 0x06005F29 RID: 24361 RVA: 0x000B6E3E File Offset: 0x000B503E
		public void OnPointerExit(PointerEventData eventData)
		{
			this.ZoomRevert();
		}

		// Token: 0x06005F2A RID: 24362 RVA: 0x000B6E46 File Offset: 0x000B5046
		public void OnPointerUp(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform && this.zoomOnClick)
			{
				this.Zoom();
			}
		}

		// Token: 0x06005F2B RID: 24363 RVA: 0x000B6E60 File Offset: 0x000B5060
		private void Zoom()
		{
			if (this.enableHoverZoom)
			{
				base.transform.DOKill(true);
				base.transform.localScale = this.zoomOriginScale;
				base.transform.DOBlendableScaleBy(this.zoomScale * this.Normalize(this.zoomOriginScale), this.zoomDuration);
			}
			if (this.enableHoverMoveUp)
			{
				this.rootTransform.DOKill(true);
				this.rootTransform.anchoredPosition = Vector2.zero;
				this.rootTransform.DOAnchorPosY(this.hoverMoveUp, this.zoomDuration, false).SetEase(Ease.InOutQuad);
			}
			this.ZoomEvent.Invoke(this);
		}

		// Token: 0x06005F2C RID: 24364 RVA: 0x000B6F0C File Offset: 0x000B510C
		private void ZoomRevert()
		{
			if (this.enableHoverZoom)
			{
				base.transform.DOKill(true);
				base.transform.DOBlendableScaleBy(-this.zoomScale * this.Normalize(this.zoomOriginScale), this.zoomDuration);
			}
			if (this.enableHoverMoveUp)
			{
				this.rootTransform.DOKill(true);
				this.rootTransform.DOAnchorPosY(0f, this.zoomDuration, false).SetEase(Ease.InOutQuad);
			}
			this.ZoomRevertEvent.Invoke(this);
		}

		// Token: 0x06005F2D RID: 24365 RVA: 0x000B6F97 File Offset: 0x000B5197
		private Vector3 Normalize(Vector3 vector3)
		{
			return new Vector3(Mathf.Abs(vector3.x) / vector3.x, Mathf.Abs(vector3.y) / vector3.y, Mathf.Abs(vector3.z) / vector3.z);
		}

		// Token: 0x04002027 RID: 8231
		[Header("Attribute VFX")]
		public CardAttributeVFXPresenter border;

		// Token: 0x04002028 RID: 8232
		private bool isHoverCard;

		// Token: 0x04002029 RID: 8233
		public bool castable = true;

		// Token: 0x0400202A RID: 8234
		public RectTransform rectTransform;

		// Token: 0x0400202B RID: 8235
		public RectTransform rootTransform;

		// Token: 0x0400202C RID: 8236
		public CanvasGroup canvasGroup;

		// Token: 0x0400202D RID: 8237
		[Header("Layers")]
		public CardLayout[] layoutLayers;

		// Token: 0x0400202E RID: 8238
		public GameObject outline;

		// Token: 0x0400202F RID: 8239
		public GameObject outlineMorph;

		// Token: 0x04002030 RID: 8240
		[Header("Backglow")]
		public Image backglow;

		// Token: 0x04002031 RID: 8241
		public Color backglowColor = new Color(0f, 0f, 0f, 0.5882353f);

		// Token: 0x04002032 RID: 8242
		[Header("Trail")]
		public GameObject trail;

		// Token: 0x04002033 RID: 8243
		[Header("Button")]
		public Action<CommonCard> OnClick;

		// Token: 0x04002034 RID: 8244
		public bool clickable;

		// Token: 0x04002035 RID: 8245
		public bool enableHoverZoom;

		// Token: 0x04002036 RID: 8246
		public bool enableHoverMoveUp;

		// Token: 0x04002037 RID: 8247
		public BattleCardInfo battleCardInfo;

		// Token: 0x04002038 RID: 8248
		public CardVisualState visualState;

		// Token: 0x04002039 RID: 8249
		[HideInInspector]
		public List<string> vfxAttributes;

		// Token: 0x0400203A RID: 8250
		public string indexNumber;

		// Token: 0x0400203B RID: 8251
		public CharmInfo CharmInfo;

		// Token: 0x0400203C RID: 8252
		private CardInfo _cardInfo;

		// Token: 0x0400203D RID: 8253
		private string _uniqueId;

		// Token: 0x0400203E RID: 8254
		private Tweener fadeTweener;

		// Token: 0x0400203F RID: 8255
		private bool isDragging;

		// Token: 0x04002040 RID: 8256
		private Vector2 dragPos;

		// Token: 0x04002041 RID: 8257
		private float moveFactor = -1f;

		// Token: 0x04002042 RID: 8258
		private float moveSpeed = 3f;

		// Token: 0x04002043 RID: 8259
		private Tweener moveTweener;

		// Token: 0x04002044 RID: 8260
		private Tweener rotateTweener;

		// Token: 0x04002045 RID: 8261
		private Tweener scaleTweener;

		// Token: 0x04002046 RID: 8262
		public float zoomDuration = 0.25f;

		// Token: 0x04002047 RID: 8263
		public float zoomScale = 0.05f;

		// Token: 0x04002048 RID: 8264
		public GameObject expandTouch;

		// Token: 0x04002049 RID: 8265
		private bool zoomInitialized;

		// Token: 0x0400204A RID: 8266
		private Vector3 zoomOriginScale = Vector3.one;

		// Token: 0x0400204B RID: 8267
		public bool zoomOnClick = true;

		// Token: 0x0400204C RID: 8268
		public float hoverMoveUp = 80f;
	}
}
