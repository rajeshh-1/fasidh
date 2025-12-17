using System;
using System.Collections.Generic;
using Axie;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x0200010C RID: 268
	public class AxieBuffsUI : MonoBehaviour
	{
		// Token: 0x060007B4 RID: 1972 RVA: 0x00015A08 File Offset: 0x00013C08
		private void Awake()
		{
			this.View.template.SafeActive(false);
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00015A1B File Offset: 0x00013C1B
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00015A23 File Offset: 0x00013C23
		public string PackedId { get; private set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00015A2C File Offset: 0x00013C2C
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x00015A34 File Offset: 0x00013C34
		public List<string> BuffIds { get; private set; } = new List<string>();

		// Token: 0x060007B9 RID: 1977 RVA: 0x00015A40 File Offset: 0x00013C40
		public void SetBuffIds(string packedId, List<string> ids)
		{
			this.PackedId = packedId;
			this.BuffIds.Set(ids);
			this._buffs.DestroyChildren(delegate(Image e)
			{
				UnityEngine.Object.Destroy(e.gameObject);
			});
			if (ids == null || ids.Count == 0)
			{
				base.gameObject.SafeActive(false);
				return;
			}
			base.gameObject.SafeActive(true);
			if (ids.Count > 3)
			{
				this.View.gridLayout.constraintCount = 3;
			}
			else if (ids.Count > 0)
			{
				this.View.gridLayout.constraintCount = ids.Count;
			}
			int num = 0;
			while (num < ids.Count && num < 6)
			{
				string id = ids[num];
				Image image = this.View.template.CreateInstance(this.View.template.transform.parent, false, true);
				StatusInfo statusInfo = Locators.DataSystem.Get<StatusInfos>(null).Get(id);
				image.LoadSpriteAsync((statusInfo != null) ? statusInfo.image : null, null);
				this._buffs.Add(image);
				num++;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00015B5F File Offset: 0x00013D5F
		public AxieBuffsUI.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new AxieBuffsUI.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x0400046D RID: 1133
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400046E RID: 1134
		private List<Image> _buffs = new List<Image>();

		// Token: 0x0400046F RID: 1135
		private const int LIMIT_QTY = 6;

		// Token: 0x04000472 RID: 1138
		private AxieBuffsUI.LinkerView _view;

		// Token: 0x0200010D RID: 269
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060007BC RID: 1980 RVA: 0x00015B9E File Offset: 0x00013D9E
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17000371 RID: 881
			// (get) Token: 0x060007BD RID: 1981 RVA: 0x00015BAD File Offset: 0x00013DAD
			public GridLayoutGroup gridLayout
			{
				get
				{
					return this._linker.UnsafeGet<GridLayoutGroup>(0);
				}
			}

			// Token: 0x17000372 RID: 882
			// (get) Token: 0x060007BE RID: 1982 RVA: 0x00015BBB File Offset: 0x00013DBB
			public Image template
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x17000373 RID: 883
			// (get) Token: 0x060007BF RID: 1983 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public Button button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x04000473 RID: 1139
			private ComponentLinker _linker;
		}
	}
}
