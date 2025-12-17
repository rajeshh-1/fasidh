using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200084A RID: 2122
	public class InGameSelectCardsPopup : BaseUIView
	{
		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06005D63 RID: 23907 RVA: 0x00099DBA File Offset: 0x00097FBA
		private bool quickSelectKeys
		{
			get
			{
				return UserSettings.QuickSelectKeys && BattleData.instance.liveMode == LiveMode.Live;
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06005D64 RID: 23908 RVA: 0x000B0D4F File Offset: 0x000AEF4F
		// (set) Token: 0x06005D65 RID: 23909 RVA: 0x000B0D5C File Offset: 0x000AEF5C
		public bool submittable
		{
			get
			{
				return this.buttonSubmit.interactable;
			}
			set
			{
				this.buttonSubmit.interactable = value;
			}
		}

		// Token: 0x06005D66 RID: 23910 RVA: 0x000B0D6C File Offset: 0x000AEF6C
		private void Update()
		{
			if (this.quickSelectKeys)
			{
				CardQuickSelectKeys.CheckNumberKeys(new Func<int, bool>(this.OnKeyNumber));
			}
			if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && this.buttonSubmit.interactable)
			{
				this.OnSubmit();
			}
		}

		// Token: 0x06005D67 RID: 23911 RVA: 0x000B0DBC File Offset: 0x000AEFBC
		protected override void OnBeforeShow(object initData)
		{
			this.selectedCards.Clear();
			this.viewData = (initData as InGameSelectCardsPopup.ViewData);
			if (this.viewData == null)
			{
				this.Hide();
			}
			else
			{
				this.buttonSubmit.SafeActive(this.viewData.needSubmit);
				this.buttonCancel.SafeInteractable(this.viewData.cancelable);
				this.FillCards(this.viewData.cardInfos);
			}
			this.UpdateButtons();
			this.UpdateTexts();
			this.RegisterCardBattleListener(CardBattleEventID.OnShowingGameOver, new Action<object>(this.OnGameOver));
		}

		// Token: 0x06005D68 RID: 23912 RVA: 0x000B0E50 File Offset: 0x000AF050
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			foreach (CommonCard commonCard in this.poolCards)
			{
				commonCard.clickable = false;
				commonCard.OnClick = null;
				commonCard.SetSelected(false);
			}
			this.RemoveCardBattleListener(CardBattleEventID.OnShowingGameOver, new Action<object>(this.OnGameOver));
		}

		// Token: 0x06005D69 RID: 23913 RVA: 0x000B0ECC File Offset: 0x000AF0CC
		private void FillCards(List<BattleCardInfo> cardInfos)
		{
			GridLayoutGroup component = this.parentCards.GetComponent<GridLayoutGroup>();
			for (int i = 0; i < cardInfos.Count; i++)
			{
				BattleCardInfo battleCardInfo = cardInfos[i];
				if (this.poolCards.Count <= i)
				{
					CommonCard commonCard = CardFactory.NewNormalCard(battleCardInfo, this.parentCards);
					commonCard.enableHoverZoom = true;
					commonCard.gameObject.AddComponent<CursorSource>();
					this.poolCards.Add(commonCard);
					TooltipSource tooltipSource = commonCard.gameObject.AddComponent<TooltipSource>();
					tooltipSource.type = TooltipType.Card;
					tooltipSource.width = 350f;
					tooltipSource.cardScale = 1.2f;
					tooltipSource.side = TooltipSide.Auto;
				}
				else
				{
					this.poolCards[i].Reset();
					this.poolCards[i].SetBattleCardInfo(battleCardInfo);
				}
				this.poolCards[i].ResizeByHeight(component.cellSize.y);
				this.poolCards[i].SetSelected(false);
				this.poolCards[i].OnClick = new Action<CommonCard>(this.OnClickCard);
				this.poolCards[i].clickable = true;
			}
			int num = 1;
			for (int j = 0; j < this.poolCards.Count; j++)
			{
				this.poolCards[j].gameObject.SetActive(j < cardInfos.Count);
				if (this.poolCards[j].gameObject.activeSelf)
				{
					this.poolCards[j].SetIndexNumber(this.quickSelectKeys ? num.ToString() : null);
					num++;
				}
			}
		}

		// Token: 0x06005D6A RID: 23914 RVA: 0x000B1074 File Offset: 0x000AF274
		private void OnClickCard(CommonCard commonCard)
		{
			if (this.selectedCards.Contains(commonCard))
			{
				List<CommonCard> list = new List<CommonCard>(this.selectedCards);
				list.Remove(commonCard);
				if (this.viewData.check(list))
				{
					this.selectedCards.Remove(commonCard);
					commonCard.SetSelected(false);
				}
			}
			else if (this.selectedCards.Count < this.viewData.maxNumber)
			{
				List<CommonCard> list2 = new List<CommonCard>(this.selectedCards)
				{
					commonCard
				};
				if (this.viewData.check(list2))
				{
					this.selectedCards.Add(commonCard);
					commonCard.SetSelected(true);
				}
			}
			else if (this.selectedCards.Count == this.viewData.maxNumber)
			{
				List<CommonCard> list3 = new List<CommonCard>(this.selectedCards);
				if (list3.Count > 0)
				{
					list3.RemoveAt(0);
				}
				list3.Add(commonCard);
				if (this.viewData.check(list3))
				{
					if (this.selectedCards.Count > 0)
					{
						CommonCard commonCard2 = this.selectedCards[0];
						this.selectedCards.RemoveAt(0);
						commonCard2.SetSelected(false);
					}
					this.selectedCards.Add(commonCard);
					commonCard.SetSelected(true);
				}
			}
			this.UpdateButtons();
			this.UpdateTexts();
		}

		// Token: 0x06005D6B RID: 23915 RVA: 0x000B11B8 File Offset: 0x000AF3B8
		private void UpdateTexts()
		{
			string text = this.viewData.title;
			text = text.Replace("{available}", (this.viewData.maxNumber - this.selectedCards.Count).ToString());
			text = text.Replace("{total}", this.viewData.maxNumber.ToString());
			text = text.Replace("{selected}", this.selectedCards.Count.ToString());
			text = text.Replace("{min}", this.viewData.minNumber.ToString());
			text = text.Replace("{max}", this.viewData.maxNumber.ToString());
			this.title.SafeText(text);
			string text2 = this.viewData.description;
			text2 = text2.Replace("{available}", (this.viewData.maxNumber - this.selectedCards.Count).ToString());
			text2 = text2.Replace("{total}", this.viewData.maxNumber.ToString());
			text2 = text2.Replace("{selected}", this.selectedCards.Count.ToString());
			text2 = text2.Replace("{min}", this.viewData.minNumber.ToString());
			text2 = text2.Replace("{max}", this.viewData.maxNumber.ToString());
			this.description.SafeText(text2);
		}

		// Token: 0x06005D6C RID: 23916 RVA: 0x000B1331 File Offset: 0x000AF531
		private void UpdateButtons()
		{
			this.submittable = (this.selectedCards.Count >= this.viewData.minNumber && this.selectedCards.Count <= this.viewData.maxNumber);
		}

		// Token: 0x06005D6D RID: 23917 RVA: 0x000B1370 File Offset: 0x000AF570
		public void OnSubmit()
		{
			this.Hide();
			if (this.selectedCards.Count > 0)
			{
				List<uint> obj = (from x in this.selectedCards
				select uint.Parse(x.uniqueId)).ToList<uint>();
				Action<List<uint>> onSubmit = this.viewData.onSubmit;
				if (onSubmit == null)
				{
					return;
				}
				onSubmit(obj);
				return;
			}
			else
			{
				Action<List<uint>> onSubmit2 = this.viewData.onSubmit;
				if (onSubmit2 == null)
				{
					return;
				}
				onSubmit2(new List<uint>());
				return;
			}
		}

		// Token: 0x06005D6E RID: 23918 RVA: 0x000B13F4 File Offset: 0x000AF5F4
		private bool OnKeyNumber(int number)
		{
			if (number == 0)
			{
				number = 10;
			}
			string numberStr = number.ToString();
			CommonCard commonCard = this.poolCards.FirstOrDefault((CommonCard x) => x.gameObject.activeSelf && x.indexNumber == numberStr);
			if (commonCard != null)
			{
				this.OnClickCard(commonCard);
				return true;
			}
			return false;
		}

		// Token: 0x06005D6F RID: 23919 RVA: 0x000B1446 File Offset: 0x000AF646
		public void OnBackClick()
		{
			Action onCancel = this.viewData.onCancel;
			if (onCancel != null)
			{
				onCancel();
			}
			this.Hide();
		}

		// Token: 0x06005D70 RID: 23920 RVA: 0x000B1464 File Offset: 0x000AF664
		private void OnGameOver(object obj)
		{
			this.OnBackClick();
		}

		// Token: 0x04001E63 RID: 7779
		public TextMeshProUGUI title;

		// Token: 0x04001E64 RID: 7780
		public TextMeshProUGUI description;

		// Token: 0x04001E65 RID: 7781
		public Transform parentCards;

		// Token: 0x04001E66 RID: 7782
		public Button buttonSubmit;

		// Token: 0x04001E67 RID: 7783
		public Button buttonCancel;

		// Token: 0x04001E68 RID: 7784
		private readonly List<CommonCard> poolCards = new List<CommonCard>();

		// Token: 0x04001E69 RID: 7785
		private readonly List<CommonCard> selectedCards = new List<CommonCard>();

		// Token: 0x04001E6A RID: 7786
		private InGameSelectCardsPopup.ViewData viewData;

		// Token: 0x0200084B RID: 2123
		public enum PopupType
		{
			// Token: 0x04001E6C RID: 7788
			None,
			// Token: 0x04001E6D RID: 7789
			Keep
		}

		// Token: 0x0200084C RID: 2124
		public class ViewData
		{
			// Token: 0x06005D72 RID: 23922 RVA: 0x000B148A File Offset: 0x000AF68A
			public bool check(List<CommonCard> list)
			{
				return this.checker((from x in list
				select x.battleCardInfo).ToList<BattleCardInfo>());
			}

			// Token: 0x04001E6E RID: 7790
			public List<BattleCardInfo> cardInfos = new List<BattleCardInfo>();

			// Token: 0x04001E6F RID: 7791
			public string description;

			// Token: 0x04001E70 RID: 7792
			public int maxNumber;

			// Token: 0x04001E71 RID: 7793
			public int minNumber;

			// Token: 0x04001E72 RID: 7794
			public bool needSubmit;

			// Token: 0x04001E73 RID: 7795
			public bool cancelable;

			// Token: 0x04001E74 RID: 7796
			public Action onCancel;

			// Token: 0x04001E75 RID: 7797
			public InGameSelectCardsPopup.PopupType type;

			// Token: 0x04001E76 RID: 7798
			public Action<List<uint>> onSubmit;

			// Token: 0x04001E77 RID: 7799
			public Func<List<BattleCardInfo>, bool> checker = (List<BattleCardInfo> _) => true;

			// Token: 0x04001E78 RID: 7800
			public string title;
		}
	}
}
