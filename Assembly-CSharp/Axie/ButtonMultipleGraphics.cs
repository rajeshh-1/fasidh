using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000883 RID: 2179
	[RequireComponent(typeof(EventTrigger))]
	[RequireComponent(typeof(Button))]
	public class ButtonMultipleGraphics : MonoBehaviour
	{
		// Token: 0x06005E6E RID: 24174 RVA: 0x000B40F8 File Offset: 0x000B22F8
		private void Start()
		{
			this.button = base.GetComponent<Button>();
			this.SetInteractable(this.button.interactable);
			EventTrigger component = base.GetComponent<EventTrigger>();
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = EventTriggerType.InitializePotentialDrag;
			entry.callback.AddListener(delegate(BaseEventData data)
			{
				this.OnInitializePotentialDrag((PointerEventData)data);
			});
			component.triggers.Add(entry);
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.eventID = EventTriggerType.EndDrag;
			entry2.callback.AddListener(delegate(BaseEventData data)
			{
				this.OnEndDrag((PointerEventData)data);
			});
			component.triggers.Add(entry2);
			EventTrigger.Entry entry3 = new EventTrigger.Entry();
			entry3.eventID = EventTriggerType.PointerClick;
			entry3.callback.AddListener(delegate(BaseEventData data)
			{
				this.OnPointerClick((PointerEventData)data);
			});
			component.triggers.Add(entry3);
		}

		// Token: 0x06005E6F RID: 24175 RVA: 0x000B41B9 File Offset: 0x000B23B9
		private void Update()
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

		// Token: 0x06005E70 RID: 24176 RVA: 0x000B41F8 File Offset: 0x000B23F8
		private void SetInteractable(bool b)
		{
			this.wasInteractable = b;
			foreach (ButtonMultipleGraphics.TargetGraphic targetGraphic in this.targets)
			{
				if (!b)
				{
					targetGraphic.target.sprite = ((targetGraphic.inactiveSprite != null) ? targetGraphic.inactiveSprite : targetGraphic.defaultSprite);
				}
				else if (this.isPressing)
				{
					targetGraphic.target.sprite = ((targetGraphic.pressingSprite != null) ? targetGraphic.pressingSprite : targetGraphic.defaultSprite);
				}
				else
				{
					targetGraphic.target.sprite = targetGraphic.defaultSprite;
				}
				if (targetGraphic.target.sprite != null)
				{
					targetGraphic.target.SetNativeSize();
				}
			}
		}

		// Token: 0x06005E71 RID: 24177 RVA: 0x000B42E0 File Offset: 0x000B24E0
		public void OnEndDrag(PointerEventData data)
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
				foreach (ButtonMultipleGraphics.TargetGraphic targetGraphic in this.targets)
				{
					targetGraphic.target.sprite = targetGraphic.defaultSprite;
					if (targetGraphic.target.sprite != null)
					{
						targetGraphic.target.SetNativeSize();
					}
				}
			}
		}

		// Token: 0x06005E72 RID: 24178 RVA: 0x000B4388 File Offset: 0x000B2588
		public void OnInitializePotentialDrag(PointerEventData data)
		{
			if (!this.button.interactable)
			{
				return;
			}
			this.isPressing = true;
			foreach (ButtonMultipleGraphics.TargetGraphic targetGraphic in this.targets)
			{
				targetGraphic.target.sprite = ((targetGraphic.pressingSprite != null) ? targetGraphic.pressingSprite : targetGraphic.defaultSprite);
				if (targetGraphic.target.sprite != null)
				{
					targetGraphic.target.SetNativeSize();
				}
			}
		}

		// Token: 0x06005E73 RID: 24179 RVA: 0x000B4430 File Offset: 0x000B2630
		public void OnPointerClick(PointerEventData data)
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
			foreach (ButtonMultipleGraphics.TargetGraphic targetGraphic in this.targets)
			{
				targetGraphic.target.sprite = targetGraphic.defaultSprite;
				if (targetGraphic.target.sprite != null)
				{
					targetGraphic.target.SetNativeSize();
				}
			}
		}

		// Token: 0x06005E74 RID: 24180 RVA: 0x000B44D0 File Offset: 0x000B26D0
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
			foreach (ButtonMultipleGraphics.TargetGraphic targetGraphic in this.targets)
			{
				targetGraphic.target.sprite = targetGraphic.defaultSprite;
				if (targetGraphic.target.sprite != null)
				{
					targetGraphic.target.SetNativeSize();
				}
			}
		}

		// Token: 0x04001FBE RID: 8126
		public List<ButtonMultipleGraphics.TargetGraphic> targets;

		// Token: 0x04001FBF RID: 8127
		private Button button;

		// Token: 0x04001FC0 RID: 8128
		private bool isPressing;

		// Token: 0x04001FC1 RID: 8129
		private bool wasInteractable;

		// Token: 0x02000884 RID: 2180
		[Serializable]
		public class TargetGraphic
		{
			// Token: 0x04001FC2 RID: 8130
			public Image target;

			// Token: 0x04001FC3 RID: 8131
			public Sprite defaultSprite;

			// Token: 0x04001FC4 RID: 8132
			public Sprite pressingSprite;

			// Token: 0x04001FC5 RID: 8133
			public Sprite inactiveSprite;
		}
	}
}
