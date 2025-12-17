using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B07 RID: 2823
	public class AxieFilterByClassView : IAxieFilterView
	{
		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06006909 RID: 26889 RVA: 0x000D9C42 File Offset: 0x000D7E42
		public RectTransform TFAxieClass
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(0);
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x0600690A RID: 26890 RVA: 0x000D9C50 File Offset: 0x000D7E50
		public ComponentLinker PrefabAxieClass
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(1);
			}
		}

		// Token: 0x0600690B RID: 26891 RVA: 0x000D9C5E File Offset: 0x000D7E5E
		public AxieFilterByClassView(ComponentLinker linker, DataFilter<AxieData> filter)
		{
			this._linker = linker;
			this._filter = filter;
		}

		// Token: 0x0600690C RID: 26892 RVA: 0x000D9C80 File Offset: 0x000D7E80
		public void Init()
		{
			AxieFilterByClassView.CheckboxClass checkboxClass = new AxieFilterByClassView.CheckboxClass(UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabAxieClass, this.TFAxieClass), AxieClass.None, true);
			checkboxClass.Image.SafeActive(false);
			checkboxClass.Text.SafeText(I2L.all_class);
			checkboxClass.Toggle.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnAllClassClicked();
			});
			this._classCheckboxes[AxieClass.None] = checkboxClass;
			foreach (object obj in Enum.GetValues(typeof(AxieClass)))
			{
				AxieClass axieClass = (AxieClass)obj;
				if (axieClass != AxieClass.None)
				{
					checkboxClass = new AxieFilterByClassView.CheckboxClass(UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabAxieClass, this.TFAxieClass), axieClass, false);
					checkboxClass.Toggle.onValueChanged.AddListener(delegate(bool _)
					{
						this.OnClassClicked();
					});
					this._classCheckboxes[axieClass] = checkboxClass;
				}
			}
			this.PrefabAxieClass.gameObject.SetActive(false);
		}

		// Token: 0x0600690D RID: 26893 RVA: 0x000D9D94 File Offset: 0x000D7F94
		public void UpdateView()
		{
			AxieFilterByClass axieFilterByClass = this._filter.EnsureRule<AxieFilterByClass>();
			foreach (KeyValuePair<AxieClass, AxieFilterByClassView.CheckboxClass> keyValuePair in this._classCheckboxes)
			{
				keyValuePair.Value.Toggle.SetIsOnWithoutNotify(axieFilterByClass.classes.Contains(keyValuePair.Key));
			}
			this.UpdateToggleAllClassInteractable();
		}

		// Token: 0x0600690E RID: 26894 RVA: 0x000D9E18 File Offset: 0x000D8018
		private void UpdateDataFilter()
		{
			AxieFilterByClass ruleAndModify = this._filter.GetRuleAndModify<AxieFilterByClass>();
			ruleAndModify.classes.Clear();
			foreach (KeyValuePair<AxieClass, AxieFilterByClassView.CheckboxClass> keyValuePair in this._classCheckboxes)
			{
				if (keyValuePair.Value.Toggle.isOn)
				{
					ruleAndModify.classes.Add(keyValuePair.Key);
				}
			}
		}

		// Token: 0x0600690F RID: 26895 RVA: 0x000D9EA4 File Offset: 0x000D80A4
		private void UpdateToggleAllClassInteractable()
		{
			AxieFilterByClassView.CheckboxClass checkboxClass = this._classCheckboxes[AxieClass.None];
			checkboxClass.Toggle.interactable = !checkboxClass.Toggle.isOn;
		}

		// Token: 0x06006910 RID: 26896 RVA: 0x000D9ED8 File Offset: 0x000D80D8
		private void OnClassClicked()
		{
			bool isOnWithoutNotify = this._classCheckboxes.Values.All((AxieFilterByClassView.CheckboxClass checkbox) => !checkbox.Toggle.isOn);
			this._classCheckboxes[AxieClass.None].Toggle.SetIsOnWithoutNotify(isOnWithoutNotify);
			this.UpdateToggleAllClassInteractable();
			this.UpdateDataFilter();
			this._filter.Apply();
		}

		// Token: 0x06006911 RID: 26897 RVA: 0x000D9F48 File Offset: 0x000D8148
		private void OnAllClassClicked()
		{
			if (!this._classCheckboxes[AxieClass.None].Toggle.isOn)
			{
				return;
			}
			this._classCheckboxes.Values.ForEach(delegate(AxieFilterByClassView.CheckboxClass checkbox)
			{
				checkbox.Toggle.SetIsOnWithoutNotify(false);
			});
			this._classCheckboxes[AxieClass.None].Toggle.SetIsOnWithoutNotify(true);
			this.UpdateToggleAllClassInteractable();
			this.UpdateDataFilter();
			this._filter.Apply();
		}

		// Token: 0x06006912 RID: 26898 RVA: 0x000D9FCF File Offset: 0x000D81CF
		public void Clear()
		{
			this._filter.RemoveRule<AxieFilterByClass>();
			this._filter.GetRuleAndModify<AxieFilterByClass>();
		}

		// Token: 0x06006913 RID: 26899 RVA: 0x000D9FE8 File Offset: 0x000D81E8
		public bool IsDirty()
		{
			HashSet<AxieClass> classes = this._filter.EnsureRule<AxieFilterByClass>().classes;
			return classes.Count != 1 || classes.First<AxieClass>() != AxieClass.None;
		}

		// Token: 0x040029D5 RID: 10709
		private readonly ComponentLinker _linker;

		// Token: 0x040029D6 RID: 10710
		private readonly DataFilter<AxieData> _filter;

		// Token: 0x040029D7 RID: 10711
		private Dictionary<AxieClass, AxieFilterByClassView.CheckboxClass> _classCheckboxes = new Dictionary<AxieClass, AxieFilterByClassView.CheckboxClass>();

		// Token: 0x02000B08 RID: 2824
		private class CheckboxClass
		{
			// Token: 0x170011E6 RID: 4582
			// (get) Token: 0x06006916 RID: 26902 RVA: 0x000DA02E File Offset: 0x000D822E
			public Toggle Toggle
			{
				get
				{
					return this._linker.UnsafeGet<Toggle>(0);
				}
			}

			// Token: 0x170011E7 RID: 4583
			// (get) Token: 0x06006917 RID: 26903 RVA: 0x000DA03C File Offset: 0x000D823C
			public Image Image
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x170011E8 RID: 4584
			// (get) Token: 0x06006918 RID: 26904 RVA: 0x000DA04A File Offset: 0x000D824A
			public TMP_Text Text
			{
				get
				{
					return this._linker.UnsafeGet<TMP_Text>(2);
				}
			}

			// Token: 0x06006919 RID: 26905 RVA: 0x000DA058 File Offset: 0x000D8258
			public CheckboxClass(ComponentLinker linker, AxieClass cls, bool isOn = true)
			{
				this._linker = linker;
				this._class = cls;
				this.Image.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", cls)));
				string text = (cls != AxieClass.None) ? I2L.SafeGet("class_" + cls.ToString().ToLower(), "class_" + cls.ToString().ToLower(), null) : I2L.neutral;
				this.Text.SafeText(text);
				this.Toggle.isOn = isOn;
			}

			// Token: 0x040029D8 RID: 10712
			private ComponentLinker _linker;

			// Token: 0x040029D9 RID: 10713
			private AxieClass _class;
		}
	}
}
