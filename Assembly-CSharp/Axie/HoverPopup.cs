using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011DD RID: 4573
	[RequireComponent(typeof(GraphicRaycaster))]
	[RequireComponent(typeof(Canvas))]
	public class HoverPopup : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x060087E7 RID: 34791 RVA: 0x0013C534 File Offset: 0x0013A734
		private void OnValidate()
		{
			if (this.canvas == null)
			{
				this.canvas = base.GetComponent<Canvas>();
			}
			if (this.parentCanvas == null)
			{
				this.parentCanvas = base.transform.parent.GetComponentInParent<Canvas>();
			}
		}

		// Token: 0x060087E8 RID: 34792 RVA: 0x0013C568 File Offset: 0x0013A768
		private void Awake()
		{
			if (this.parentCanvas == null)
			{
				this.parentCanvas = base.transform.parent.GetComponentInParent<Canvas>();
			}
		}

		// Token: 0x060087E9 RID: 34793 RVA: 0x0013C588 File Offset: 0x0013A788
		private void OnEnable()
		{
			this.hovering = false;
		}

		// Token: 0x060087EA RID: 34794 RVA: 0x0013C591 File Offset: 0x0013A791
		private void OnDisable()
		{
			this.hovering = false;
			this.OnNormal();
		}

		// Token: 0x060087EB RID: 34795 RVA: 0x0013C5A0 File Offset: 0x0013A7A0
		private void Update()
		{
			this.canvas.sortingOrder = this.parentCanvas.sortingOrder + (this.hovering ? this.hoverOrder : this.normalOrder);
		}

		// Token: 0x060087EC RID: 34796 RVA: 0x0013C5CF File Offset: 0x0013A7CF
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				this.hovering = false;
			}
		}

		// Token: 0x060087ED RID: 34797 RVA: 0x0013C5DF File Offset: 0x0013A7DF
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.hovering = true;
		}

		// Token: 0x060087EE RID: 34798 RVA: 0x0013C588 File Offset: 0x0013A788
		public void OnPointerExit(PointerEventData eventData)
		{
			this.hovering = false;
		}

		// Token: 0x060087EF RID: 34799 RVA: 0x0013C5E8 File Offset: 0x0013A7E8
		public void OnPointerUp(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				this.hovering = true;
			}
		}

		// Token: 0x060087F0 RID: 34800 RVA: 0x0013C5F8 File Offset: 0x0013A7F8
		private void OnHover()
		{
			this.canvas.sortingOrder = this.parentCanvas.sortingOrder + this.hoverOrder;
		}

		// Token: 0x060087F1 RID: 34801 RVA: 0x0013C617 File Offset: 0x0013A817
		private void OnNormal()
		{
			this.canvas.sortingOrder = this.parentCanvas.sortingOrder + this.normalOrder;
		}

		// Token: 0x0400405A RID: 16474
		public Canvas canvas;

		// Token: 0x0400405B RID: 16475
		public Canvas parentCanvas;

		// Token: 0x0400405C RID: 16476
		public int normalOrder = 1;

		// Token: 0x0400405D RID: 16477
		public int hoverOrder = 2;

		// Token: 0x0400405E RID: 16478
		private bool hovering;
	}
}
