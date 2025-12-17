using System;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x0200017F RID: 383
	public class MilestoneItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x0001C823 File Offset: 0x0001AA23
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x0001C82B File Offset: 0x0001AA2B
		public UnityEvent<MilestoneItem> OnClicked { get; private set; } = new UnityEvent<MilestoneItem>();

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x0001C834 File Offset: 0x0001AA34
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x0001C83C File Offset: 0x0001AA3C
		public UnityEvent<MilestoneItem> OnClickOutside { get; private set; } = new UnityEvent<MilestoneItem>();

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0001C845 File Offset: 0x0001AA45
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x0001C84D File Offset: 0x0001AA4D
		public UnityEvent<MilestoneItem> OnShowTooltip { get; private set; } = new UnityEvent<MilestoneItem>();

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0001C856 File Offset: 0x0001AA56
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x0001C85E File Offset: 0x0001AA5E
		public UnityEvent<MilestoneItem> OnHideTooltip { get; private set; } = new UnityEvent<MilestoneItem>();

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0001C867 File Offset: 0x0001AA67
		// (set) Token: 0x06000A01 RID: 2561 RVA: 0x0001C86F File Offset: 0x0001AA6F
		public int Star
		{
			get
			{
				return this.star;
			}
			set
			{
				this.star = value;
				this.txtStar.SafeText(this.star);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0001C88E File Offset: 0x0001AA8E
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x0001C896 File Offset: 0x0001AA96
		public bool Claimed { get; set; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0001C89F File Offset: 0x0001AA9F
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x0001C8A7 File Offset: 0x0001AAA7
		public bool IsClaimable { get; private set; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0001C8B0 File Offset: 0x0001AAB0
		// (set) Token: 0x06000A07 RID: 2567 RVA: 0x0001C8B8 File Offset: 0x0001AAB8
		public UserItem[] Rewards { get; set; }

		// Token: 0x17000406 RID: 1030
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x0001C8C1 File Offset: 0x0001AAC1
		public Sprite Sprite
		{
			set
			{
				this.image.sprite = value;
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0001C8CF File Offset: 0x0001AACF
		public void Unlock()
		{
			this.grayscale.SetGrayscaleForce(0f);
			this.IsClaimable = true;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0001C8E8 File Offset: 0x0001AAE8
		public void Lock()
		{
			this.grayscale.SetGrayscaleForce(1f);
			this.IsClaimable = false;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0001C901 File Offset: 0x0001AB01
		public void OnClick()
		{
			this.OnClicked.Invoke(this);
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0001C90F File Offset: 0x0001AB0F
		public void OnClick_Outside()
		{
			this.OnClickOutside.Invoke(this);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x040005FB RID: 1531
		[SerializeField]
		private Image image;

		// Token: 0x040005FC RID: 1532
		[SerializeField]
		private UIGrayScale grayscale;

		// Token: 0x040005FD RID: 1533
		[SerializeField]
		private TextMeshProUGUI txtStar;

		// Token: 0x040005FE RID: 1534
		[SerializeField]
		private int star;
	}
}
