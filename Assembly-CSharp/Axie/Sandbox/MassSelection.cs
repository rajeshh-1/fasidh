using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Sandbox
{
	// Token: 0x02001331 RID: 4913
	public class MassSelection : MonoBehaviour
	{
		// Token: 0x17001879 RID: 6265
		// (get) Token: 0x06008F43 RID: 36675 RVA: 0x00155E54 File Offset: 0x00154054
		// (set) Token: 0x06008F44 RID: 36676 RVA: 0x00155E8D File Offset: 0x0015408D
		public string singleValue
		{
			get
			{
				return this.text.text.Split(';', StringSplitOptions.None).FirstOrDefault((string x) => !string.IsNullOrEmpty(x));
			}
			set
			{
				this.text.text = value;
			}
		}

		// Token: 0x1700187A RID: 6266
		// (get) Token: 0x06008F45 RID: 36677 RVA: 0x00155E9C File Offset: 0x0015409C
		// (set) Token: 0x06008F46 RID: 36678 RVA: 0x00155ED6 File Offset: 0x001540D6
		public List<string> values
		{
			get
			{
				string text = this.text.text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					return text.Split(';', StringSplitOptions.None).ToList<string>();
				}
				return new List<string>();
			}
			set
			{
				this.text.text = string.Join(";", value);
			}
		}

		// Token: 0x06008F47 RID: 36679 RVA: 0x00155EF0 File Offset: 0x001540F0
		public void OnClick()
		{
			UnitySingleton<UIManager>.instance.Show("MassSelectionDialog", LayerType.Popup, ViewTransitionType.Active, null, new MassSelectionDialog.ViewData
			{
				multiple = this.multiple,
				options = this.options,
				selectedOptions = this.values,
				onSubmit = new Action<List<string>>(this.CallbackSubmit)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008F48 RID: 36680 RVA: 0x00155F57 File Offset: 0x00154157
		private void CallbackSubmit(List<string> list)
		{
			this.text.text = string.Join(";", list);
			UnityEvent<List<string>> unityEvent = this.onValuesChange;
			if (unityEvent != null)
			{
				unityEvent.Invoke(list);
			}
			UnityEvent<string> unityEvent2 = this.onSingleValueChange;
			if (unityEvent2 == null)
			{
				return;
			}
			unityEvent2.Invoke(list.FirstOrDefault<string>());
		}

		// Token: 0x040044F4 RID: 17652
		[SerializeField]
		private TextMeshProUGUI text;

		// Token: 0x040044F5 RID: 17653
		public bool multiple;

		// Token: 0x040044F6 RID: 17654
		public List<string> options = new List<string>();

		// Token: 0x040044F7 RID: 17655
		public UnityEvent<List<string>> onValuesChange;

		// Token: 0x040044F8 RID: 17656
		public UnityEvent<string> onSingleValueChange;
	}
}
