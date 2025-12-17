using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie.Tutorial
{
	// Token: 0x0200127A RID: 4730
	[Serializable]
	public class TutorialConfig
	{
		// Token: 0x06008B89 RID: 35721 RVA: 0x00148A20 File Offset: 0x00146C20
		public virtual void Preprocess(TutorialInfo tutorialInfo)
		{
			this.info = tutorialInfo;
			for (int i = 0; i < this.steps.Count; i++)
			{
				this.steps[i].index = i;
			}
		}

		// Token: 0x04004248 RID: 16968
		public bool hidePopupsOnStart;

		// Token: 0x04004249 RID: 16969
		public bool sendComplete = true;

		// Token: 0x0400424A RID: 16970
		public readonly List<TutorialStep> steps = new List<TutorialStep>();

		// Token: 0x0400424B RID: 16971
		[JsonIgnore]
		public TutorialInfo info;
	}
}
