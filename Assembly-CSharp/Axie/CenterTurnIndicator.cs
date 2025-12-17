using System;
using System.Collections.Generic;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200078F RID: 1935
	public class CenterTurnIndicator : ITurnIndicator
	{
		// Token: 0x06005A78 RID: 23160 RVA: 0x000A435A File Offset: 0x000A255A
		private void Awake()
		{
			if (this.animator == null)
			{
				this.animator = base.GetComponent<Animator>();
			}
			this.objBonus = this.objBonusEnergy.transform.parent.gameObject;
		}

		// Token: 0x06005A79 RID: 23161 RVA: 0x000A4391 File Offset: 0x000A2591
		public override void Reverse()
		{
			this.paperSprites.Reverse();
		}

		// Token: 0x06005A7A RID: 23162 RVA: 0x000A43A0 File Offset: 0x000A25A0
		[Button]
		public override void SetCurrentTurn(uint playerIndex, bool yourTurn, Action onComplete = null)
		{
			if ((ulong)playerIndex < (ulong)((long)this.paperSprites.Count))
			{
				this.paper.sprite = this.paperSprites[(int)playerIndex];
			}
			this.turnText.SetText(yourTurn ? I2L.your_turn : I2L.enemy_turn, true);
			this.SetBonusTurn(playerIndex);
			base.gameObject.SetActive(true);
			this.animator.SetTrigger(yourTurn ? "blue" : "red");
			this.RunAfterSeconds(0.9f, onComplete);
		}

		// Token: 0x06005A7B RID: 23163 RVA: 0x000A442C File Offset: 0x000A262C
		private void SetBonusTurn(uint playerIndex)
		{
			if (this.dictCompareEnergy.Count == 0)
			{
				this.objBonusEnergy.SafeActive(false);
			}
			else
			{
				int num = 0;
				if (this.dictCompareEnergy.ContainsKey(playerIndex))
				{
					CenterTurnIndicator.CompareValue compareValue = this.dictCompareEnergy[playerIndex];
					num = compareValue.newValue - compareValue.oldValue;
					if (num > 0)
					{
						compareValue.oldValue = compareValue.newValue;
						this.txtBonusEnergy.SafeText(num);
					}
				}
				this.objBonusEnergy.SafeActive(num > 0);
			}
			if (this.dictCompareCard.Count == 0)
			{
				this.objExtraCard.SafeActive(false);
			}
			else
			{
				int num2 = 0;
				if (this.dictCompareCard.ContainsKey(playerIndex))
				{
					CenterTurnIndicator.CompareValue compareValue2 = this.dictCompareCard[playerIndex];
					num2 = compareValue2.newValue - compareValue2.oldValue;
					if (num2 > 0)
					{
						compareValue2.oldValue = compareValue2.newValue;
						this.txtExtraCard.SafeText(I2L.new_turn_gain_extra_card.Replace("{number}", num2.ToString()));
					}
				}
				this.objExtraCard.SafeActive(num2 > 0);
			}
			this.objBonus.SafeActive(this.objBonusEnergy.activeSelf || this.objExtraCard.activeSelf);
		}

		// Token: 0x06005A7C RID: 23164 RVA: 0x000072EE File Offset: 0x000054EE
		public override void SetTurnNumber(uint turnNumber)
		{
		}

		// Token: 0x06005A7D RID: 23165 RVA: 0x0000804A File Offset: 0x0000624A
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x06005A7E RID: 23166 RVA: 0x000A455C File Offset: 0x000A275C
		public void CheckEnergyBonus(uint playerIndex, int energy)
		{
			if (!this.dictCompareEnergy.ContainsKey(playerIndex))
			{
				this.dictCompareEnergy.Add(playerIndex, new CenterTurnIndicator.CompareValue());
			}
			this.dictCompareEnergy[playerIndex].newValue = energy;
			if (this.dictCompareEnergy[playerIndex].oldValue == 0)
			{
				this.dictCompareEnergy[playerIndex].oldValue = energy;
			}
		}

		// Token: 0x06005A7F RID: 23167 RVA: 0x000A45C0 File Offset: 0x000A27C0
		public void CheckCardBonus(uint playerIndex, int totalCard)
		{
			if (!this.dictCompareCard.ContainsKey(playerIndex))
			{
				this.dictCompareCard.Add(playerIndex, new CenterTurnIndicator.CompareValue());
			}
			this.dictCompareCard[playerIndex].newValue = totalCard;
			if (this.dictCompareCard[playerIndex].oldValue == 0)
			{
				this.dictCompareCard[playerIndex].oldValue = totalCard;
			}
		}

		// Token: 0x04001B08 RID: 6920
		public TextMeshProUGUI txtBonusEnergy;

		// Token: 0x04001B09 RID: 6921
		public TextMeshProUGUI txtExtraCard;

		// Token: 0x04001B0A RID: 6922
		public Animator animator;

		// Token: 0x04001B0B RID: 6923
		public Image paper;

		// Token: 0x04001B0C RID: 6924
		public List<Sprite> paperSprites;

		// Token: 0x04001B0D RID: 6925
		public TextMeshProUGUI turnText;

		// Token: 0x04001B0E RID: 6926
		public GameObject objBonusEnergy;

		// Token: 0x04001B0F RID: 6927
		public GameObject objExtraCard;

		// Token: 0x04001B10 RID: 6928
		private GameObject objBonus;

		// Token: 0x04001B11 RID: 6929
		private Dictionary<uint, CenterTurnIndicator.CompareValue> dictCompareEnergy = new Dictionary<uint, CenterTurnIndicator.CompareValue>();

		// Token: 0x04001B12 RID: 6930
		private Dictionary<uint, CenterTurnIndicator.CompareValue> dictCompareCard = new Dictionary<uint, CenterTurnIndicator.CompareValue>();

		// Token: 0x02000790 RID: 1936
		public class CompareValue
		{
			// Token: 0x04001B13 RID: 6931
			public int oldValue;

			// Token: 0x04001B14 RID: 6932
			public int newValue;
		}
	}
}
