using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D9C RID: 3484
	public class ScrollRectGroup : MonoBehaviour
	{
		// Token: 0x06007797 RID: 30615 RVA: 0x0010AF28 File Offset: 0x00109128
		private void Awake()
		{
			using (List<ScrollRect>.Enumerator enumerator = this._scrollRects.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ScrollRect sr = enumerator.Current;
					sr.horizontal = this._horizontal;
					sr.vertical = this._vertical;
					sr.movementType = ScrollRect.MovementType.Clamped;
					sr.onValueChanged.AddListener(delegate(Vector2 pos)
					{
						this.OnScroll(sr, pos);
					});
				}
			}
		}

		// Token: 0x06007798 RID: 30616 RVA: 0x0010AFD0 File Offset: 0x001091D0
		private void OnScroll(ScrollRect scrollRect, Vector2 position)
		{
			if (scrollRect.normalizedPosition != this._currentPos)
			{
				this._currentPos = scrollRect.normalizedPosition;
				this._current = scrollRect;
			}
			if (this._current == scrollRect)
			{
				foreach (ScrollRect scrollRect2 in this._scrollRects)
				{
					if (scrollRect2 != scrollRect)
					{
						scrollRect2.normalizedPosition = position;
					}
				}
			}
		}

		// Token: 0x04003271 RID: 12913
		[SerializeField]
		private bool _horizontal = true;

		// Token: 0x04003272 RID: 12914
		[SerializeField]
		private bool _vertical = true;

		// Token: 0x04003273 RID: 12915
		[SerializeField]
		private List<ScrollRect> _scrollRects;

		// Token: 0x04003274 RID: 12916
		private ScrollRect _current;

		// Token: 0x04003275 RID: 12917
		private Vector2 _currentPos = Vector2.zero;
	}
}
