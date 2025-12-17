using System;

namespace Axie
{
	// Token: 0x02000822 RID: 2082
	public class SetAxieHPParam
	{
		// Token: 0x06005C96 RID: 23702 RVA: 0x000AE35C File Offset: 0x000AC55C
		public SetAxieHPParam(string fighterId, int hp, int maxHp)
		{
			this.fighterId = fighterId;
			this.hp = hp;
			this.maxHp = maxHp;
		}

		// Token: 0x04001DB4 RID: 7604
		public string fighterId;

		// Token: 0x04001DB5 RID: 7605
		public int hp;

		// Token: 0x04001DB6 RID: 7606
		public int maxHp;
	}
}
