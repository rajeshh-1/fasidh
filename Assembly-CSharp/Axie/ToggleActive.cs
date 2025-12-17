using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200093D RID: 2365
	[RequireComponent(typeof(Toggle))]
	public class ToggleActive : MonoBehaviour
	{
		// Token: 0x06006258 RID: 25176 RVA: 0x000C1712 File Offset: 0x000BF912
		private void OnValidate()
		{
			if (this._toggle == null)
			{
				this._toggle = base.GetComponent<Toggle>();
				this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggle));
			}
		}

		// Token: 0x06006259 RID: 25177 RVA: 0x000C174A File Offset: 0x000BF94A
		private void Awake()
		{
			this._toggle = base.GetComponent<Toggle>();
			this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggle));
		}

		// Token: 0x0600625A RID: 25178 RVA: 0x000C1774 File Offset: 0x000BF974
		private void OnToggle(bool isOn)
		{
			foreach (GameObject gameObject in this._objects)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(this._reverse ? (!isOn) : isOn);
				}
			}
		}

		// Token: 0x040022DA RID: 8922
		[SerializeField]
		private bool _reverse;

		// Token: 0x040022DB RID: 8923
		[SerializeField]
		private List<GameObject> _objects = new List<GameObject>();

		// Token: 0x040022DC RID: 8924
		private Toggle _toggle;
	}
}
