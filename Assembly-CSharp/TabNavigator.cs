using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x0200008A RID: 138
public class TabNavigator : MonoBehaviour
{
	// Token: 0x060002C2 RID: 706 RVA: 0x0000AD60 File Offset: 0x00008F60
	private void Start()
	{
		this.system = EventSystem.current;
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0000AD70 File Offset: 0x00008F70
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Tab))
		{
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				Selectable selectable = this.system.currentSelectedGameObject.GetComponent<Selectable>().FindSelectableOnUp();
				if (selectable != null)
				{
					Selectable component = selectable.GetComponent<Selectable>();
					if (component != null)
					{
						component.OnSelect(new PointerEventData(this.system));
					}
					this.system.SetSelectedGameObject(selectable.gameObject, new BaseEventData(this.system));
					return;
				}
			}
			else
			{
				Selectable selectable2 = this.system.currentSelectedGameObject.GetComponent<Selectable>().FindSelectableOnDown();
				if (selectable2 != null)
				{
					Selectable component2 = selectable2.GetComponent<Selectable>();
					if (component2 != null)
					{
						component2.OnSelect(new PointerEventData(this.system));
					}
					this.system.SetSelectedGameObject(selectable2.gameObject, new BaseEventData(this.system));
				}
			}
		}
	}

	// Token: 0x04000180 RID: 384
	private EventSystem system;
}
