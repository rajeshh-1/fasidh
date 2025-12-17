using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000977 RID: 2423
	public class GameMode
	{
		// Token: 0x04002485 RID: 9349
		public string analyticEvent = "QueueMode";

		// Token: 0x04002486 RID: 9350
		public string stateMode;

		// Token: 0x04002487 RID: 9351
		public string startMessage;

		// Token: 0x04002488 RID: 9352
		public bool checkGiftedAxie = true;

		// Token: 0x04002489 RID: 9353
		public bool checkDelegatingAxie = true;

		// Token: 0x0400248A RID: 9354
		public bool CheckExceedMaxMorphAxie = true;

		// Token: 0x0400248B RID: 9355
		public bool sandboxUI;

		// Token: 0x0400248C RID: 9356
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
		public List<string> battleTypes = new List<string>();

		// Token: 0x0400248D RID: 9357
		public int alertBelow = 10;
	}
}
