using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200009E RID: 158
public class ClickPunchZoom : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	// Token: 0x06000303 RID: 771 RVA: 0x0000BEE7 File Offset: 0x0000A0E7
	public void OnPointerClick(PointerEventData eventData)
	{
		base.transform.DOKill(true);
		base.transform.DOPunchScale(this.punch, this.duration, 2, 1f);
	}

	// Token: 0x040001A4 RID: 420
	public float duration = 0.5f;

	// Token: 0x040001A5 RID: 421
	public Vector3 punch = 0.2f * Vector3.one;
}
