using System;
using System.Collections.Generic;
using System.Linq;
using Origin.State;

namespace Axie
{
	// Token: 0x02000F1A RID: 3866
	[Serializable]
	public class BattleCardInfo
	{
		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x06007C4B RID: 31819 RVA: 0x00115BAE File Offset: 0x00113DAE
		// (set) Token: 0x06007C4C RID: 31820 RVA: 0x00115BB6 File Offset: 0x00113DB6
		public CardInfo master { get; private set; }

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x06007C4D RID: 31821 RVA: 0x00115BBF File Offset: 0x00113DBF
		// (set) Token: 0x06007C4E RID: 31822 RVA: 0x00115BC7 File Offset: 0x00113DC7
		public CardState cardState { get; private set; }

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06007C4F RID: 31823 RVA: 0x00115BD0 File Offset: 0x00113DD0
		// (set) Token: 0x06007C50 RID: 31824 RVA: 0x00115BD8 File Offset: 0x00113DD8
		public FighterState fighterState { get; private set; }

		// Token: 0x06007C51 RID: 31825 RVA: 0x00115BE1 File Offset: 0x00113DE1
		public void SetMaster(CardInfo cardInfo)
		{
			this.master = cardInfo;
		}

		// Token: 0x06007C52 RID: 31826 RVA: 0x00115BEC File Offset: 0x00113DEC
		public void SetCard(CardState state)
		{
			this.cardState = state;
			CardState cardState = this.cardState;
			this.uniqueId = ((cardState != null) ? cardState.uniqueId.ToString() : null);
			CardState cardState2 = this.cardState;
			this.energy = ((cardState2 != null) ? cardState2.energy : 0);
			this.attack = (int)((this.cardState != null) ? this.cardState.Damage : 0U);
			this.defense = (int)((this.cardState != null) ? this.cardState.Shield : 0U);
			this.healing = (int)((this.cardState != null) ? this.cardState.Healing : 0U);
			this.customs = ((this.cardState != null) ? this.cardState.Customs : new int[0]);
			CardState cardState3 = this.cardState;
			byte? b;
			if (cardState3 == null)
			{
				b = null;
			}
			else
			{
				CardInfo info = cardState3.Info;
				if (info == null)
				{
					b = null;
				}
				else
				{
					CardSource source = info.Source;
					if (source == null)
					{
						b = null;
					}
					else
					{
						CardSource.TheAxiePart theAxiePartVariant = source.TheAxiePartVariant;
						b = ((theAxiePartVariant != null) ? new byte?(theAxiePartVariant.PartStage) : null);
					}
				}
			}
			byte? b2 = b;
			this.stage = (int)b2.GetValueOrDefault();
		}

		// Token: 0x06007C53 RID: 31827 RVA: 0x00115D18 File Offset: 0x00113F18
		public void SetFighter(FighterState state)
		{
			this.fighterState = state;
			FighterState fighterState = this.fighterState;
			this.fighterId = (((fighterState != null) ? fighterState.FighterId : null) ?? "");
			this.isMorphed = false;
			FighterState fighterState2 = this.fighterState;
			bool? flag;
			if (fighterState2 == null)
			{
				flag = null;
			}
			else
			{
				FighterInfo info = fighterState2.Info;
				flag = ((info != null) ? new bool?(info.IsMorphed()) : null);
			}
			bool? flag2 = flag;
			if (flag2.GetValueOrDefault())
			{
				List<Part> parts = this.fighterState.Info.Parts;
				if (parts != null)
				{
					this.isMorphed = !parts.Any((Part part) => this.master.IsEqual(part));
				}
			}
		}

		// Token: 0x06007C54 RID: 31828 RVA: 0x00115DC0 File Offset: 0x00113FC0
		public bool IsDummyCard()
		{
			return string.IsNullOrEmpty(this.uniqueId);
		}

		// Token: 0x06007C55 RID: 31829 RVA: 0x00115DCD File Offset: 0x00113FCD
		public bool isEnergyOk(int playerEnergy)
		{
			if (this.energy >= 0)
			{
				return this.energy <= playerEnergy;
			}
			return playerEnergy > 0;
		}

		// Token: 0x04003739 RID: 14137
		public string fighterId;

		// Token: 0x0400373A RID: 14138
		public string uniqueId;

		// Token: 0x0400373B RID: 14139
		public int stage;

		// Token: 0x0400373C RID: 14140
		public int energy;

		// Token: 0x0400373D RID: 14141
		public int attack;

		// Token: 0x0400373E RID: 14142
		public int defense;

		// Token: 0x0400373F RID: 14143
		public int healing;

		// Token: 0x04003740 RID: 14144
		public bool isMorphed;

		// Token: 0x04003741 RID: 14145
		public int[] customs;
	}
}
