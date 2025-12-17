using System;
using Origin.State;

namespace Axie
{
	// Token: 0x0200082A RID: 2090
	[Serializable]
	public class CardActionParam
	{
		// Token: 0x04001DC7 RID: 7623
		public bool yourTeam;

		// Token: 0x04001DC8 RID: 7624
		public uint turnNumber;

		// Token: 0x04001DC9 RID: 7625
		public string cardUniqueId;

		// Token: 0x04001DCA RID: 7626
		public CardEffectType cardEffectType;

		// Token: 0x04001DCB RID: 7627
		public FighterState attacker;

		// Token: 0x04001DCC RID: 7628
		public FighterState defender;

		// Token: 0x04001DCD RID: 7629
		[NonSerialized]
		public bool isNewTurn = true;
	}
}
