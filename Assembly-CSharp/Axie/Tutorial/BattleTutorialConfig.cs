using System;
using System.Collections.Generic;
using Origin.State;
using Steit.State;

namespace Axie.Tutorial
{
	// Token: 0x0200127B RID: 4731
	public class BattleTutorialConfig : TutorialConfig
	{
		// Token: 0x0400424C RID: 16972
		public string tutorialId;

		// Token: 0x0400424D RID: 16973
		public List<string> unlockTipTutorials = new List<string>();

		// Token: 0x0400424E RID: 16974
		public NextTutorial nextTutorial;

		// Token: 0x0400424F RID: 16975
		public readonly List<string> locks = new List<string>();

		// Token: 0x04004250 RID: 16976
		public readonly List<string> disables = new List<string>();

		// Token: 0x04004251 RID: 16977
		public List<LogEntry> preLogEntries = new List<LogEntry>();

		// Token: 0x04004252 RID: 16978
		public List<BattleTutorialConfig.InjectAction> injectActions = new List<BattleTutorialConfig.InjectAction>();

		// Token: 0x0200127C RID: 4732
		public class InjectAction
		{
			// Token: 0x04004253 RID: 16979
			public int messageIndex;

			// Token: 0x04004254 RID: 16980
			public int actionIndex;

			// Token: 0x04004255 RID: 16981
			public Origin.State.Action action;
		}
	}
}
