using System;
using Origin.State;

namespace Axie
{
	// Token: 0x0200071C RID: 1820
	public class RustFighterInfo : IFighterInfo
	{
		// Token: 0x060057E4 RID: 22500 RVA: 0x0009915B File Offset: 0x0009735B
		public RustFighterInfo(FighterState state)
		{
			this.state = state;
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060057E5 RID: 22501 RVA: 0x0009916A File Offset: 0x0009736A
		public override string packedId
		{
			get
			{
				return this.state.FighterId;
			}
		}

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060057E6 RID: 22502 RVA: 0x00099177 File Offset: 0x00097377
		public override int teamIndex
		{
			get
			{
				return (int)this.state.PlayerIndex;
			}
		}

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060057E7 RID: 22503 RVA: 0x00099184 File Offset: 0x00097384
		public override int position
		{
			get
			{
				return (int)this.state.Position;
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x060057E8 RID: 22504 RVA: 0x00099191 File Offset: 0x00097391
		public override uint hp
		{
			get
			{
				return this.state.Hp;
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x060057E9 RID: 22505 RVA: 0x0009919E File Offset: 0x0009739E
		public override uint maxHp
		{
			get
			{
				return this.state.MaxHp;
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x060057EA RID: 22506 RVA: 0x000991AB File Offset: 0x000973AB
		public override bool alive
		{
			get
			{
				return this.state.IsAlive;
			}
		}

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x060057EB RID: 22507 RVA: 0x000991B8 File Offset: 0x000973B8
		public override AxieClass @class
		{
			get
			{
				return this.state.axieClass();
			}
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x060057EC RID: 22508 RVA: 0x000991C5 File Offset: 0x000973C5
		public override int level
		{
			get
			{
				return (int)this.state.Info.Level;
			}
		}

		// Token: 0x040019A2 RID: 6562
		public FighterState state;
	}
}
