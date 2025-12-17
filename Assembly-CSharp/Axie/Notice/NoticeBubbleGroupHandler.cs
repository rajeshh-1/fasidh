using System;
using System.Collections.Generic;

namespace Axie.Notice
{
	// Token: 0x020012F6 RID: 4854
	[Serializable]
	public abstract class NoticeBubbleGroupHandler
	{
		// Token: 0x06008DF4 RID: 36340
		public abstract void Handle(List<INoticeBubble> bubbles);
	}
}
