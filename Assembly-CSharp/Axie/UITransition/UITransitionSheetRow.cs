using System;

namespace Axie.UITransition
{
	// Token: 0x02001268 RID: 4712
	public class UITransitionSheetRow
	{
		// Token: 0x04004202 RID: 16898
		public string path;

		// Token: 0x04004203 RID: 16899
		public string animName;

		// Token: 0x04004204 RID: 16900
		public UITransitionElementType type;

		// Token: 0x04004205 RID: 16901
		public float startTime;

		// Token: 0x04004206 RID: 16902
		public float delayPerChild;

		// Token: 0x04004207 RID: 16903
		public float timeScale = 1f;

		// Token: 0x04004208 RID: 16904
		public bool includeInactive;
	}
}
