using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011EF RID: 4591
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class PuchableText : MonoBehaviour
	{
		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x06008865 RID: 34917 RVA: 0x0013D532 File Offset: 0x0013B732
		public TextMeshProUGUI text
		{
			get
			{
				if (this._text == null)
				{
					this._text = base.gameObject.GetComponent<TextMeshProUGUI>();
				}
				return this._text;
			}
		}

		// Token: 0x06008866 RID: 34918 RVA: 0x0013D55C File Offset: 0x0013B75C
		public void SetPunchableText(string val)
		{
			if (this.text.text != val)
			{
				this.text.text = val;
				if (this.textPunchTweener != null)
				{
					this.textPunchTweener.Kill(false);
				}
				this.text.transform.localScale = Vector3.one;
				this.textPunchTweener = this.text.transform.DOPunchScale(this.punch * Vector3.one, this.duration, this.vibrato, 1f);
			}
		}

		// Token: 0x0400409C RID: 16540
		[Header("Punchable Text")]
		public float punch = 0.4f;

		// Token: 0x0400409D RID: 16541
		public float duration = 0.15f;

		// Token: 0x0400409E RID: 16542
		public int vibrato = 1;

		// Token: 0x0400409F RID: 16543
		private TextMeshProUGUI _text;

		// Token: 0x040040A0 RID: 16544
		private Tweener textPunchTweener;
	}
}
