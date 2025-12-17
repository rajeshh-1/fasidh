using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200072F RID: 1839
	public class PlayerInput : MonoBehaviour
	{
		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06005840 RID: 22592 RVA: 0x0009B1F2 File Offset: 0x000993F2
		// (set) Token: 0x06005841 RID: 22593 RVA: 0x0009B1FA File Offset: 0x000993FA
		public bool pointerTargeting
		{
			get
			{
				return this.pting;
			}
			set
			{
				this.pting = value;
				this.PostCardBattleEvent(CardBattleEventID.PointerTargeting, value);
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06005842 RID: 22594 RVA: 0x0009B211 File Offset: 0x00099411
		private bool mobileMode
		{
			get
			{
				return UserSettings.MobileInput;
			}
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06005843 RID: 22595 RVA: 0x00099DBA File Offset: 0x00097FBA
		private bool quickSelectKeys
		{
			get
			{
				return UserSettings.QuickSelectKeys && BattleData.instance.liveMode == LiveMode.Live;
			}
		}

		// Token: 0x06005844 RID: 22596 RVA: 0x0009B218 File Offset: 0x00099418
		private void Awake()
		{
			this.RegisterCardBattleListener(CardBattleEventID.OnPickCardResponse, delegate(object param)
			{
				this.OnFinalPickCardEvent((PickCardResponseParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnPlayerInputError, delegate(object param)
			{
				this.ShowToastMessage(((ErrorMessage)param).errorMessage2L);
			});
			this.RegisterCardBattleListener(CardBattleEventID.BlockTouch, delegate(object param)
			{
				this.SetBusy(true);
			});
			this.RegisterCardBattleListener(CardBattleEventID.UnblockTouch, delegate(object param)
			{
				this.SetBusy(false);
			});
			this.rootCanvas = this.GetRootCanvas();
			this.graphicRaycaster = this.rootCanvas.GetComponent<GraphicRaycaster>();
		}

		// Token: 0x06005845 RID: 22597 RVA: 0x0009B294 File Offset: 0x00099494
		private void Update()
		{
			this.timeWaitBusy -= Time.deltaTime;
			if (this.refCards == null || this.refCards.Count == 0 || this.isBusy)
			{
				return;
			}
			this.UpdateInput();
			BattleStage stageAs = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
			IBattleGameInfo battleGameInfo = (stageAs != null) ? stageAs.battleInfo : null;
			bool flag = battleGameInfo != null && BattleType.isTutorial(battleGameInfo.battleType);
			if (this.quickSelectKeys && this.isInputing && !flag)
			{
				CardQuickSelectKeys.CheckNumberKeys(new Func<int, bool>(this.OnKeyNumber));
			}
			this.UpdateTargetCard();
		}

		// Token: 0x06005846 RID: 22598 RVA: 0x0009B32A File Offset: 0x0009952A
		public void BeginInputPhase(List<CommonCard> cards)
		{
			this.refCards = cards;
			this.isInputing = (BattleData.instance.liveMode == LiveMode.Live);
			this.isBusy = false;
			this.focusingCard = null;
		}

		// Token: 0x06005847 RID: 22599 RVA: 0x0009B354 File Offset: 0x00099554
		[Button]
		public void EndInputPhase()
		{
			this.isInputing = false;
			this.isBusy = false;
			this.OnTapUp(0, Vector2.zero);
		}

		// Token: 0x06005848 RID: 22600 RVA: 0x0009B370 File Offset: 0x00099570
		public void SetBusy(bool busy)
		{
			if (this.timeWaitBusy > 1E-45f)
			{
				return;
			}
			this.isBusy = busy;
			if (this.isBusy && this.focusingCard != null)
			{
				this.LostFocusCard(this.focusingCard);
				this.PostCardBattleEvent(CardBattleEventID.FocusingCard, TransitionCardParam.NewDismissCardParam());
				this.focusingCard = null;
			}
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x0009B3C7 File Offset: 0x000995C7
		public void SetEnergy(int newEnergy)
		{
			this.energy = newEnergy;
		}

		// Token: 0x0600584A RID: 22602 RVA: 0x0009B3D0 File Offset: 0x000995D0
		private void ShowToastMessage(string msg)
		{
			if (!string.IsNullOrEmpty(msg))
			{
				this.PostCardBattleEvent(CardBattleEventID.BattleNotification, msg);
			}
		}

		// Token: 0x0600584B RID: 22603 RVA: 0x0009B3E4 File Offset: 0x000995E4
		private void UpdateInput()
		{
			if (!this.graphicRaycaster.enabled)
			{
				return;
			}
			if (Application.isEditor || !Application.isMobilePlatform)
			{
				if (this.mobileMode)
				{
					if (Input.GetMouseButtonDown(0))
					{
						this.OnTapDown(0, Input.mousePosition);
						return;
					}
					if (Input.GetMouseButton(0))
					{
						this.OnTapMove(0, Input.mousePosition);
						return;
					}
					if (Input.GetMouseButtonUp(0))
					{
						this.OnTapUp(0, Input.mousePosition);
						return;
					}
					if (this.focusingCard != null)
					{
						this.LateReturnCard();
						return;
					}
				}
				else
				{
					if (Input.GetMouseButtonUp(0))
					{
						if (this.pointerTargeting)
						{
							this.pointerTargeting = false;
							if (!(this.draggingCard != null) || !(this.focusingCard != null) || !(this.draggingCard != this.focusingCard))
							{
								if (this.draggingCard != null)
								{
									CastCardCode castCardCode = this.ShouldCastCard(this.draggingCard);
									if (castCardCode == CastCardCode.Ok)
									{
										CommonCard commonCard = this.draggingCard;
										Vector3 position = commonCard.transform.position;
										this.submitingCardUniqueId = commonCard.uniqueId;
										this.isBusy = true;
										this.timeWaitBusy = 0f;
										this.PostCardBattleEvent(CardBattleEventID.OnPickCard, new PickCardParam(commonCard.battleCardInfo.fighterId, commonCard.battleCardInfo, position, 1f, 0f, 0.25f));
									}
									else
									{
										CommonCard commonCard2 = this.focusingCard;
										if (commonCard2 != null)
										{
											commonCard2.CancelDrag(true);
										}
										CommonCard commonCard3 = this.draggingCard;
										if (commonCard3 != null)
										{
											commonCard3.AutoReturn();
										}
										this.ShowToastMessage(this.CastCardMessage(castCardCode));
									}
								}
								Action<CommonCard> onEndSingleTarget = this.OnEndSingleTarget;
								if (onEndSingleTarget != null)
								{
									onEndSingleTarget(this.draggingCard);
								}
								this.draggingCard = null;
								this.focusingCard = null;
								return;
							}
							Action<CommonCard> onEndSingleTarget2 = this.OnEndSingleTarget;
							if (onEndSingleTarget2 != null)
							{
								onEndSingleTarget2(this.draggingCard);
							}
						}
						if (this.isInputing && this.focusingCard != null && !this.focusingCard.isDisableState)
						{
							if (this.focusingCard != null && this.focusingCard.battleCardInfo.isEnergyOk(this.energy))
							{
								this.PostCardBattleEvent(CardBattleEventID.FocusingCard, TransitionCardParam.NewHideCardParam(this.focusingCard));
								this.draggingCard = this.focusingCard;
								this.draggingCard.SetVisible(true);
							}
							else
							{
								this.ShowToastMessage(I2L.out_of_energy);
							}
						}
						this.OnTapUp(0, Input.mousePosition);
						return;
					}
					this.OnMove(Input.GetMouseButtonDown(0), Input.mousePosition);
					return;
				}
			}
			else if (Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				switch (touch.phase)
				{
				case TouchPhase.Began:
					this.OnTapDown(touch.fingerId, touch.position);
					return;
				case TouchPhase.Moved:
					this.OnTapMove(touch.fingerId, touch.position);
					return;
				case TouchPhase.Stationary:
					break;
				case TouchPhase.Ended:
				case TouchPhase.Canceled:
					this.OnTapUp(touch.fingerId, touch.position);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x0009B6E8 File Offset: 0x000998E8
		private void OnTapDown(int touchId, Vector2 toughPos)
		{
			CommonCard x = this.SelectCardAtToughPos(toughPos);
			if (this.isInputing)
			{
				if (x != null)
				{
					this.switchingCard = null;
					this.focusingCard = x;
					this.GainFocusCard(this.focusingCard);
					if (this.ShouldCastCard(this.focusingCard) == CastCardCode.NoTargetSelected)
					{
						this.pointerTargeting = true;
						Action<CommonCard> onBeginSingleTarget = this.OnBeginSingleTarget;
						if (onBeginSingleTarget == null)
						{
							return;
						}
						onBeginSingleTarget(this.draggingCard);
						return;
					}
				}
			}
			else if (x != null)
			{
				this.switchingCard = null;
				this.focusingCard = x;
				this.GainFocusCard(this.focusingCard);
			}
		}

		// Token: 0x0600584D RID: 22605 RVA: 0x0009B780 File Offset: 0x00099980
		private CommonCard SelectCardAtToughPos(Vector2 toughPos)
		{
			for (int i = this.refCards.Count - 1; i >= 0; i--)
			{
				if (this.refCards[i].canvasGroup.alpha >= 0.001f && RectTransformUtility.RectangleContainsScreenPoint(this.refCards[i].rectTransform, toughPos, Camera.main))
				{
					return this.refCards[i];
				}
			}
			return null;
		}

		// Token: 0x0600584E RID: 22606 RVA: 0x0009B7F0 File Offset: 0x000999F0
		private void OnTapUp(int touchId, Vector2 toughPos)
		{
			if (this.focusingCard != null)
			{
				this.LostFocusCard(this.focusingCard);
				if (this.isInputing && this.draggingCard && this.draggingCard.castable)
				{
					if (!this.draggingCard.battleCardInfo.isEnergyOk(this.energy))
					{
						this.focusingCard.CancelDrag(true);
						this.draggingCard.AutoReturn();
						this.draggingCard = null;
						this.ShowToastMessage(I2L.out_of_energy);
					}
					else
					{
						CastCardCode castCardCode = this.ShouldCastCard(this.draggingCard);
						if (castCardCode == CastCardCode.Ok)
						{
							CommonCard commonCard = this.draggingCard;
							Vector3 v = Camera.main.ScreenToWorldPoint(toughPos);
							this.submitingCardUniqueId = commonCard.uniqueId;
							this.isBusy = true;
							this.timeWaitBusy = 0f;
							this.PostCardBattleEvent(CardBattleEventID.OnPickCard, new PickCardParam(commonCard.battleCardInfo.fighterId, commonCard.battleCardInfo, v, 1f, 0f, 0.25f));
						}
						else if (this.mobileMode)
						{
							this.focusingCard.CancelDrag(true);
							this.draggingCard.AutoReturn();
							this.draggingCard = null;
							this.ShowToastMessage(this.CastCardMessage(castCardCode));
						}
						else if (castCardCode == CastCardCode.NoTargetSelected)
						{
							this.pointerTargeting = true;
							Action<CommonCard> onBeginSingleTarget = this.OnBeginSingleTarget;
							if (onBeginSingleTarget == null)
							{
								return;
							}
							onBeginSingleTarget(this.draggingCard);
							return;
						}
						else
						{
							this.focusingCard.CancelDrag(true);
							this.draggingCard.AutoReturn();
							this.draggingCard = null;
							this.ShowToastMessage(this.CastCardMessage(castCardCode));
						}
					}
				}
				else
				{
					this.focusingCard.CancelDrag(true);
					this.PostCardBattleEvent(CardBattleEventID.FocusingCard, TransitionCardParam.NewDismissCardParam());
				}
				Action<CommonCard> onEndSingleTarget = this.OnEndSingleTarget;
				if (onEndSingleTarget != null)
				{
					onEndSingleTarget(this.draggingCard);
				}
				this.draggingCard = null;
				this.focusingCard = null;
			}
		}

		// Token: 0x0600584F RID: 22607 RVA: 0x0009B9D4 File Offset: 0x00099BD4
		[Button]
		public void LateReturnCard()
		{
			if (this.focusingCard != null)
			{
				this.LostFocusCard(this.focusingCard);
				this.focusingCard.AutoReturn();
				this.PostCardBattleEvent(CardBattleEventID.FocusingCard, TransitionCardParam.NewDismissCardParam());
				this.draggingCard = null;
				this.focusingCard = null;
			}
		}

		// Token: 0x06005850 RID: 22608 RVA: 0x0009BA21 File Offset: 0x00099C21
		private void OnFinalPickCardEvent(PickCardResponseParam param)
		{
			if (!this.isBusy || param.cardUniqueId != this.submitingCardUniqueId)
			{
				return;
			}
			this.isBusy = false;
		}

		// Token: 0x06005851 RID: 22609 RVA: 0x0009BA48 File Offset: 0x00099C48
		public void GainFocusCard(CommonCard card)
		{
			card.SetAlphaFloat(1f);
			Vector3 position = card.transform.position;
			Vector3 position2 = card.transform.position;
			position2.y += this.rootCanvas.transform.localScale.x * GameDefines.CardFocusUp;
			card.SetVisible(false);
			float num = card.transform.localRotation.eulerAngles.z;
			if (num > 300f)
			{
				num -= 360f;
			}
			SmoothMovingCardParam param = TransitionCardParam.NewMovingCardParam(position, position2).Scale(1f, GameDefines.CardFocusScale).Rotate(num, 0f).SetCardInfo(card.battleCardInfo).SetCard(card).SetKeepShowing(true);
			this.PostCardBattleEvent(CardBattleEventID.FocusingCard, param);
			if (this.isInputing)
			{
				this.PostCardBattleEvent(CardBattleEventID.OnGainFocusCard, card.battleCardInfo.fighterId);
			}
		}

		// Token: 0x06005852 RID: 22610 RVA: 0x0009BB27 File Offset: 0x00099D27
		public void LostFocusCard(CommonCard card)
		{
			card.SetVisible(true);
			card.SetAlphaFloat(1f);
			if (this.isInputing)
			{
				this.PostCardBattleEvent(CardBattleEventID.OnLoseFocusCard, card.battleCardInfo.fighterId);
			}
		}

		// Token: 0x06005853 RID: 22611 RVA: 0x0009BB58 File Offset: 0x00099D58
		private void OnMove(bool isDown, Vector2 toughPos)
		{
			if (this.isBusy)
			{
				return;
			}
			CommonCard commonCard = this.SelectCardAtToughPos(toughPos);
			if (this.focusingCard == commonCard)
			{
				return;
			}
			if (this.focusingCard != null)
			{
				this.LostFocusCard(this.focusingCard);
				this.PostCardBattleEvent(CardBattleEventID.FocusingCard, TransitionCardParam.NewDismissCardParam());
				this.focusingCard = null;
			}
			if (!RectTransformUtility.RectangleContainsScreenPoint(this.cardHolder, toughPos, Camera.main))
			{
				return;
			}
			if (commonCard != null)
			{
				this.switchingCard = null;
				this.focusingCard = commonCard;
				this.GainFocusCard(this.focusingCard);
			}
		}

		// Token: 0x06005854 RID: 22612 RVA: 0x0009BBEC File Offset: 0x00099DEC
		private void OnTapMove(int touchId, Vector2 toughPos)
		{
			if (!this.isInputing && this.focusingCard == null)
			{
				return;
			}
			Vector2 vector;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(this.cardHolder, toughPos, Camera.main, out vector);
			float num = this.cardHolder.anchoredPosition.y + this.cardHolder.rect.yMax;
			if (vector.y < num)
			{
				if (this.draggingCard != null)
				{
					this.switchingCard = null;
					this.GainFocusCard(this.draggingCard);
					this.draggingCard.CancelDrag(false);
					this.draggingCard.SetVisible(false);
					this.draggingCard = null;
				}
				CommonCard commonCard = this.SelectCardAtToughPos(toughPos);
				if (commonCard != null)
				{
					if (this.focusingCard != null)
					{
						if (this.focusingCard == commonCard)
						{
							this.switchingCard = null;
							return;
						}
						if (this.switchingCard == commonCard && Time.unscaledTime - this.requestSwitchCardTime >= 0.05f)
						{
							this.switchingCard = null;
							this.LostFocusCard(this.focusingCard);
							this.GainFocusCard(commonCard);
						}
						else
						{
							if (this.switchingCard != commonCard)
							{
								this.switchingCard = commonCard;
								this.requestSwitchCardTime = Time.unscaledTime;
								return;
							}
							return;
						}
					}
					else
					{
						this.switchingCard = null;
						this.GainFocusCard(commonCard);
					}
					this.focusingCard = commonCard;
					return;
				}
			}
			else if (this.focusingCard != null && this.isInputing && !this.focusingCard.isDisableState)
			{
				if (this.draggingCard == null)
				{
					if (this.focusingCard != null && this.focusingCard.battleCardInfo.isEnergyOk(this.energy))
					{
						this.draggingCard = this.focusingCard;
						this.draggingCard.BeginDrag(toughPos);
						this.draggingCard.SetVisible(true);
						this.PostCardBattleEvent(CardBattleEventID.FocusingCard, TransitionCardParam.NewHideCardParam(this.focusingCard));
						return;
					}
					this.ShowToastMessage(I2L.out_of_energy);
					return;
				}
				else
				{
					if (this.singleTargeting)
					{
						this.draggingCard.SetAlphaFloat(1f);
						this.draggingCard.AutoReturn();
						return;
					}
					this.draggingCard.DragTo(toughPos);
				}
			}
		}

		// Token: 0x06005855 RID: 22613 RVA: 0x0009BE18 File Offset: 0x0009A018
		private bool OnKeyNumber(int number)
		{
			if (number == 0)
			{
				number = 10;
			}
			string numberStr = number.ToString();
			CommonCard commonCard = this.refCards.FirstOrDefault((CommonCard x) => x.indexNumber == numberStr);
			if (commonCard != null)
			{
				CommonCard commonCard2 = this.focusingCard;
				if (commonCard2 != null)
				{
					commonCard2.CancelDrag(true);
				}
				CommonCard commonCard3 = this.focusingCard;
				if (commonCard3 != null)
				{
					commonCard3.SetVisible(true);
				}
				CommonCard commonCard4 = this.draggingCard;
				if (commonCard4 != null)
				{
					commonCard4.AutoReturn();
				}
				this.focusingCard = null;
				this.draggingCard = null;
				this.pointerTargeting = false;
				this.focusingCard = commonCard;
				this.draggingCard = commonCard;
				this.GainFocusCard(commonCard);
				this.PostCardBattleEvent(CardBattleEventID.FocusingCard, TransitionCardParam.NewHideCardParam(this.focusingCard));
				Vector3 v = Camera.main.WorldToScreenPoint(commonCard.transform.position);
				this.OnTapUp(0, v);
				return true;
			}
			return false;
		}

		// Token: 0x06005856 RID: 22614 RVA: 0x0009BEFC File Offset: 0x0009A0FC
		private void UpdateTargetCard()
		{
			if (this.singleTargeting && this.draggingCard != null)
			{
				this.lastDragingCard = this.draggingCard;
			}
			if (this.draggingCard == null && this.lastDragingCard != null)
			{
				this.lastDragingCard = null;
			}
		}

		// Token: 0x06005857 RID: 22615 RVA: 0x0009BF50 File Offset: 0x0009A150
		private string CastCardMessage(CastCardCode code)
		{
			switch (code)
			{
			case CastCardCode.Ok:
				return string.Empty;
			case CastCardCode.NoTargetSelected:
				return I2L.cast_card_code_no_target_selected;
			case CastCardCode.NotAllowTarget:
				return I2L.cast_card_code_not_allow_target;
			case CastCardCode.NoCardHint:
				return I2L.cast_card_code_no_card_hint;
			case CastCardCode.DisabledCard:
				return I2L.cast_card_code_disabled_card;
			case CastCardCode.DisabledFighter:
				return I2L.cast_card_code_disabled_fighter;
			case CastCardCode.DisabledAttach:
				return I2L.cast_card_code_disabled_attach;
			case CastCardCode.DisabledSkill:
				return I2L.cast_card_code_disabled_skill;
			case CastCardCode.DisabledShield:
				return I2L.cast_card_code_disabled_shield;
			case CastCardCode.DisabledPower:
				return I2L.cast_card_code_disabled_power;
			}
			return string.Empty;
		}

		// Token: 0x040019F8 RID: 6648
		public RectTransform cardHolder;

		// Token: 0x040019F9 RID: 6649
		public List<CommonCard> refCards;

		// Token: 0x040019FA RID: 6650
		public CommonCard focusingCard;

		// Token: 0x040019FB RID: 6651
		public CommonCard draggingCard;

		// Token: 0x040019FC RID: 6652
		public bool singleTargeting;

		// Token: 0x040019FD RID: 6653
		private int energy;

		// Token: 0x040019FE RID: 6654
		private GraphicRaycaster graphicRaycaster;

		// Token: 0x040019FF RID: 6655
		private bool isBusy;

		// Token: 0x04001A00 RID: 6656
		private bool isInputing;

		// Token: 0x04001A01 RID: 6657
		private CommonCard lastDragingCard;

		// Token: 0x04001A02 RID: 6658
		public Action<CommonCard> OnBeginSingleTarget;

		// Token: 0x04001A03 RID: 6659
		public Action<CommonCard> OnEndSingleTarget;

		// Token: 0x04001A04 RID: 6660
		private bool pting;

		// Token: 0x04001A05 RID: 6661
		private float requestSwitchCardTime;

		// Token: 0x04001A06 RID: 6662
		private Canvas rootCanvas;

		// Token: 0x04001A07 RID: 6663
		public Func<CommonCard, CastCardCode> ShouldCastCard = (CommonCard _) => CastCardCode.Ok;

		// Token: 0x04001A08 RID: 6664
		private string submitingCardUniqueId;

		// Token: 0x04001A09 RID: 6665
		private CommonCard switchingCard;

		// Token: 0x04001A0A RID: 6666
		private float timeWaitBusy;
	}
}
