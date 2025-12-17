using System;

namespace Axie
{
	// Token: 0x02000823 RID: 2083
	public class SetCharacterShieldParam
	{
		// Token: 0x06005C97 RID: 23703 RVA: 0x000AE379 File Offset: 0x000AC579
		public SetCharacterShieldParam(string fighterId, int val)
		{
			this.fighterId = fighterId;
			this.val = val;
		}

		// Token: 0x04001DB7 RID: 7607
		public string fighterId;

		// Token: 0x04001DB8 RID: 7608
		public int val;
	}
}
