using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Home.RoguelikePVE
{
	// Token: 0x02000120 RID: 288
	public class RoguelikeEnd : BaseUIView
	{
		// Token: 0x06000832 RID: 2098 RVA: 0x00016714 File Offset: 0x00014914
		public static void ShowPopup(bool isVictory, int unlockedNextLevel, Action closeCallback)
		{
			UnitySingleton<UIManager>.instance.Show("Roguelike/RoguelikeEnd", LayerType.Popup, ViewTransitionType.Active, null, new RoguelikeEnd.ViewData
			{
				isVictory = isVictory,
				unlockedLevel = unlockedNextLevel,
				closeCallback = closeCallback
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001675C File Offset: 0x0001495C
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			RoguelikeEnd.ViewData viewData = (RoguelikeEnd.ViewData)initData;
			int unlockedLevel = viewData.unlockedLevel;
			bool isVictory = viewData.isVictory;
			this._closeCallback = viewData.closeCallback;
			this.View.rtVictory.SafeActive(isVictory);
			this.View.rtDefeat.SafeActive(!isVictory);
			string text = Locator<L10NSystem>.Instance.GetText("level_x_unlocked", LanguageCode.none).Replace("{number}", unlockedLevel.ToString() ?? "");
			this.View.txtUnlockLevel.text = text;
			this.View.txtUnlockLevel.SafeActive(unlockedLevel > 0);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00016806 File Offset: 0x00014A06
		protected override void OnHided()
		{
			base.OnHided();
			Action closeCallback = this._closeCallback;
			if (closeCallback == null)
			{
				return;
			}
			closeCallback();
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x0001681E File Offset: 0x00014A1E
		public RoguelikeEnd.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeEnd.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040004AE RID: 1198
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040004AF RID: 1199
		private Action _closeCallback;

		// Token: 0x040004B0 RID: 1200
		private RoguelikeEnd.LinkerView _view;

		// Token: 0x02000121 RID: 289
		public class ViewData
		{
			// Token: 0x040004B1 RID: 1201
			public bool isVictory;

			// Token: 0x040004B2 RID: 1202
			public int unlockedLevel;

			// Token: 0x040004B3 RID: 1203
			public Action closeCallback;
		}

		// Token: 0x02000122 RID: 290
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06000838 RID: 2104 RVA: 0x0001683F File Offset: 0x00014A3F
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170003A5 RID: 933
			// (get) Token: 0x06000839 RID: 2105 RVA: 0x0001684E File Offset: 0x00014A4E
			public RectTransform rtVictory
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x170003A6 RID: 934
			// (get) Token: 0x0600083A RID: 2106 RVA: 0x0001685C File Offset: 0x00014A5C
			public RectTransform rtDefeat
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x170003A7 RID: 935
			// (get) Token: 0x0600083B RID: 2107 RVA: 0x0001686A File Offset: 0x00014A6A
			public TextMeshProUGUI txtUnlockLevel
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x040004B4 RID: 1204
			private ComponentLinker _linker;
		}
	}
}
