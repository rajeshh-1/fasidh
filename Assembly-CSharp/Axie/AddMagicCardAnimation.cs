using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CE2 RID: 3298
	public class AddMagicCardAnimation : MonoBehaviour
	{
		// Token: 0x06007332 RID: 29490 RVA: 0x000FD71F File Offset: 0x000FB91F
		private void Awake()
		{
			this._image.material = new Material(this._additiveMat);
		}

		// Token: 0x06007333 RID: 29491 RVA: 0x000FD738 File Offset: 0x000FB938
		private void OnEnable()
		{
			float duration = 0.8f;
			int num = Shader.PropertyToID("_Additive");
			this._image.material.SetFloat(num, 0f);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this._image.material.DOFloat(0.2f, num, duration));
			sequence.Append(this._image.material.DOFloat(0f, num, duration));
			sequence.SetLoops(-1);
			sequence.SetTarget(this);
			Sequence sequence2 = DOTween.Sequence();
			sequence2.Append(base.transform.DOScale(1.05f, duration));
			sequence2.Append(base.transform.DOScale(1f, duration));
			sequence2.SetLoops(-1);
			sequence2.SetTarget(this);
		}

		// Token: 0x06007334 RID: 29492 RVA: 0x000FD800 File Offset: 0x000FBA00
		private void OnDisable()
		{
			DOTween.Kill(this, false);
		}

		// Token: 0x06007335 RID: 29493 RVA: 0x000FD80A File Offset: 0x000FBA0A
		private void OnDestroy()
		{
			UnityEngine.Object.Destroy(this._image.material);
		}

		// Token: 0x0400306A RID: 12394
		[SerializeField]
		private Image _image;

		// Token: 0x0400306B RID: 12395
		[SerializeField]
		private Material _additiveMat;
	}
}
