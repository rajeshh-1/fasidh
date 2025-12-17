using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Vfx
{
	// Token: 0x02001387 RID: 4999
	public class StringListView : MonoBehaviour
	{
		// Token: 0x0600906C RID: 36972 RVA: 0x0015A63C File Offset: 0x0015883C
		private void Awake()
		{
			this.template.gameObject.SetActive(false);
		}

		// Token: 0x0600906D RID: 36973 RVA: 0x0015A64F File Offset: 0x0015884F
		public void Setup([TupleElementNames(new string[]
		{
			"id",
			"color"
		})] List<ValueTuple<string, Color>> skills)
		{
			Utils.ShowCachedViews<ValueTuple<string, Color>, Toggle>(this.template, skills, this.toggles, delegate(Toggle toggle, [TupleElementNames(new string[]
			{
				"id",
				"color"
			})] ValueTuple<string, Color> data)
			{
				toggle.name = data.Item1;
				toggle.onValueChanged.RemoveAllListeners();
				toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleChange));
				this.SetUpItem(data.Item1, data.Item2, toggle);
			});
		}

		// Token: 0x0600906E RID: 36974 RVA: 0x0015A670 File Offset: 0x00158870
		public void SetUpItem(string id, Color color, Toggle toggle = null)
		{
			if (toggle == null)
			{
				toggle = this.toggles.FirstOrDefault((Toggle x) => x.name == id);
			}
			if (toggle != null)
			{
				TextMeshProUGUI componentInChildren = toggle.GetComponentInChildren<TextMeshProUGUI>();
				componentInChildren.SafeText(id);
				componentInChildren.color = color;
			}
		}

		// Token: 0x0600906F RID: 36975 RVA: 0x0015A6D0 File Offset: 0x001588D0
		private void OnToggleChange(bool isOn)
		{
			if (!isOn)
			{
				return;
			}
			Toggle toggle = this.toggles.First((Toggle x) => x.isOn);
			StringUnityEvent stringUnityEvent = this.onValueChange;
			if (stringUnityEvent == null)
			{
				return;
			}
			stringUnityEvent.Invoke(toggle.name);
		}

		// Token: 0x06009070 RID: 36976 RVA: 0x0015A724 File Offset: 0x00158924
		private void Update()
		{
			if (Input.GetKeyUp(KeyCode.DownArrow))
			{
				for (int i = 0; i < this.toggles.Count - 1; i++)
				{
					if (this.toggles[i].isOn)
					{
						this.toggles[i + 1].isOn = true;
						return;
					}
				}
				return;
			}
			if (Input.GetKeyUp(KeyCode.UpArrow))
			{
				for (int j = 1; j < this.toggles.Count; j++)
				{
					if (this.toggles[j].isOn)
					{
						this.toggles[j - 1].isOn = true;
						return;
					}
				}
			}
		}

		// Token: 0x04004656 RID: 18006
		public StringUnityEvent onValueChange;

		// Token: 0x04004657 RID: 18007
		public Toggle template;

		// Token: 0x04004658 RID: 18008
		public readonly List<Toggle> toggles = new List<Toggle>();
	}
}
