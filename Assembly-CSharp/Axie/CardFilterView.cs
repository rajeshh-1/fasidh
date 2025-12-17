using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000B68 RID: 2920
	public class CardFilterView : BaseUIView
	{
		// Token: 0x06006B7D RID: 27517 RVA: 0x000E1BC0 File Offset: 0x000DFDC0
		private void SetupFilterFirstTime(List<string> attributes)
		{
			this.isFirstTime = false;
			AbilityCardFilterParams cardFilterParam = ClientData.CommonData.cardFilterParam;
			List<AxieClass> axieClasses = GameDefines.AxieClasses;
			int num = 0;
			while (num < this.classCheckboxs.Count && num < axieClasses.Count)
			{
				this.classCheckboxs[num].SetIsOnWithoutNotify(cardFilterParam.classes != null && cardFilterParam.classes.Contains(axieClasses[num]));
				num++;
			}
			List<PartType> axieParts = GameDefines.AxieParts;
			int num2 = 0;
			while (num2 < this.partCheckboxs.Count && num2 < axieParts.Count)
			{
				this.partCheckboxs[num2].SetIsOnWithoutNotify(cardFilterParam.parts != null && cardFilterParam.parts.Contains(axieParts[num2]));
				num2++;
			}
			int num3 = 0;
			while (num3 < this.cardAttributeCheckboxs.Count && num3 < attributes.Count)
			{
				this.cardAttributeCheckboxs[num3].SetIsOnWithoutNotify(cardFilterParam.attributes != null && cardFilterParam.attributes.Contains(attributes[num3]));
				num3++;
			}
		}

		// Token: 0x06006B7E RID: 27518 RVA: 0x000E1CE0 File Offset: 0x000DFEE0
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this.isFilterChange = false;
			int i = 0;
			List<AxieClass> axieClasses = GameDefines.AxieClasses;
			while (i < this.classCheckboxs.Count)
			{
				if (i >= axieClasses.Count)
				{
					break;
				}
				ClassCheckbox classCheckbox = this.classCheckboxs[i];
				classCheckbox.SafeActive(true);
				classCheckbox.Setup(axieClasses[i], classCheckbox.isOn);
				classCheckbox.OnChanged.RemoveListener(new UnityAction<bool>(this.OnToggleChange));
				classCheckbox.OnChanged.AddListener(new UnityAction<bool>(this.OnToggleChange));
				i++;
			}
			while (i < this.classCheckboxs.Count)
			{
				this.classCheckboxs[i].SafeActive(false);
				i++;
			}
			i = 0;
			string[] axiePartNames = GameDefines.AxiePartNames;
			while (i < this.partCheckboxs.Count)
			{
				if (i >= axiePartNames.Length)
				{
					break;
				}
				string text = axiePartNames[i];
				string txtDisplay = I2L.SafeGet("part." + text, text, null);
				CommonCheckbox commonCheckbox = this.partCheckboxs[i];
				commonCheckbox.SafeActive(true);
				commonCheckbox.SetInfo(text, txtDisplay, commonCheckbox.isOn);
				commonCheckbox.icon.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part/{0}_{1}.png", PartLevel.Golden, text));
				commonCheckbox.OnChanged.RemoveListener(new UnityAction<bool>(this.OnToggleChange));
				commonCheckbox.OnChanged.AddListener(new UnityAction<bool>(this.OnToggleChange));
				i++;
			}
			while (i < this.partCheckboxs.Count)
			{
				this.partCheckboxs[i].SafeActive(false);
				i++;
			}
			List<string> displayableAttributes = GameDefines.DisplayableAttributes;
			displayableAttributes.Remove("Unplayable");
			Dictionary<string, Sprite> attributeSpritesDict = new Dictionary<string, Sprite>();
			for (int j = 0; j < displayableAttributes.Count; j++)
			{
				string attributeStr = displayableAttributes[j].SnakeCase().Split('_', StringSplitOptions.None)[0].ToTitleCase();
				if (!attributeSpritesDict.ContainsKey(attributeStr))
				{
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync("card-tag/" + displayableAttributes[j] + ".png", delegate(string _, Sprite sprite)
					{
						if (sprite != null)
						{
							attributeSpritesDict.Add(attributeStr, sprite);
						}
					}, null);
				}
			}
			i = 0;
			using (Dictionary<string, Sprite>.Enumerator enumerator = attributeSpritesDict.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, Sprite> keyValuePair = enumerator.Current;
					if (i < this.cardAttributeCheckboxs.Count)
					{
						string key = keyValuePair.Key;
						string txtDisplay2 = I2L.SafeGet("CardTag/card.tag." + key, key, null);
						CommonCheckbox commonCheckbox2 = this.cardAttributeCheckboxs[i];
						commonCheckbox2.SafeActive(true);
						commonCheckbox2.SetInfo(key, txtDisplay2, commonCheckbox2.isOn);
						commonCheckbox2.icon.sprite = keyValuePair.Value;
						commonCheckbox2.OnChanged.RemoveListener(new UnityAction<bool>(this.OnToggleChange));
						commonCheckbox2.OnChanged.AddListener(new UnityAction<bool>(this.OnToggleChange));
						i++;
					}
				}
				goto IL_349;
			}
			IL_333:
			this.cardAttributeCheckboxs[i].SafeActive(false);
			i++;
			IL_349:
			if (i >= this.cardAttributeCheckboxs.Count)
			{
				if (this.isFirstTime)
				{
					this.SetupFilterFirstTime(new List<string>(attributeSpritesDict.Keys));
				}
				return;
			}
			goto IL_333;
		}

		// Token: 0x06006B7F RID: 27519 RVA: 0x000E2074 File Offset: 0x000E0274
		public void OnClickClearFilter()
		{
			for (int i = 0; i < this.classCheckboxs.Count; i++)
			{
				this.classCheckboxs[i].SetIsOnWithoutNotify(false);
			}
			for (int j = 0; j < this.partCheckboxs.Count; j++)
			{
				this.partCheckboxs[j].SetIsOnWithoutNotify(false);
			}
			for (int k = 0; k < this.cardAttributeCheckboxs.Count; k++)
			{
				this.cardAttributeCheckboxs[k].SetIsOnWithoutNotify(false);
			}
			this.OnFilterChange();
		}

		// Token: 0x06006B80 RID: 27520 RVA: 0x000E20FF File Offset: 0x000E02FF
		private void OnToggleChange(bool isActive)
		{
			this.OnFilterChange();
		}

		// Token: 0x06006B81 RID: 27521 RVA: 0x000E2108 File Offset: 0x000E0308
		public void OnFilterChange()
		{
			this.isFilterChange = true;
			AbilityCardFilterParams abilityCardFilterParams = new AbilityCardFilterParams();
			abilityCardFilterParams.classes = new List<AxieClass>();
			for (int i = 0; i < this.classCheckboxs.Count; i++)
			{
				if (this.classCheckboxs[i].isActiveAndEnabled && this.classCheckboxs[i].isOn)
				{
					abilityCardFilterParams.classes.Add(this.classCheckboxs[i].Class);
				}
			}
			abilityCardFilterParams.parts = new List<PartType>();
			for (int j = 0; j < this.partCheckboxs.Count; j++)
			{
				PartType item;
				if (this.partCheckboxs[j].isActiveAndEnabled && this.partCheckboxs[j].isOn && Enum.TryParse<PartType>((string)this.partCheckboxs[j].Data, true, out item))
				{
					abilityCardFilterParams.parts.Add(item);
				}
			}
			abilityCardFilterParams.attributes = new List<string>();
			for (int k = 0; k < this.cardAttributeCheckboxs.Count; k++)
			{
				if (this.cardAttributeCheckboxs[k].isActiveAndEnabled && this.cardAttributeCheckboxs[k].isOn)
				{
					abilityCardFilterParams.attributes.Add((string)this.cardAttributeCheckboxs[k].Data);
				}
			}
			UnityAction<AbilityCardFilterParams> onUpdateFilter = this.OnUpdateFilter;
			if (onUpdateFilter == null)
			{
				return;
			}
			onUpdateFilter(abilityCardFilterParams);
		}

		// Token: 0x06006B82 RID: 27522 RVA: 0x000E2278 File Offset: 0x000E0478
		public override void Hide()
		{
			base.Hide();
			UnityAction<bool> onHide = this.OnHide;
			if (onHide == null)
			{
				return;
			}
			onHide(this.isFilterChange);
		}

		// Token: 0x06006B83 RID: 27523 RVA: 0x000E2296 File Offset: 0x000E0496
		protected override void OnHided()
		{
			ClientData.CheckSave();
		}

		// Token: 0x06006B84 RID: 27524 RVA: 0x000E22A0 File Offset: 0x000E04A0
		public void OnCompleteFilter(ReadOnlyCollection<CardInfo> listAxieData)
		{
			this.totalCardsFoundTxt.SafeText(I2L.card_found.Replace("{number}", listAxieData.Count.ToString()));
		}

		// Token: 0x04002B39 RID: 11065
		[SerializeField]
		private TextMeshProUGUI totalCardsFoundTxt;

		// Token: 0x04002B3A RID: 11066
		[SerializeField]
		private List<ClassCheckbox> classCheckboxs;

		// Token: 0x04002B3B RID: 11067
		[SerializeField]
		private List<CommonCheckbox> partCheckboxs;

		// Token: 0x04002B3C RID: 11068
		[SerializeField]
		private List<CommonCheckbox> cardAttributeCheckboxs;

		// Token: 0x04002B3D RID: 11069
		public UnityAction<AbilityCardFilterParams> OnUpdateFilter;

		// Token: 0x04002B3E RID: 11070
		public UnityAction<bool> OnHide;

		// Token: 0x04002B3F RID: 11071
		private bool isFilterChange;

		// Token: 0x04002B40 RID: 11072
		private bool isFirstTime = true;
	}
}
