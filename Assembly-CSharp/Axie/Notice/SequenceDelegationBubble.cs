using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Axie.Notice
{
	// Token: 0x020012F9 RID: 4857
	[Serializable]
	public class SequenceDelegationBubble : NoticeBubbleGroupHandler
	{
		// Token: 0x06008DFA RID: 36346 RVA: 0x00151474 File Offset: 0x0014F674
		public override void Handle(List<INoticeBubble> bubbles)
		{
			if (bubbles.Count > 0)
			{
				List<INoticeBubble> list = new List<INoticeBubble>(bubbles);
				INoticeBubble noticeBubble = list.FirstOrDefault(delegate(INoticeBubble e)
				{
					NoticeBubble_Delegation noticeBubble_Delegation = e as NoticeBubble_Delegation;
					return noticeBubble_Delegation != null && noticeBubble_Delegation.AxieData.IsDelegating();
				});
				if (noticeBubble != null)
				{
					noticeBubble.Show();
					list.Remove(noticeBubble);
				}
				if (list.Count == 0)
				{
					return;
				}
				if (Time.realtimeSinceStartup - this._tick >= this._interval || this._count != list.Count)
				{
					this._index = (this._index + 1) % list.Count;
					for (int i = 0; i < list.Count; i++)
					{
						if (i == this._index)
						{
							list[i].Show();
						}
						else
						{
							list[i].Hide();
						}
					}
					this._tick = Time.realtimeSinceStartup;
					this._count = list.Count;
				}
			}
		}

		// Token: 0x0400441B RID: 17435
		[SerializeField]
		private float _interval = 1f;

		// Token: 0x0400441C RID: 17436
		private int _index;

		// Token: 0x0400441D RID: 17437
		private int _count;

		// Token: 0x0400441E RID: 17438
		private float _tick;
	}
}
