using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D21 RID: 3361
	public class MetamorphPetalView : UIBehaviour
	{
		// Token: 0x060074DD RID: 29917 RVA: 0x001033EC File Offset: 0x001015EC
		public void Setup(int size, int current)
		{
			if (size < 2 || size > 6)
			{
				Log.Error(string.Format("Invalid morph metal size: 2 <= {0} <= 6", size), null);
				base.gameObject.SafeActive(false);
				return;
			}
			this.PrefabPetal.gameObject.SetActive(false);
			this.SetupFrame(size);
			this.SetupPetal(size, current);
			this.SetupText(current);
			this.SetupWarning(size, current);
		}

		// Token: 0x060074DE RID: 29918 RVA: 0x00103454 File Offset: 0x00101654
		private void SetupFrame(int size)
		{
			AssetDB instance = Locator<AssetDB>.Instance;
			this.ImgFrame.sprite = instance.Get<Sprite>(string.Format("morph/morph_frame_{0}", size));
		}

		// Token: 0x060074DF RID: 29919 RVA: 0x00103488 File Offset: 0x00101688
		private void SetupPetal(int size, int num)
		{
			if (this._poolPetals == null)
			{
				this._poolPetals = new MonoPool<RectTransform>(() => UnityEngine.Object.Instantiate<RectTransform>(this.PrefabPetal, this.TfPetalRoot));
			}
			this._poolPetals.ReleaseActiveItems();
			float num2 = -360f / (float)size;
			for (int i = 0; i < num; i++)
			{
				RectTransform rectTransform = this._poolPetals.Get();
				Vector3 eulerAngles = rectTransform.eulerAngles;
				eulerAngles.z = num2 * (float)i;
				rectTransform.eulerAngles = eulerAngles;
			}
		}

		// Token: 0x060074E0 RID: 29920 RVA: 0x001034F7 File Offset: 0x001016F7
		private void SetupText(int num)
		{
			this.TextNumber.text = num.ToString();
			this.TextNumber.gameObject.SetActive(num > 0);
		}

		// Token: 0x060074E1 RID: 29921 RVA: 0x00103520 File Offset: 0x00101720
		private void SetupWarning(int size, int current)
		{
			this.TfWarning.gameObject.SetActive(current > size);
			this.Tooltip.staticText = ((current > size) ? I2L.SafeGet("tooltip_devolve_axie_warning", null, null).Replace("{num}", size.ToString()) : null);
		}

		// Token: 0x060074E2 RID: 29922 RVA: 0x00103570 File Offset: 0x00101770
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			this.UpdateScale();
		}

		// Token: 0x060074E3 RID: 29923 RVA: 0x00103580 File Offset: 0x00101780
		private void UpdateScale()
		{
			Vector2 b = this.TfRoot.rect.size / this._designSize;
			this.TfFrame.localScale = Vector3.one * b;
		}

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060074E4 RID: 29924 RVA: 0x001035CC File Offset: 0x001017CC
		public RectTransform TfRoot
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(0);
			}
		}

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060074E5 RID: 29925 RVA: 0x001035DA File Offset: 0x001017DA
		public RectTransform TfFrame
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(1);
			}
		}

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060074E6 RID: 29926 RVA: 0x001035E8 File Offset: 0x001017E8
		public RectTransform TfPetalRoot
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(2);
			}
		}

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060074E7 RID: 29927 RVA: 0x001035F6 File Offset: 0x001017F6
		public Button Button
		{
			get
			{
				return this._linker.UnsafeGet<Button>(3);
			}
		}

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060074E8 RID: 29928 RVA: 0x00103604 File Offset: 0x00101804
		public Image ImgFrame
		{
			get
			{
				return this._linker.UnsafeGet<Image>(4);
			}
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060074E9 RID: 29929 RVA: 0x00103612 File Offset: 0x00101812
		public RectTransform PrefabPetal
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(5);
			}
		}

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060074EA RID: 29930 RVA: 0x00103620 File Offset: 0x00101820
		public TextMeshProUGUI TextNumber
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(6);
			}
		}

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060074EB RID: 29931 RVA: 0x0010362E File Offset: 0x0010182E
		public UIGrayScale Grayscale
		{
			get
			{
				return this._linker.UnsafeGet<UIGrayScale>(7);
			}
		}

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x060074EC RID: 29932 RVA: 0x0010363C File Offset: 0x0010183C
		public RectTransform TfWarning
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(8);
			}
		}

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x060074ED RID: 29933 RVA: 0x0010364A File Offset: 0x0010184A
		public TooltipSource Tooltip
		{
			get
			{
				return this._linker.UnsafeGet<TooltipSource>(9);
			}
		}

		// Token: 0x0400312E RID: 12590
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400312F RID: 12591
		[SerializeField]
		private Vector2 _designSize;

		// Token: 0x04003130 RID: 12592
		private MonoPool<RectTransform> _poolPetals;
	}
}
