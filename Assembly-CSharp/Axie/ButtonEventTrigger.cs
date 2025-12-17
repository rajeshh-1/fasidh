using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000881 RID: 2177
	[RequireComponent(typeof(Button))]
	public class ButtonEventTrigger : EventTrigger
	{
		// Token: 0x06005E63 RID: 24163 RVA: 0x000B3FE4 File Offset: 0x000B21E4
		protected virtual void Awake()
		{
			this.button = base.GetComponent<Button>();
		}

		// Token: 0x06005E64 RID: 24164 RVA: 0x000B3FF2 File Offset: 0x000B21F2
		private void Start()
		{
			this.button.transition = Selectable.Transition.None;
			this.SetInteractable(this.button.interactable);
		}

		// Token: 0x06005E65 RID: 24165 RVA: 0x000B4011 File Offset: 0x000B2211
		protected virtual void Update()
		{
			if (this.wasInteractable != this.button.interactable)
			{
				this.SetInteractable(this.button.interactable);
			}
			if (this.isPressing && !Input.GetMouseButton(0))
			{
				this.OnCancel();
			}
		}

		// Token: 0x06005E66 RID: 24166 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void SetState(ButtonEventTrigger.State state)
		{
		}

		// Token: 0x06005E67 RID: 24167 RVA: 0x000B404D File Offset: 0x000B224D
		public void SetDefaultState()
		{
			this.SetState(ButtonEventTrigger.State.Default);
		}

		// Token: 0x06005E68 RID: 24168 RVA: 0x000B4056 File Offset: 0x000B2256
		private void SetInteractable(bool b)
		{
			this.wasInteractable = b;
			if (b)
			{
				this.SetState(ButtonEventTrigger.State.Default);
				return;
			}
			this.SetState(ButtonEventTrigger.State.Inactive);
		}

		// Token: 0x06005E69 RID: 24169 RVA: 0x000B4071 File Offset: 0x000B2271
		public override void OnEndDrag(PointerEventData data)
		{
			if (!this.button.interactable)
			{
				if (this.isPressing)
				{
					this.isPressing = false;
				}
				return;
			}
			if (this.isPressing)
			{
				this.isPressing = false;
				this.SetDefaultState();
			}
		}

		// Token: 0x06005E6A RID: 24170 RVA: 0x000B40A5 File Offset: 0x000B22A5
		public override void OnInitializePotentialDrag(PointerEventData data)
		{
			if (!this.button.interactable)
			{
				return;
			}
			this.isPressing = true;
			this.SetState(ButtonEventTrigger.State.Focusing);
		}

		// Token: 0x06005E6B RID: 24171 RVA: 0x000B40C3 File Offset: 0x000B22C3
		public override void OnPointerClick(PointerEventData data)
		{
			if (!this.button.interactable)
			{
				if (this.isPressing)
				{
					this.isPressing = false;
				}
				return;
			}
			this.isPressing = false;
			this.SetDefaultState();
		}

		// Token: 0x06005E6C RID: 24172 RVA: 0x000B40C3 File Offset: 0x000B22C3
		public void OnCancel()
		{
			if (!this.button.interactable)
			{
				if (this.isPressing)
				{
					this.isPressing = false;
				}
				return;
			}
			this.isPressing = false;
			this.SetDefaultState();
		}

		// Token: 0x04001FB6 RID: 8118
		public const float FadeTime = 0.2f;

		// Token: 0x04001FB7 RID: 8119
		protected Button button;

		// Token: 0x04001FB8 RID: 8120
		protected bool isPressing;

		// Token: 0x04001FB9 RID: 8121
		protected bool wasInteractable;

		// Token: 0x02000882 RID: 2178
		public enum State
		{
			// Token: 0x04001FBB RID: 8123
			Default,
			// Token: 0x04001FBC RID: 8124
			Focusing,
			// Token: 0x04001FBD RID: 8125
			Inactive
		}
	}
}
