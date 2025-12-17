using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B0A RID: 2826
	public class AxieFilterByCollectionView : IAxieFilterView
	{
		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x0600691E RID: 26910 RVA: 0x000DA12B File Offset: 0x000D832B
		public RectTransform TFCollection
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(0);
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x0600691F RID: 26911 RVA: 0x000DA139 File Offset: 0x000D8339
		public ComponentLinker PrefabCollection
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(1);
			}
		}

		// Token: 0x06006920 RID: 26912 RVA: 0x000DA147 File Offset: 0x000D8347
		public AxieFilterByCollectionView(ComponentLinker linker, DataFilter<AxieData> filter)
		{
			this._linker = linker;
			this._filter = filter;
		}

		// Token: 0x06006921 RID: 26913 RVA: 0x000DA168 File Offset: 0x000D8368
		public void Init()
		{
			this._filter.EnsureRule<AxieFilterByCollection>();
			AxieFilterByCollectionView.CheckboxCollection checkboxCollection = new AxieFilterByCollectionView.CheckboxCollection(UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabCollection, this.TFCollection), "");
			checkboxCollection.Text.SafeText(I2L.all_collection);
			checkboxCollection.Image.SafeActive(false);
			checkboxCollection.Toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggle_All));
			this._checkboxCollections.Add(AxieFilterByCollection.TAG_ALL, checkboxCollection);
			using (List<string>.Enumerator enumerator = AxieFilterByCollection.sListCollectibleTags.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string tag = enumerator.Current;
					AxieFilterByCollectionView.CheckboxCollection checkboxCollection2 = new AxieFilterByCollectionView.CheckboxCollection(UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabCollection, this.TFCollection), tag);
					checkboxCollection2.Toggle.onValueChanged.AddListener(delegate(bool _)
					{
						this.OnToggleCollectionChange(tag);
					});
					this._checkboxCollections.Add(tag, checkboxCollection2);
				}
			}
			this.HideXmas2019();
			this.HideNightmareShiny();
			this.PrefabCollection.gameObject.SetActive(false);
		}

		// Token: 0x06006922 RID: 26914 RVA: 0x000DA2A0 File Offset: 0x000D84A0
		private void HideXmas2019()
		{
			this._checkboxCollections["Xmas2019"].Toggle.gameObject.SetActive(false);
			this._checkboxCollections["Xmas2018"].Toggle.onValueChanged.AddListener(delegate(bool _)
			{
				this._checkboxCollections["Xmas2019"].Toggle.SetIsOnWithoutNotify(this._checkboxCollections["Xmas2018"].Toggle.isOn);
				this.OnToggleCollectionChange("Xmas2019");
			});
		}

		// Token: 0x06006923 RID: 26915 RVA: 0x000DA2F8 File Offset: 0x000D84F8
		private void HideNightmareShiny()
		{
			this._checkboxCollections["NightmareShiny"].Toggle.gameObject.SetActive(false);
			this._checkboxCollections["Shiny2022"].Toggle.onValueChanged.AddListener(delegate(bool _)
			{
				this._checkboxCollections["NightmareShiny"].Toggle.SetIsOnWithoutNotify(this._checkboxCollections["Shiny2022"].Toggle.isOn);
				this.OnToggleCollectionChange("NightmareShiny");
			});
		}

		// Token: 0x06006924 RID: 26916 RVA: 0x000DA350 File Offset: 0x000D8550
		public void UpdateView()
		{
			AxieFilterByCollection ruleAndModify = this._filter.GetRuleAndModify<AxieFilterByCollection>();
			foreach (KeyValuePair<string, AxieFilterByCollectionView.CheckboxCollection> keyValuePair in this._checkboxCollections)
			{
				keyValuePair.Value.Toggle.SetIsOnWithoutNotify(ruleAndModify.tags.Contains(keyValuePair.Key));
			}
		}

		// Token: 0x06006925 RID: 26917 RVA: 0x000DA3CC File Offset: 0x000D85CC
		private void OnToggleCollectionChange(string tag)
		{
			bool isOnWithoutNotify = this._checkboxCollections.Values.All((AxieFilterByCollectionView.CheckboxCollection chk) => !chk.Toggle.isOn);
			this._checkboxCollections[AxieFilterByCollection.TAG_ALL].Toggle.SetIsOnWithoutNotify(isOnWithoutNotify);
			this.UpdateToggleInteractable();
			this.UpdateDataFilter();
			this._filter.Apply();
		}

		// Token: 0x06006926 RID: 26918 RVA: 0x000DA43C File Offset: 0x000D863C
		private void OnToggle_All(bool isOn)
		{
			this._checkboxCollections.Values.ForEach(delegate(AxieFilterByCollectionView.CheckboxCollection chk)
			{
				chk.Toggle.SetIsOnWithoutNotify(false);
			});
			this._checkboxCollections[AxieFilterByCollection.TAG_ALL].Toggle.SetIsOnWithoutNotify(true);
			this.UpdateToggleInteractable();
			this.UpdateDataFilter();
			this._filter.Apply();
		}

		// Token: 0x06006927 RID: 26919 RVA: 0x000DA4AC File Offset: 0x000D86AC
		private void UpdateToggleInteractable()
		{
			AxieFilterByCollectionView.CheckboxCollection checkboxCollection = this._checkboxCollections[AxieFilterByCollection.TAG_ALL];
			checkboxCollection.Toggle.interactable = !checkboxCollection.Toggle.isOn;
		}

		// Token: 0x06006928 RID: 26920 RVA: 0x000DA4E4 File Offset: 0x000D86E4
		private void UpdateDataFilter()
		{
			AxieFilterByCollection ruleAndModify = this._filter.GetRuleAndModify<AxieFilterByCollection>();
			ruleAndModify.tags.Clear();
			foreach (KeyValuePair<string, AxieFilterByCollectionView.CheckboxCollection> keyValuePair in this._checkboxCollections)
			{
				string text;
				AxieFilterByCollectionView.CheckboxCollection checkboxCollection;
				keyValuePair.Deconstruct(out text, out checkboxCollection);
				string item = text;
				if (checkboxCollection.Toggle.isOn)
				{
					ruleAndModify.tags.Add(item);
				}
			}
		}

		// Token: 0x06006929 RID: 26921 RVA: 0x000DA570 File Offset: 0x000D8770
		public void Clear()
		{
			this._filter.RemoveRule<AxieFilterByCollection>();
			this._filter.GetRuleAndModify<AxieFilterByCollection>();
		}

		// Token: 0x0600692A RID: 26922 RVA: 0x000DA589 File Offset: 0x000D8789
		public bool IsDirty()
		{
			return this._filter.GetRuleAndModify<AxieFilterByCollection>().tags.Count != AxieFilterByCollection.sListCollectibleTags.Count;
		}

		// Token: 0x040029DD RID: 10717
		private readonly ComponentLinker _linker;

		// Token: 0x040029DE RID: 10718
		private readonly DataFilter<AxieData> _filter;

		// Token: 0x040029DF RID: 10719
		private Dictionary<string, AxieFilterByCollectionView.CheckboxCollection> _checkboxCollections = new Dictionary<string, AxieFilterByCollectionView.CheckboxCollection>();

		// Token: 0x02000B0B RID: 2827
		private class CheckboxCollection
		{
			// Token: 0x170011EB RID: 4587
			// (get) Token: 0x0600692D RID: 26925 RVA: 0x000DA648 File Offset: 0x000D8848
			public Toggle Toggle
			{
				get
				{
					return this._linker.UnsafeGet<Toggle>(0);
				}
			}

			// Token: 0x170011EC RID: 4588
			// (get) Token: 0x0600692E RID: 26926 RVA: 0x000DA656 File Offset: 0x000D8856
			public Image Image
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x170011ED RID: 4589
			// (get) Token: 0x0600692F RID: 26927 RVA: 0x000DA664 File Offset: 0x000D8864
			public TextMeshProUGUI Text
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x06006930 RID: 26928 RVA: 0x000DA674 File Offset: 0x000D8874
			public CheckboxCollection(ComponentLinker linker, string tag)
			{
				this._linker = linker;
				this.Text.gameObject.SetActive(false);
				if (tag == string.Empty)
				{
					this.Text.text = "None";
					this.Image.gameObject.SetActive(false);
					this.Text.gameObject.SetActive(true);
					return;
				}
				AssetDB instance = Locator<AssetDB>.Instance;
				this.Image.sprite = instance.Get<Sprite>("collectible-tag/" + tag);
			}

			// Token: 0x040029E0 RID: 10720
			private ComponentLinker _linker;
		}
	}
}
