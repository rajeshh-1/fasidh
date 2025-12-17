using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UIManagement;

namespace Axie.Sandbox
{
	// Token: 0x02001338 RID: 4920
	public class MultipleFieldDialog : BaseUIView
	{
		// Token: 0x06008F62 RID: 36706 RVA: 0x00156389 File Offset: 0x00154589
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as MultipleFieldDialog.ViewData);
		}

		// Token: 0x06008F63 RID: 36707 RVA: 0x00156398 File Offset: 0x00154598
		protected override void OnShown()
		{
			this.title.SafeText(this.viewData.title);
			Utils.ShowCachedViews<KeyValuePair<string, object>, InputField>(this.prefab, this.viewData.values.ToList<KeyValuePair<string, object>>(), this.fields, delegate(InputField field, KeyValuePair<string, object> pair)
			{
				field.name = pair.Key;
				field.label.SafeText(pair.Key);
				field.selection.SafeActive(pair.Value is MassSelectionDialog.ViewData);
				field.input.SafeActive(!(pair.Value is MassSelectionDialog.ViewData));
				MassSelectionDialog.ViewData viewData = pair.Value as MassSelectionDialog.ViewData;
				if (viewData != null)
				{
					field.selection.multiple = viewData.multiple;
					field.selection.options = viewData.options;
					field.selection.values = viewData.selectedOptions;
					field.selection.onValuesChange.RemoveAllListeners();
					field.selection.onSingleValueChange.RemoveAllListeners();
					return;
				}
				field.input.SafeText(pair.Value);
			});
		}

		// Token: 0x06008F64 RID: 36708 RVA: 0x001563FC File Offset: 0x001545FC
		public void OnSubmit()
		{
			Dictionary<string, object> obj = (from x in this.fields
			where x.gameObject.activeInHierarchy
			select x).ToDictionary((InputField x) => x.label.text, new Func<InputField, object>(MultipleFieldDialog.GetValueOfCell));
			MultipleFieldDialog.ViewData viewData = this.viewData;
			if (viewData != null)
			{
				Action<Dictionary<string, object>> onSubmit = viewData.onSubmit;
				if (onSubmit != null)
				{
					onSubmit(obj);
				}
			}
			this.Hide();
		}

		// Token: 0x06008F65 RID: 36709 RVA: 0x00156487 File Offset: 0x00154687
		private static object GetValueOfCell(InputField field)
		{
			if (field.selection.gameObject.activeInHierarchy)
			{
				return field.selection.values;
			}
			return field.input.text;
		}

		// Token: 0x0400450F RID: 17679
		private MultipleFieldDialog.ViewData viewData;

		// Token: 0x04004510 RID: 17680
		public TextMeshProUGUI title;

		// Token: 0x04004511 RID: 17681
		public InputField prefab;

		// Token: 0x04004512 RID: 17682
		public List<InputField> fields = new List<InputField>();

		// Token: 0x02001339 RID: 4921
		public class ViewData
		{
			// Token: 0x04004513 RID: 17683
			public string title;

			// Token: 0x04004514 RID: 17684
			public Dictionary<string, object> values = new Dictionary<string, object>();

			// Token: 0x04004515 RID: 17685
			public Action<Dictionary<string, object>> onSubmit;
		}
	}
}
