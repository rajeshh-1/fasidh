using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Sandbox;
using AxieCore.Singleton;
using EasyButtons;
using Origin.State;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000842 RID: 2114
	public class InGamePlayerCardsPopup : BaseUIView
	{
		// Token: 0x06005D39 RID: 23865 RVA: 0x000B005A File Offset: 0x000AE25A
		private void OnEnable()
		{
			base.StartCoroutine(this.ScrollToTop());
		}

		// Token: 0x06005D3A RID: 23866 RVA: 0x000B006C File Offset: 0x000AE26C
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as InGamePlayerCardsPopup.ViewData);
			if (this.viewData == null)
			{
				this.OnBackClick();
				return;
			}
			this.InitSandbox();
			int pileType = (int)this.viewData.pileType;
			if (this.yourSprites.Count > pileType && this.opponentSprites.Count > pileType && pileType >= 0)
			{
				this.icon.sprite = (this.viewData.isYour ? this.yourSprites[pileType] : this.opponentSprites[pileType]);
			}
			this.title.text = this.viewData.GetTitle();
			this.textEmpty.gameObject.SetActive(this.viewData.cards.Count <= 0);
			this.OnFillData(this.viewData.cards);
		}

		// Token: 0x06005D3B RID: 23867 RVA: 0x000B0148 File Offset: 0x000AE348
		private void OnFillData(List<CardState> cards)
		{
			GridLayoutGroup component = this.cardScrollRect.content.GetComponent<GridLayoutGroup>();
			for (int i = 0; i < cards.Count; i++)
			{
				BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(cards[i].uniqueId.ToString() ?? "");
				if (battleCardInfo != null)
				{
					battleCardInfo.SetCard(cards[i]);
					if (this.poolCards.Count <= i)
					{
						CommonCard commonCard = CardFactory.NewNormalCard(battleCardInfo, this.cardScrollRect.content);
						commonCard.enableHoverZoom = true;
						this.poolCards.Add(commonCard);
						this.poolCards[i].ResizeByHeight(component.cellSize.y);
						TooltipSource tooltipSource = commonCard.gameObject.AddComponent<TooltipSource>();
						tooltipSource.type = TooltipType.Card;
						tooltipSource.side = TooltipSide.Auto;
						tooltipSource.width = 350f;
						tooltipSource.cardScale = 1.2f;
					}
					else
					{
						this.poolCards[i].Reset();
						this.poolCards[i].SetBattleCardInfo(battleCardInfo);
						this.poolCards[i].ResizeByHeight(component.cellSize.y);
					}
					this.InitSandboxCard(this.poolCards[i]);
				}
			}
			for (int j = 0; j < this.poolCards.Count; j++)
			{
				this.poolCards[j].gameObject.SetActive(j < cards.Count);
			}
		}

		// Token: 0x06005D3C RID: 23868 RVA: 0x000B02C8 File Offset: 0x000AE4C8
		private IEnumerator ScrollToTop()
		{
			if (this.cardScrollRect.verticalScrollbar != null)
			{
				yield return null;
				this.cardScrollRect.verticalScrollbar.value = 1f;
				yield return new WaitForSeconds(0.2f);
				this.cardScrollRect.verticalScrollbar.value = 1f;
			}
			yield break;
		}

		// Token: 0x06005D3D RID: 23869 RVA: 0x000B02D7 File Offset: 0x000AE4D7
		public void OnBackClick()
		{
			System.Action onHide = this.viewData.onHide;
			if (onHide != null)
			{
				onHide();
			}
			this.Hide();
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06005D3E RID: 23870 RVA: 0x000B02F5 File Offset: 0x000AE4F5
		private bool clickable
		{
			get
			{
				return this.viewData.isYour && SandboxDefine.isOn();
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06005D3F RID: 23871 RVA: 0x000B0310 File Offset: 0x000AE510
		private bool sortable
		{
			get
			{
				return this.clickable && this.viewData.pileType == PileType.Draw;
			}
		}

		// Token: 0x06005D40 RID: 23872 RVA: 0x000B032C File Offset: 0x000AE52C
		private void InitSandbox()
		{
			this.buttonSubmitSandbox.SafeActive(this.sortable);
			this.buttonClearSandbox.SafeActive(this.sortable);
			this.buttonMoveSandbox.SafeActive(this.clickable);
			this.dropdownPileType.SafeActive(this.clickable);
			this.OnClearSandbox();
		}

		// Token: 0x06005D41 RID: 23873 RVA: 0x000B0383 File Offset: 0x000AE583
		private void InitSandboxCard(CommonCard card)
		{
			card.clickable = this.clickable;
			card.SetSelected(false);
			card.SetIndexNumber(null);
			if (this.clickable)
			{
				card.OnClick = new Action<CommonCard>(this.OnClickCard);
				return;
			}
			card.OnClick = null;
		}

		// Token: 0x06005D42 RID: 23874 RVA: 0x000B03C4 File Offset: 0x000AE5C4
		private void OnClickCard(CommonCard card)
		{
			if (this.selectedCards.Contains(card))
			{
				this.selectedCards.Remove(card);
				card.SetSelected(false);
				card.SetIndexNumber(null);
			}
			else
			{
				this.selectedCards.Add(card);
				card.SetSelected(true);
			}
			for (int i = 0; i < this.selectedCards.Count; i++)
			{
				this.selectedCards[i].SetIndexNumber((i + 1).ToString());
			}
		}

		// Token: 0x06005D43 RID: 23875 RVA: 0x000B0444 File Offset: 0x000AE644
		[Button]
		public void OnClearSandbox()
		{
			foreach (CommonCard commonCard in this.selectedCards)
			{
				commonCard.SetSelected(false);
				commonCard.SetIndexNumber(null);
			}
			this.selectedCards.Clear();
		}

		// Token: 0x06005D44 RID: 23876 RVA: 0x000B04A8 File Offset: 0x000AE6A8
		[Button]
		public void OnSubmitSandbox()
		{
			if (this.selectedCards.Count == 0)
			{
				return;
			}
			BattleController battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
			List<uint> list = (from x in this.selectedCards
			select x.battleCardInfo.cardState.Info.Id).ToList<uint>();
			foreach (CommonCard commonCard in (from x in this.poolCards
			where x.gameObject.activeSelf
			select x).ToList<CommonCard>())
			{
				if (!list.Contains(commonCard.battleCardInfo.cardState.Info.Id))
				{
					list.Add(commonCard.battleCardInfo.cardState.Info.Id);
				}
			}
			UpdateBattleState state = new UpdateBattleState
			{
				draw_orders = list
			};
			battleController.connection.Request(RequestJsons.UpdateBattleState(state));
			UnitySingleton<UIManager>.instance.ShowLoading("sort-cards", -1f, null);
			Runner.RunAfterSeconds(1f, delegate
			{
				this.OnBeforeShow(this.viewData);
				UnitySingleton<UIManager>.instance.HideLoading("sort-cards");
			}, null);
		}

		// Token: 0x06005D45 RID: 23877 RVA: 0x000B05E8 File Offset: 0x000AE7E8
		public void OnMoveSandbox()
		{
			if (this.selectedCards.Count == 0)
			{
				return;
			}
			BattleController battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
			List<CardState> list = (from x in this.selectedCards
			select x.battleCardInfo.cardState).ToList<CardState>();
			string text = this.dropdownPileType.options[this.dropdownPileType.value].text;
			PileType pileType = (PileType)Enum.Parse(typeof(PileType), text);
			InGamePlayerCardsPopup.<>c__DisplayClass28_0 CS$<>8__locals1;
			CS$<>8__locals1.data = new UpdateBattleState();
			foreach (CardState cardState in list)
			{
				switch (pileType)
				{
				case PileType.Draw:
				{
					PlayerSecret playerSecret2;
					PlayerSecret playerSecret = playerSecret2 = InGamePlayerCardsPopup.<OnMoveSandbox>g__getPlayerSecret|28_2(cardState, ref CS$<>8__locals1);
					if (playerSecret2.draw_pile == null)
					{
						playerSecret2.draw_pile = new List<uint>();
					}
					playerSecret.draw_pile.Add(cardState.Info.Id);
					continue;
				}
				case PileType.Discard:
				{
					PlayerSecret playerSecret2;
					PlayerSecret playerSecret3 = playerSecret2 = InGamePlayerCardsPopup.<OnMoveSandbox>g__getPlayerSecret|28_2(cardState, ref CS$<>8__locals1);
					if (playerSecret2.discard_pile == null)
					{
						playerSecret2.discard_pile = new List<uint>();
					}
					playerSecret3.discard_pile.Add(cardState.Info.Id);
					continue;
				}
				case PileType.Banish:
				{
					PlayerSecret playerSecret2;
					PlayerSecret playerSecret4 = playerSecret2 = InGamePlayerCardsPopup.<OnMoveSandbox>g__getPlayerSecret|28_2(cardState, ref CS$<>8__locals1);
					if (playerSecret2.banish_pile == null)
					{
						playerSecret2.banish_pile = new List<uint>();
					}
					playerSecret4.banish_pile.Add(cardState.Info.Id);
					continue;
				}
				case PileType.Hand:
				{
					if (cardState.FighterIndex.IsSome)
					{
						FighterSecret fighterSecret2;
						FighterSecret fighterSecret = fighterSecret2 = InGamePlayerCardsPopup.<OnMoveSandbox>g__getFighterSecret|28_1(cardState, ref CS$<>8__locals1);
						if (fighterSecret2.cards_in_hand == null)
						{
							fighterSecret2.cards_in_hand = new List<uint>();
						}
						fighterSecret.cards_in_hand.Add(cardState.Info.Id);
						continue;
					}
					PlayerSecret playerSecret2;
					PlayerSecret playerSecret5 = playerSecret2 = InGamePlayerCardsPopup.<OnMoveSandbox>g__getPlayerSecret|28_2(cardState, ref CS$<>8__locals1);
					if (playerSecret2.cards_in_hand == null)
					{
						playerSecret2.cards_in_hand = new List<uint>();
					}
					playerSecret5.cards_in_hand.Add(cardState.Info.Id);
					continue;
				}
				case PileType.Removal:
				{
					PlayerSecret playerSecret2;
					PlayerSecret playerSecret6 = playerSecret2 = InGamePlayerCardsPopup.<OnMoveSandbox>g__getPlayerSecret|28_2(cardState, ref CS$<>8__locals1);
					if (playerSecret2.removal_pile == null)
					{
						playerSecret2.removal_pile = new List<uint>();
					}
					playerSecret6.removal_pile.Add(cardState.Info.Id);
					continue;
				}
				}
				Debug.LogError(string.Format("No {0} pile found", pileType));
			}
			battleController.connection.Request(RequestJsons.UpdateBattleState(CS$<>8__locals1.data));
			this.Hide();
		}

		// Token: 0x06005D48 RID: 23880 RVA: 0x000B08E0 File Offset: 0x000AEAE0
		[CompilerGenerated]
		internal static FighterSecret <OnMoveSandbox>g__getFighterSecret|28_1(CardState card, ref InGamePlayerCardsPopup.<>c__DisplayClass28_0 A_1)
		{
			PlayerSecret playerSecret = InGamePlayerCardsPopup.<OnMoveSandbox>g__getPlayerSecret|28_2(card, ref A_1);
			PlayerSecret playerSecret2 = playerSecret;
			if (playerSecret2.fighter_secrets == null)
			{
				playerSecret2.fighter_secrets = new List<FighterSecret>();
			}
			FighterSecret fighterSecret = playerSecret.fighter_secrets.FirstOrDefault(delegate(FighterSecret x)
			{
				uint? fighter_index = x.fighter_index;
				uint valueOrDefault = card.FighterIndex.ValueOrDefault;
				return fighter_index.GetValueOrDefault() == valueOrDefault & fighter_index != null;
			});
			if (fighterSecret == null)
			{
				fighterSecret = new FighterSecret
				{
					fighter_index = new uint?(card.FighterIndex.ValueOrDefault)
				};
				playerSecret.fighter_secrets.Add(fighterSecret);
			}
			return fighterSecret;
		}

		// Token: 0x06005D49 RID: 23881 RVA: 0x000B0968 File Offset: 0x000AEB68
		[CompilerGenerated]
		internal static PlayerSecret <OnMoveSandbox>g__getPlayerSecret|28_2(CardState card, ref InGamePlayerCardsPopup.<>c__DisplayClass28_0 A_1)
		{
			UpdateBattleState data = A_1.data;
			if (data.player_secrets == null)
			{
				data.player_secrets = new List<PlayerSecret>
				{
					new PlayerSecret
					{
						player_index = new int?(0)
					},
					new PlayerSecret
					{
						player_index = new int?(1)
					}
				};
			}
			return A_1.data.player_secrets[(int)card.PlayerIndex];
		}

		// Token: 0x04001E45 RID: 7749
		[SerializeField]
		private Image icon;

		// Token: 0x04001E46 RID: 7750
		[SerializeField]
		private TextMeshProUGUI title;

		// Token: 0x04001E47 RID: 7751
		[SerializeField]
		private TextMeshProUGUI textEmpty;

		// Token: 0x04001E48 RID: 7752
		[SerializeField]
		private ScrollRect cardScrollRect;

		// Token: 0x04001E49 RID: 7753
		[SerializeField]
		private List<Sprite> yourSprites = new List<Sprite>();

		// Token: 0x04001E4A RID: 7754
		[SerializeField]
		private List<Sprite> opponentSprites = new List<Sprite>();

		// Token: 0x04001E4B RID: 7755
		private readonly List<CommonCard> poolCards = new List<CommonCard>();

		// Token: 0x04001E4C RID: 7756
		private InGamePlayerCardsPopup.ViewData viewData;

		// Token: 0x04001E4D RID: 7757
		public Button buttonSubmitSandbox;

		// Token: 0x04001E4E RID: 7758
		public Button buttonClearSandbox;

		// Token: 0x04001E4F RID: 7759
		public Button buttonMoveSandbox;

		// Token: 0x04001E50 RID: 7760
		public TMP_Dropdown dropdownPileType;

		// Token: 0x04001E51 RID: 7761
		private readonly List<CommonCard> selectedCards = new List<CommonCard>();

		// Token: 0x02000843 RID: 2115
		public class ViewData
		{
			// Token: 0x1700108E RID: 4238
			// (get) Token: 0x06005D4A RID: 23882 RVA: 0x000B09D4 File Offset: 0x000AEBD4
			public List<CardState> cards
			{
				get
				{
					List<CardState> list = new List<CardState>();
					int index = this.isYour ? this.battleState.myIndex : (1 - this.battleState.myIndex);
					PlayerState playerState = this.battleState.Players[index];
					switch (this.pileType)
					{
					case PileType.Draw:
						list = playerState.GetDrawPile();
						break;
					case PileType.Discard:
						list = playerState.GetDiscardPile();
						break;
					case PileType.Banish:
						list = playerState.GetBanishPile();
						break;
					case PileType.Hand:
						list = playerState.GetCardsInHand();
						break;
					}
					list.Reverse();
					return list;
				}
			}

			// Token: 0x06005D4B RID: 23883 RVA: 0x000B0A64 File Offset: 0x000AEC64
			public string GetTitle()
			{
				return (this.isYour ? I2L.your_pile : I2L.opponent_pile).Replace("{type}", I2L.SafeGet("PileType".ToLower() + "_" + this.pileType.ToString().ToLower(), null, null));
			}

			// Token: 0x04001E52 RID: 7762
			public BattleState battleState;

			// Token: 0x04001E53 RID: 7763
			public bool isYour;

			// Token: 0x04001E54 RID: 7764
			public System.Action onHide;

			// Token: 0x04001E55 RID: 7765
			public PileType pileType;
		}
	}
}
