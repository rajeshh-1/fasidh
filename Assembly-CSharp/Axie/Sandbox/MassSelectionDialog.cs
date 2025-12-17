using System;
using System.Collections.Generic;
using System.Linq;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie.Sandbox
{
	// Token: 0x02001333 RID: 4915
	public class MassSelectionDialog : BaseUIView
	{
		// Token: 0x06008F4D RID: 36685 RVA: 0x00155FC1 File Offset: 0x001541C1
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as MassSelectionDialog.ViewData);
			this.searchField.SetTextWithoutNotify(string.Empty);
		}

		// Token: 0x06008F4E RID: 36686 RVA: 0x00155FDF File Offset: 0x001541DF
		protected override void OnShown()
		{
			this.ApplyFilter();
			EventSystem.current.SetSelectedGameObject(this.searchField.gameObject);
		}

		// Token: 0x06008F4F RID: 36687 RVA: 0x00155FFC File Offset: 0x001541FC
		public void ApplyFilter()
		{
			List<string> list = new List<string>(this.viewData.options);
			list.Sort();
			string keyword = this.searchField.text.Trim().ToLower();
			if (!string.IsNullOrEmpty(keyword))
			{
				list.RemoveAll(delegate(string x)
				{
					string text = x.ToLower();
					return !keyword.Contains(text) && !text.Contains(keyword);
				});
			}
			this.toggles.ForEach(delegate(Toggle x)
			{
				x.onValueChanged.RemoveAllListeners();
				x.SetIsOnWithoutNotify(false);
			});
			Utils.ShowCachedViews<string, Toggle>(this.prefab, list, this.toggles, delegate(Toggle toggle, string s)
			{
				toggle.GetComponentInChildren<TextMeshProUGUI>().SafeText(s);
				toggle.isOn = (this.viewData.selectedOptions != null && this.viewData.selectedOptions.Contains(s));
				toggle.onValueChanged.RemoveAllListeners();
				toggle.onValueChanged.AddListener(delegate(bool isOn)
				{
					this.OnToggleValueChange(toggle, isOn);
				});
			});
		}

		// Token: 0x06008F50 RID: 36688 RVA: 0x001560B0 File Offset: 0x001542B0
		private void OnToggleValueChange(Toggle toggle, bool isOn)
		{
			if (!this.viewData.multiple && isOn)
			{
				foreach (Toggle toggle2 in this.toggles)
				{
					if (!(toggle2 == toggle))
					{
						toggle2.SetIsOnWithoutNotify(false);
					}
				}
				this.OnSubmit();
			}
		}

		// Token: 0x06008F51 RID: 36689 RVA: 0x00156124 File Offset: 0x00154324
		[Button]
		public void OnSubmit()
		{
			List<string> obj = (from x in this.toggles
			where x.gameObject.activeInHierarchy
			where x.isOn
			select x.GetComponentInChildren<TextMeshProUGUI>() into x
			where x != null
			select x.text).ToList<string>();
			MassSelectionDialog.ViewData viewData = this.viewData;
			if (viewData != null)
			{
				Action<List<string>> onSubmit = viewData.onSubmit;
				if (onSubmit != null)
				{
					onSubmit(obj);
				}
			}
			this.Hide();
		}

		// Token: 0x06008F52 RID: 36690 RVA: 0x00156214 File Offset: 0x00154414
		[Button]
		public void OnCancel()
		{
			MassSelectionDialog.ViewData viewData = this.viewData;
			if (viewData != null)
			{
				Action onCancel = viewData.onCancel;
				if (onCancel != null)
				{
					onCancel();
				}
			}
			this.Hide();
		}

		// Token: 0x040044FB RID: 17659
		public TMP_InputField searchField;

		// Token: 0x040044FC RID: 17660
		public Toggle prefab;

		// Token: 0x040044FD RID: 17661
		public List<Toggle> toggles = new List<Toggle>();

		// Token: 0x040044FE RID: 17662
		private MassSelectionDialog.ViewData viewData;

		// Token: 0x02001334 RID: 4916
		public class ViewData
		{
			// Token: 0x040044FF RID: 17663
			public bool multiple;

			// Token: 0x04004500 RID: 17664
			public List<string> options = new List<string>();

			// Token: 0x04004501 RID: 17665
			public List<string> selectedOptions = new List<string>();

			// Token: 0x04004502 RID: 17666
			public Action<List<string>> onSubmit;

			// Token: 0x04004503 RID: 17667
			public Action onCancel;
		}
	}
}
