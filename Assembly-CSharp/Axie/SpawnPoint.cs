using System;
using Core;
using EasyButtons;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x0200086C RID: 2156
	public class SpawnPoint : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerUpHandler
	{
		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06005DFE RID: 24062 RVA: 0x000B280A File Offset: 0x000B0A0A
		public RectTransform TfRoot
		{
			get
			{
				return this._tfRoot;
			}
		}

		// Token: 0x06005DFF RID: 24063 RVA: 0x000B2814 File Offset: 0x000B0A14
		private void Awake()
		{
			ComponentLinker component = UnityEngine.Object.Instantiate<GameObject>(Locators.AssetDB.Get<GameObject>("battle-ui/figure_highlighter"), base.transform).GetComponent<ComponentLinker>();
			this._tfRoot = component.GetComponent<RectTransform>();
			this._rtHover = component.Get<RectTransform>("hover");
			this._rtHighlight = component.Get<RectTransform>("highlight");
			this._collider = base.GetComponent<Collider2D>();
		}

		// Token: 0x06005E00 RID: 24064 RVA: 0x000B287B File Offset: 0x000B0A7B
		private void OnMouseEnter()
		{
			this.SetHovering(true);
		}

		// Token: 0x06005E01 RID: 24065 RVA: 0x000B2884 File Offset: 0x000B0A84
		private void OnMouseExit()
		{
			this.SetHovering(false);
		}

		// Token: 0x06005E02 RID: 24066 RVA: 0x000B288D File Offset: 0x000B0A8D
		private void OnMouseUpAsButton()
		{
			Action<SpawnPoint> action = this.onSelect;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x06005E03 RID: 24067 RVA: 0x000B28A0 File Offset: 0x000B0AA0
		[Button]
		public void SetVisible(bool visible)
		{
			this._tfRoot.SafeActive(visible);
			this.SetHovering(false);
			this._collider.SafeEnable(visible);
		}

		// Token: 0x06005E04 RID: 24068 RVA: 0x000B28C1 File Offset: 0x000B0AC1
		[Button]
		public void SetHovering(bool hovering)
		{
			this._rtHover.SafeActive(hovering);
			this._rtHighlight.SafeActive(!hovering);
		}

		// Token: 0x06005E05 RID: 24069 RVA: 0x000B287B File Offset: 0x000B0A7B
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.SetHovering(true);
		}

		// Token: 0x06005E06 RID: 24070 RVA: 0x000B2884 File Offset: 0x000B0A84
		public void OnPointerExit(PointerEventData eventData)
		{
			this.SetHovering(false);
		}

		// Token: 0x06005E07 RID: 24071 RVA: 0x000B288D File Offset: 0x000B0A8D
		public void OnPointerUp(PointerEventData eventData)
		{
			Action<SpawnPoint> action = this.onSelect;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x06005E08 RID: 24072 RVA: 0x000B28DE File Offset: 0x000B0ADE
		public void DestroySelf()
		{
			UnityEngine.Object.Destroy(this);
			UnityEngine.Object.Destroy(this._collider);
		}

		// Token: 0x04001F66 RID: 8038
		private RectTransform _tfRoot;

		// Token: 0x04001F67 RID: 8039
		private RectTransform _rtHover;

		// Token: 0x04001F68 RID: 8040
		private RectTransform _rtHighlight;

		// Token: 0x04001F69 RID: 8041
		private Collider2D _collider;

		// Token: 0x04001F6A RID: 8042
		public Action<SpawnPoint> onSelect;
	}
}
