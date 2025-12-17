using System;
using System.Collections.Generic;

namespace Axie.Notice
{
	// Token: 0x020012F7 RID: 4855
	[Serializable]
	public class FirstBubble : NoticeBubbleGroupHandler
	{
		// Token: 0x06008DF6 RID: 36342 RVA: 0x0015137C File Offset: 0x0014F57C
		public override void Handle(List<INoticeBubble> bubbles)
		{
			if (bubbles.Count > 0)
			{
				bubbles[0].Show();
			}
			for (int i = 1; i < bubbles.Count; i++)
			{
				bubbles[i].Hide();
			}
		}
	}
}
