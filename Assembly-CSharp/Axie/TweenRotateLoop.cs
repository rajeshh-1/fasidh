using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000941 RID: 2369
	public class TweenRotateLoop : MonoBehaviour
	{
		// Token: 0x06006273 RID: 25203 RVA: 0x000C1AB0 File Offset: 0x000BFCB0
		private void OnEnable()
		{
			base.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			base.transform.DOLocalRotate(new Vector3(0f, 0f, (float)(360 * this.direction)), this.duration, RotateMode.Fast).SetTarget(base.transform).SetRelative<TweenerCore<Quaternion, Vector3, QuaternionOptions>>().SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
		}

		// Token: 0x06006274 RID: 25204 RVA: 0x000C1B28 File Offset: 0x000BFD28
		private void OnDisable()
		{
			base.transform.DOKill(false);
		}

		// Token: 0x040022F2 RID: 8946
		public float duration = 1f;

		// Token: 0x040022F3 RID: 8947
		[Header("Direction = 1 -> Counter Clockwise")]
		[Range(-1f, 1f)]
		public int direction = 1;
	}
}
