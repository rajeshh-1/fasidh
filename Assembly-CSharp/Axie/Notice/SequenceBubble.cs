using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Notice
{
	// Token: 0x020012F8 RID: 4856
	[Serializable]
	public class SequenceBubble : NoticeBubbleGroupHandler
	{
		// Token: 0x06008DF8 RID: 36344 RVA: 0x001513C4 File Offset: 0x0014F5C4
		public override void Handle(List<INoticeBubble> bubbles)
		{
			if (bubbles.Count > 0 && (Time.realtimeSinceStartup - this._tick >= this._interval || this._count != bubbles.Count))
			{
				this._index = (this._index + 1) % bubbles.Count;
				for (int i = 0; i < bubbles.Count; i++)
				{
					if (i == this._index)
					{
						bubbles[i].Show();
					}
					else
					{
						bubbles[i].Hide();
					}
				}
				this._tick = Time.realtimeSinceStartup;
				this._count = bubbles.Count;
			}
		}

		// Token: 0x04004417 RID: 17431
		[SerializeField]
		private float _interval = 1f;

		// Token: 0x04004418 RID: 17432
		private int _index;

		// Token: 0x04004419 RID: 17433
		private int _count;

		// Token: 0x0400441A RID: 17434
		private float _tick;
	}
}
