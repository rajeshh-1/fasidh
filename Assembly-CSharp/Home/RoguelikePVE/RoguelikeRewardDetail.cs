using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x02000123 RID: 291
	public class RoguelikeRewardDetail : BaseUIView
	{
		// Token: 0x0600083C RID: 2108 RVA: 0x00016878 File Offset: 0x00014A78
		public static void ShowPopup()
		{
			UnitySingleton<UIManager>.instance.Show("Roguelike/RoguelikeRewardDetail", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x000168A8 File Offset: 0x00014AA8
		private void Awake()
		{
			this.View.lineGroup0.SafeActive(false);
			this.View.lineGroup1.SafeActive(false);
			this.View.lineGroup2.SafeActive(false);
			this.View.levelItem.SafeActive(false);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000168FC File Offset: 0x00014AFC
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			IEnumerable<IGrouping<int, RoguelikeRewardInfo>> source = from e in Locators.DataSystem.Get<RoguelikeRewardInfos>(null)
			group e by e.level;
			this._dict = source.ToDictionary((IGrouping<int, RoguelikeRewardInfo> e) => e.Key, (IGrouping<int, RoguelikeRewardInfo> e) => e.ToList<RoguelikeRewardInfo>().SortAscBy((RoguelikeRewardInfo e) => e.node));
			this._levels.Set(this._dict.Keys);
			this.InitLevel(this._levels);
			if (this._levels.Count > 0)
			{
				this.SelectLevel(this._levels[0]);
			}
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x000169CC File Offset: 0x00014BCC
		private void InitLevel(List<int> levels)
		{
			this._levelItems.DestroyChildren(delegate(RoguelikeRewardDetail.LevelItem e)
			{
				UnityEngine.Object.Destroy(e.gameObject);
			});
			foreach (int level in levels)
			{
				GameObject gameObject = this.View.levelItem.CreateInstance(this.View.levelItem.parent, false);
				Button component = gameObject.GetComponent<Button>();
				Image component2 = gameObject.GetComponent<Image>();
				TMP_Text componentInChildren = gameObject.GetComponentInChildren<TMP_Text>();
				string text = I2L.SafeGet("level_param", null, null).Replace("{x}", level.ToString() ?? "");
				gameObject.SafeActive(true);
				RoguelikeRewardDetail.LevelItem levelItem = new RoguelikeRewardDetail.LevelItem
				{
					gameObject = gameObject,
					button = component,
					text = componentInChildren,
					background = component2,
					level = level
				};
				this._levelItems.Add(levelItem);
				componentInChildren.SafeText(text);
				component.SetClickListener(delegate
				{
					this.SelectLevel(levelItem.level);
				});
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00016B18 File Offset: 0x00014D18
		private void SelectLevel(int level)
		{
			foreach (RoguelikeRewardDetail.LevelItem levelItem in this._levelItems)
			{
				if (levelItem.level == level)
				{
					levelItem.background.SafeSprite(this._sprSelectedItemBG);
				}
				else
				{
					levelItem.background.SafeSprite(this._sprNormalItemBG);
				}
			}
			this._lines.DestroyChildren(delegate(RoguelikeRewardDetail.Line line)
			{
				UnityEngine.Object.Destroy(line.lineGroup0.gameObject);
				UnityEngine.Object.Destroy(line.lineGroup1.gameObject);
				UnityEngine.Object.Destroy(line.lineGroup2.gameObject);
			});
			List<RoguelikeRewardInfo> list;
			if (this._dict.TryGetValue(level, out list))
			{
				foreach (RoguelikeRewardInfo roguelikeRewardInfo in list)
				{
					RoguelikeRewardDetail.Line line2 = this.CreateLine();
					this._lines.Add(line2);
					line2.cellTexts[0].SafeText(roguelikeRewardInfo.node);
					line2.cellTexts[1].SafeText(roguelikeRewardInfo.axpStamina);
					line2.cellTexts[2].SafeText(roguelikeRewardInfo.ticketStamina);
					line2.cellTexts[3].SafeText(roguelikeRewardInfo.honorMedalStamina);
					line2.cellTexts[4].SafeText(roguelikeRewardInfo.axpNoStamina);
					line2.cellTexts[5].SafeText(roguelikeRewardInfo.ticketNoStamina);
					line2.cellTexts[6].SafeText(roguelikeRewardInfo.honorMedalNoStamina);
				}
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00016D0C File Offset: 0x00014F0C
		private RoguelikeRewardDetail.Line CreateLine()
		{
			RewardLine rewardLine = this.View.lineGroup0.CreateInstance(this.View.lineGroup0.transform.parent, false, true);
			RewardLine rewardLine2 = this.View.lineGroup1.CreateInstance(this.View.lineGroup1.transform.parent, false, true);
			RewardLine rewardLine3 = this.View.lineGroup2.CreateInstance(this.View.lineGroup2.transform.parent, false, true);
			rewardLine.SafeActive(true);
			rewardLine2.SafeActive(true);
			rewardLine3.SafeActive(true);
			RoguelikeRewardDetail.Line line = new RoguelikeRewardDetail.Line();
			line.lineGroup0 = rewardLine;
			line.lineGroup1 = rewardLine2;
			line.lineGroup2 = rewardLine3;
			line.InitCells();
			return line;
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x00016DC6 File Offset: 0x00014FC6
		public RoguelikeRewardDetail.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeRewardDetail.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040004B5 RID: 1205
		[SerializeField]
		private Sprite _sprNormalItemBG;

		// Token: 0x040004B6 RID: 1206
		[SerializeField]
		private Sprite _sprSelectedItemBG;

		// Token: 0x040004B7 RID: 1207
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040004B8 RID: 1208
		private List<RoguelikeRewardDetail.Line> _lines = new List<RoguelikeRewardDetail.Line>();

		// Token: 0x040004B9 RID: 1209
		private Dictionary<int, List<RoguelikeRewardInfo>> _dict;

		// Token: 0x040004BA RID: 1210
		private List<int> _levels = new List<int>();

		// Token: 0x040004BB RID: 1211
		private List<RoguelikeRewardDetail.LevelItem> _levelItems = new List<RoguelikeRewardDetail.LevelItem>();

		// Token: 0x040004BC RID: 1212
		private RoguelikeRewardDetail.LinkerView _view;

		// Token: 0x02000124 RID: 292
		private class Line
		{
			// Token: 0x06000844 RID: 2116 RVA: 0x00016E10 File Offset: 0x00015010
			public void InitCells()
			{
				List<RectTransform> list = new List<RectTransform>();
				list.AddRange(this.lineGroup0.Cells);
				list.AddRange(this.lineGroup1.Cells);
				list.AddRange(this.lineGroup2.Cells);
				foreach (RectTransform rectTransform in list)
				{
					TMP_Text componentInChildren = rectTransform.GetComponentInChildren<TMP_Text>();
					this.cellTexts.Add(componentInChildren);
				}
			}

			// Token: 0x040004BD RID: 1213
			public RewardLine lineGroup0;

			// Token: 0x040004BE RID: 1214
			public RewardLine lineGroup1;

			// Token: 0x040004BF RID: 1215
			public RewardLine lineGroup2;

			// Token: 0x040004C0 RID: 1216
			public List<TMP_Text> cellTexts = new List<TMP_Text>();
		}

		// Token: 0x02000125 RID: 293
		private class LevelItem
		{
			// Token: 0x040004C1 RID: 1217
			public GameObject gameObject;

			// Token: 0x040004C2 RID: 1218
			public TMP_Text text;

			// Token: 0x040004C3 RID: 1219
			public Button button;

			// Token: 0x040004C4 RID: 1220
			public Image background;

			// Token: 0x040004C5 RID: 1221
			public int level;
		}

		// Token: 0x02000126 RID: 294
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06000847 RID: 2119 RVA: 0x00016EB3 File Offset: 0x000150B3
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170003A9 RID: 937
			// (get) Token: 0x06000848 RID: 2120 RVA: 0x00016EC2 File Offset: 0x000150C2
			public RewardLine lineGroup0
			{
				get
				{
					return this._linker.UnsafeGet<RewardLine>(0);
				}
			}

			// Token: 0x170003AA RID: 938
			// (get) Token: 0x06000849 RID: 2121 RVA: 0x00016ED0 File Offset: 0x000150D0
			public RewardLine lineGroup1
			{
				get
				{
					return this._linker.UnsafeGet<RewardLine>(1);
				}
			}

			// Token: 0x170003AB RID: 939
			// (get) Token: 0x0600084A RID: 2122 RVA: 0x00016EDE File Offset: 0x000150DE
			public RewardLine lineGroup2
			{
				get
				{
					return this._linker.UnsafeGet<RewardLine>(2);
				}
			}

			// Token: 0x170003AC RID: 940
			// (get) Token: 0x0600084B RID: 2123 RVA: 0x00016EEC File Offset: 0x000150EC
			public RectTransform levelItem
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(3);
				}
			}

			// Token: 0x040004C6 RID: 1222
			private ComponentLinker _linker;
		}
	}
}
