using System;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011FA RID: 4602
	public class RiddlerStatus : MonoBehaviour
	{
		// Token: 0x060088A9 RID: 34985 RVA: 0x0013E030 File Offset: 0x0013C230
		private void Start()
		{
			this.View.rtCompleted.SafeActive(false);
		}

		// Token: 0x060088AA RID: 34986 RVA: 0x0013E043 File Offset: 0x0013C243
		public void SetLock(bool isLocked)
		{
			this.View.rtLocked.SafeActive(isLocked);
			this.View.rtUnlocked.SafeActive(!isLocked);
		}

		// Token: 0x060088AB RID: 34987 RVA: 0x0013E06A File Offset: 0x0013C26A
		public void SetCompleted(bool isCompleted)
		{
			this.View.rtCompleted.SafeActive(isCompleted);
		}

		// Token: 0x060088AC RID: 34988 RVA: 0x0013E07D File Offset: 0x0013C27D
		public void SetAbility(Sprite abilityType)
		{
			this.View.imgType.SafeSprite(abilityType);
		}

		// Token: 0x060088AD RID: 34989 RVA: 0x0013E090 File Offset: 0x0013C290
		public void SetClass(Sprite classBG)
		{
			this.View.imgClassBG.SafeSprite(classBG);
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x060088AE RID: 34990 RVA: 0x0013E0A3 File Offset: 0x0013C2A3
		public RiddlerStatus.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RiddlerStatus.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040040C6 RID: 16582
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040040C7 RID: 16583
		private RiddlerStatus.LinkerView _view;

		// Token: 0x020011FB RID: 4603
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060088B0 RID: 34992 RVA: 0x0013E0C4 File Offset: 0x0013C2C4
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17001786 RID: 6022
			// (get) Token: 0x060088B1 RID: 34993 RVA: 0x0013E0D3 File Offset: 0x0013C2D3
			public RectTransform rtLocked
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x17001787 RID: 6023
			// (get) Token: 0x060088B2 RID: 34994 RVA: 0x0013E0E1 File Offset: 0x0013C2E1
			public RectTransform rtUnlocked
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x17001788 RID: 6024
			// (get) Token: 0x060088B3 RID: 34995 RVA: 0x0013E0EF File Offset: 0x0013C2EF
			public Image imgType
			{
				get
				{
					return this._linker.UnsafeGet<Image>(2);
				}
			}

			// Token: 0x17001789 RID: 6025
			// (get) Token: 0x060088B4 RID: 34996 RVA: 0x0013E0FD File Offset: 0x0013C2FD
			public Image imgClassBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(3);
				}
			}

			// Token: 0x1700178A RID: 6026
			// (get) Token: 0x060088B5 RID: 34997 RVA: 0x0013E10B File Offset: 0x0013C30B
			public RectTransform rtCompleted
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(4);
				}
			}

			// Token: 0x1700178B RID: 6027
			// (get) Token: 0x060088B6 RID: 34998 RVA: 0x0013E119 File Offset: 0x0013C319
			public Button button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(5);
				}
			}

			// Token: 0x040040C8 RID: 16584
			private ComponentLinker _linker;
		}
	}
}
