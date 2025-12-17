using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Home.UpgradeAxie;
using UIManagement;
using UnityEngine;

namespace Axie.Evolution
{
	// Token: 0x0200131B RID: 4891
	public class AxieEvolutionResult : BaseUIView
	{
		// Token: 0x06008EC5 RID: 36549 RVA: 0x00153CBD File Offset: 0x00151EBD
		private void Awake()
		{
			this.statItemRef.gameObject.SetActive(false);
		}

		// Token: 0x06008EC6 RID: 36550 RVA: 0x00153CD0 File Offset: 0x00151ED0
		protected override void OnBeforeShow(object initData)
		{
			AxieEvolutionResult.ViewData viewData = initData as AxieEvolutionResult.ViewData;
			if (viewData != null)
			{
				this.viewData = viewData;
			}
			this.Init();
		}

		// Token: 0x06008EC7 RID: 36551 RVA: 0x00153CF4 File Offset: 0x00151EF4
		private void Init()
		{
			this.card.gameObject.SafeActive(this.viewData.type == AxieEvolutionResult.Type.Upgrade);
			this.spineRenderer.gameObject.SafeActive(this.viewData.type == AxieEvolutionResult.Type.Awaken);
			if (this.viewData.type == AxieEvolutionResult.Type.Upgrade)
			{
				Utils.FillCard(this.viewData.axieData, this.viewData.axieConfig, this.viewData.cardInfo, this.card, 0);
			}
			else
			{
				AxieData axieData = this.viewData.axieData;
				this.spineRenderer.RenderAsync(axieData);
			}
			this.statItems.DestroyChildren<StatItem>();
			if (this.viewData.stats.Count > 0)
			{
				foreach (ValueTuple<StatType, int, int> valueTuple in this.viewData.stats)
				{
					StatItem item = this.statItemRef.CreateInstance(this.statItemRef.transform.parent, false, true);
					StatItem item3 = item;
					string statName = valueTuple.Item1.ToString();
					int item2 = valueTuple.Item3;
					item3.SetData(statName, item2.ToString());
					this.statItems.Add(item);
					string path = "item/" + valueTuple.Item1.ToString().ToLower() + ".png";
					UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(path, delegate(string s, Sprite sprite)
					{
						item.SetIcon(sprite);
						if (sprite == null)
						{
							Debug.LogWarning("Image is not found, path: " + path);
						}
					}, null);
				}
			}
		}

		// Token: 0x0400448C RID: 17548
		[SerializeField]
		private SpineRenderer spineRenderer;

		// Token: 0x0400448D RID: 17549
		[SerializeField]
		private CommonCard card;

		// Token: 0x0400448E RID: 17550
		[SerializeField]
		private StatItem statItemRef;

		// Token: 0x0400448F RID: 17551
		private AxieEvolutionResult.ViewData viewData;

		// Token: 0x04004490 RID: 17552
		private List<StatItem> statItems = new List<StatItem>();

		// Token: 0x0200131C RID: 4892
		public enum Type
		{
			// Token: 0x04004492 RID: 17554
			Upgrade,
			// Token: 0x04004493 RID: 17555
			Awaken
		}

		// Token: 0x0200131D RID: 4893
		public class ViewData
		{
			// Token: 0x04004494 RID: 17556
			public AxieData axieData;

			// Token: 0x04004495 RID: 17557
			public AxieConfig axieConfig;

			// Token: 0x04004496 RID: 17558
			public CardInfo cardInfo;

			// Token: 0x04004497 RID: 17559
			public AxieEvolutionResult.Type type;

			// Token: 0x04004498 RID: 17560
			[TupleElementNames(new string[]
			{
				"type",
				"curValue",
				"newValue"
			})]
			public List<ValueTuple<StatType, int, int>> stats = new List<ValueTuple<StatType, int, int>>();
		}
	}
}
