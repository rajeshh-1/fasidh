using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000848 RID: 2120
	public class InGameRiddlerInfo : BaseUIView
	{
		// Token: 0x06005D5A RID: 23898 RVA: 0x000B0BEC File Offset: 0x000AEDEC
		public static void ShowPopup(List<string> messages)
		{
			UnitySingleton<UIManager>.instance.Show("Battle/InGameRiddlerInfo", LayerType.Popup, ViewTransitionType.Active, null, messages, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06005D5B RID: 23899 RVA: 0x000B0C19 File Offset: 0x000AEE19
		private void Awake()
		{
			this.View.template.SafeActive(false);
		}

		// Token: 0x06005D5C RID: 23900 RVA: 0x000B0C2C File Offset: 0x000AEE2C
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			List<string> list = initData as List<string>;
			if (list != null)
			{
				this.FillUI(list);
			}
		}

		// Token: 0x06005D5D RID: 23901 RVA: 0x000B0C54 File Offset: 0x000AEE54
		private void FillUI(List<string> messages)
		{
			this._items.DestroyChildren<RectTransform>();
			foreach (string text in messages)
			{
				RectTransform rectTransform = this.View.template.CreateInstance(this.View.content, false, true);
				TMP_Text componentInChildren = rectTransform.GetComponentInChildren<TMP_Text>();
				this._items.Add(rectTransform);
				componentInChildren.SafeText(text);
			}
			this.RebuildLayout_ForChildren(this.View.content, null);
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06005D5E RID: 23902 RVA: 0x000B0CF0 File Offset: 0x000AEEF0
		public InGameRiddlerInfo.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new InGameRiddlerInfo.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04001E5F RID: 7775
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04001E60 RID: 7776
		private List<RectTransform> _items = new List<RectTransform>();

		// Token: 0x04001E61 RID: 7777
		private InGameRiddlerInfo.LinkerView _view;

		// Token: 0x02000849 RID: 2121
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06005D60 RID: 23904 RVA: 0x000B0D24 File Offset: 0x000AEF24
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17001092 RID: 4242
			// (get) Token: 0x06005D61 RID: 23905 RVA: 0x000B0D33 File Offset: 0x000AEF33
			public RectTransform template
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x17001093 RID: 4243
			// (get) Token: 0x06005D62 RID: 23906 RVA: 0x000B0D41 File Offset: 0x000AEF41
			public RectTransform content
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x04001E62 RID: 7778
			private ComponentLinker _linker;
		}
	}
}
