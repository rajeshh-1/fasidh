using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000885 RID: 2181
	[RequireComponent(typeof(Button))]
	[ExecuteInEditMode]
	public class ButtonRotateByFX : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		// Token: 0x06005E7A RID: 24186 RVA: 0x000B459A File Offset: 0x000B279A
		private void Awake()
		{
			if (this.button == null)
			{
				this.button = base.GetComponent<Button>();
			}
			if (this.rectTransform == null)
			{
				this.rectTransform = this.button.targetGraphic.rectTransform;
			}
		}

		// Token: 0x06005E7B RID: 24187 RVA: 0x000B45DC File Offset: 0x000B27DC
		public void OnPointerDown(PointerEventData eventData)
		{
			this.rectTransform.DOKill(false);
			this.currentRotate = this.rectTransform.localRotation.eulerAngles;
			Sequence s = DOTween.Sequence();
			for (int i = 0; i < this.rotates.Count; i++)
			{
				s.Append(this.rectTransform.DORotate(this.rotates[i], 0.25f, RotateMode.Fast));
			}
			s.Append(this.rectTransform.DORotate(this.currentRotate, 0.25f, RotateMode.Fast));
		}

		// Token: 0x04001FC6 RID: 8134
		public Button button;

		// Token: 0x04001FC7 RID: 8135
		public RectTransform rectTransform;

		// Token: 0x04001FC8 RID: 8136
		public List<Vector3> rotates = new List<Vector3>();

		// Token: 0x04001FC9 RID: 8137
		private Vector3 currentRotate;
	}
}
