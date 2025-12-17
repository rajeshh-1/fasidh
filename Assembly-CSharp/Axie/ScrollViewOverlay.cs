using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001200 RID: 4608
	public class ScrollViewOverlay : MonoBehaviour
	{
		// Token: 0x06008913 RID: 35091 RVA: 0x0013FCFE File Offset: 0x0013DEFE
		private void Awake()
		{
			this._scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.UpdateUI));
		}

		// Token: 0x06008914 RID: 35092 RVA: 0x0013FD1C File Offset: 0x0013DF1C
		private void OnEnable()
		{
			base.StartCoroutine(this.UpdateUI());
		}

		// Token: 0x06008915 RID: 35093 RVA: 0x0013FD2B File Offset: 0x0013DF2B
		private IEnumerator UpdateUI()
		{
			yield return null;
			this.UpdateUI(this._scrollRect.normalizedPosition);
			yield break;
		}

		// Token: 0x06008916 RID: 35094 RVA: 0x0013FD3C File Offset: 0x0013DF3C
		private void UpdateUI(Vector2 pos)
		{
			float height = this._scrollRect.viewport.rect.height;
			bool flag = this._scrollRect.content.rect.height > height;
			this._imgBottom.enabled = (flag && (double)pos.y > 0.05);
			this._imgTop.enabled = (flag && pos.y < 0.95f);
		}

		// Token: 0x040040F6 RID: 16630
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x040040F7 RID: 16631
		[SerializeField]
		private Image _imgTop;

		// Token: 0x040040F8 RID: 16632
		[SerializeField]
		private Image _imgBottom;
	}
}
