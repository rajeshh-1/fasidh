using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Token: 0x0200009D RID: 157
public class ClickOutsideTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x060002FF RID: 767 RVA: 0x0000BEA6 File Offset: 0x0000A0A6
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && !this.inside)
		{
			UnityEvent unityEvent = this.onClickOutside;
			if (unityEvent != null)
			{
				unityEvent.Invoke();
			}
			this.objectToDisable.SafeActive(false);
		}
	}

	// Token: 0x06000300 RID: 768 RVA: 0x0000BED5 File Offset: 0x0000A0D5
	public void OnPointerEnter(PointerEventData eventData)
	{
		this.inside = true;
	}

	// Token: 0x06000301 RID: 769 RVA: 0x0000BEDE File Offset: 0x0000A0DE
	public void OnPointerExit(PointerEventData eventData)
	{
		this.inside = false;
	}

	// Token: 0x040001A1 RID: 417
	public UnityEvent onClickOutside;

	// Token: 0x040001A2 RID: 418
	[Header("Can be null")]
	public GameObject objectToDisable;

	// Token: 0x040001A3 RID: 419
	private bool inside;
}
