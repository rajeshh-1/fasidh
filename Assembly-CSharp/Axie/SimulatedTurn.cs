using System;

namespace Axie
{
	// Token: 0x02000857 RID: 2135
	public class SimulatedTurn
	{
		// Token: 0x06005DA0 RID: 23968 RVA: 0x000B1E4B File Offset: 0x000B004B
		private SimulatedTurn()
		{
			this.reposition = -1;
			this.isUsingItem = 0;
			this.isAbilityUsing = false;
			this.isAttack = false;
			this.hasCounter = 0;
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06005DA1 RID: 23969 RVA: 0x000B1E7D File Offset: 0x000B007D
		public bool isUsingItem { get; }

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06005DA2 RID: 23970 RVA: 0x000B1E85 File Offset: 0x000B0085
		public int reposition { get; } = -1;

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06005DA3 RID: 23971 RVA: 0x000B1E8D File Offset: 0x000B008D
		// (set) Token: 0x06005DA4 RID: 23972 RVA: 0x000B1E95 File Offset: 0x000B0095
		public bool isAbilityUsing { get; set; }

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06005DA5 RID: 23973 RVA: 0x000B1E9E File Offset: 0x000B009E
		// (set) Token: 0x06005DA6 RID: 23974 RVA: 0x000B1EA6 File Offset: 0x000B00A6
		public bool isAttack { get; set; }

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06005DA7 RID: 23975 RVA: 0x000B1EAF File Offset: 0x000B00AF
		public bool hasCounter { get; }

		// Token: 0x02000858 RID: 2136
		public class HitData : IHitData
		{
			// Token: 0x1700109D RID: 4253
			// (get) Token: 0x06005DA8 RID: 23976 RVA: 0x000B1EB7 File Offset: 0x000B00B7
			// (set) Token: 0x06005DA9 RID: 23977 RVA: 0x000B1EBF File Offset: 0x000B00BF
			public bool shouldHit { get; set; }

			// Token: 0x1700109E RID: 4254
			// (get) Token: 0x06005DAA RID: 23978 RVA: 0x000B1EC8 File Offset: 0x000B00C8
			// (set) Token: 0x06005DAB RID: 23979 RVA: 0x000B1ED0 File Offset: 0x000B00D0
			public bool shouldCrit { get; set; }
		}

		// Token: 0x02000859 RID: 2137
		public class TurnData : ITurnAttackCommand, ITurnAttackData
		{
			// Token: 0x1700109F RID: 4255
			// (get) Token: 0x06005DAD RID: 23981 RVA: 0x000B1ED9 File Offset: 0x000B00D9
			// (set) Token: 0x06005DAE RID: 23982 RVA: 0x000B1EE1 File Offset: 0x000B00E1
			public int counterDamage { get; set; }

			// Token: 0x170010A0 RID: 4256
			// (get) Token: 0x06005DAF RID: 23983 RVA: 0x000B1EEA File Offset: 0x000B00EA
			// (set) Token: 0x06005DB0 RID: 23984 RVA: 0x000B1EF2 File Offset: 0x000B00F2
			public string attackerId { get; set; }

			// Token: 0x170010A1 RID: 4257
			// (get) Token: 0x06005DB1 RID: 23985 RVA: 0x000B1EFB File Offset: 0x000B00FB
			// (set) Token: 0x06005DB2 RID: 23986 RVA: 0x000B1F03 File Offset: 0x000B0103
			public string defenderId { get; set; }

			// Token: 0x170010A2 RID: 4258
			// (get) Token: 0x06005DB3 RID: 23987 RVA: 0x000B1F0C File Offset: 0x000B010C
			// (set) Token: 0x06005DB4 RID: 23988 RVA: 0x000B1F14 File Offset: 0x000B0114
			public string attackAbilityId { get; set; }

			// Token: 0x170010A3 RID: 4259
			// (get) Token: 0x06005DB5 RID: 23989 RVA: 0x000B1F1D File Offset: 0x000B011D
			// (set) Token: 0x06005DB6 RID: 23990 RVA: 0x000B1F25 File Offset: 0x000B0125
			public AttackType attackAbilityType { get; set; }

			// Token: 0x170010A4 RID: 4260
			// (get) Token: 0x06005DB7 RID: 23991 RVA: 0x000B1F2E File Offset: 0x000B012E
			// (set) Token: 0x06005DB8 RID: 23992 RVA: 0x000B1F36 File Offset: 0x000B0136
			public string defenseAbilityId { get; set; }

			// Token: 0x170010A5 RID: 4261
			// (get) Token: 0x06005DB9 RID: 23993 RVA: 0x000B1F3F File Offset: 0x000B013F
			// (set) Token: 0x06005DBA RID: 23994 RVA: 0x000B1F47 File Offset: 0x000B0147
			public int multihit { get; set; }

			// Token: 0x170010A6 RID: 4262
			// (get) Token: 0x06005DBB RID: 23995 RVA: 0x000B1F50 File Offset: 0x000B0150
			// (set) Token: 0x06005DBC RID: 23996 RVA: 0x000B1F58 File Offset: 0x000B0158
			public int hitTimes
			{
				get
				{
					return this._hitTimes;
				}
				set
				{
					this._hitTimes = value;
					if (this._hitTimes > 0)
					{
						this._hitsData = new SimulatedTurn.HitData[this._hitTimes];
						for (int i = 0; i < this._hitTimes; i++)
						{
							this._hitsData[i] = new SimulatedTurn.HitData();
						}
					}
				}
			}

			// Token: 0x170010A7 RID: 4263
			// (get) Token: 0x06005DBD RID: 23997 RVA: 0x000B1FA4 File Offset: 0x000B01A4
			// (set) Token: 0x06005DBE RID: 23998 RVA: 0x000B1FAC File Offset: 0x000B01AC
			public bool shouldCounter { get; set; }

			// Token: 0x170010A8 RID: 4264
			// (get) Token: 0x06005DBF RID: 23999 RVA: 0x000B1FB5 File Offset: 0x000B01B5
			// (set) Token: 0x06005DC0 RID: 24000 RVA: 0x000B1FBD File Offset: 0x000B01BD
			public bool isCounteringAttack { get; set; }

			// Token: 0x170010A9 RID: 4265
			// (get) Token: 0x06005DC1 RID: 24001 RVA: 0x000B1FC6 File Offset: 0x000B01C6
			// (set) Token: 0x06005DC2 RID: 24002 RVA: 0x000B1FCE File Offset: 0x000B01CE
			public int hitIndex { get; set; }

			// Token: 0x170010AA RID: 4266
			// (get) Token: 0x06005DC3 RID: 24003 RVA: 0x000B1FD7 File Offset: 0x000B01D7
			public bool shouldHit
			{
				get
				{
					return this.isCounteringAttack || (this.hitIndex >= 0 && this.hitIndex < this.hitTimes && this.GetHitDataAt(this.hitIndex).shouldHit);
				}
			}

			// Token: 0x170010AB RID: 4267
			// (get) Token: 0x06005DC4 RID: 24004 RVA: 0x000B200D File Offset: 0x000B020D
			public bool shouldCrit
			{
				get
				{
					return !this.isCounteringAttack && this.hitIndex >= 0 && this.hitIndex < this.hitTimes && this.GetHitDataAt(this.hitIndex).shouldCrit;
				}
			}

			// Token: 0x06005DC5 RID: 24005 RVA: 0x000B2043 File Offset: 0x000B0243
			public IHitData GetHitDataAt(int idx)
			{
				if (idx < 0 || idx >= this._hitTimes)
				{
					return null;
				}
				if (this._hitsData == null)
				{
					this.hitTimes = this._hitTimes;
				}
				return this._hitsData[idx];
			}

			// Token: 0x04001EA7 RID: 7847
			private SimulatedTurn.HitData[] _hitsData;

			// Token: 0x04001EA8 RID: 7848
			private int _hitTimes = 1;
		}
	}
}
