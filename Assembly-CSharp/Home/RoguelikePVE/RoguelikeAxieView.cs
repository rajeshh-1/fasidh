using System;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x02000116 RID: 278
	public class RoguelikeAxieView : MonoBehaviour
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00015E6D File Offset: 0x0001406D
		public AxieMember AxieMember
		{
			get
			{
				return this._axieMember;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x00015E75 File Offset: 0x00014075
		public AxieBuffsUI AxieBuffs
		{
			get
			{
				return this._axieBuffs;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00015E7D File Offset: 0x0001407D
		public Image Locked
		{
			get
			{
				return this._imgLocked;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00015E85 File Offset: 0x00014085
		public Image Banned
		{
			get
			{
				return this._imgBanned;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00015E8D File Offset: 0x0001408D
		public Button ButtonLocked
		{
			get
			{
				return this._btnLocked;
			}
		}

		// Token: 0x04000488 RID: 1160
		[SerializeField]
		private AxieMember _axieMember;

		// Token: 0x04000489 RID: 1161
		[SerializeField]
		private AxieBuffsUI _axieBuffs;

		// Token: 0x0400048A RID: 1162
		[SerializeField]
		private Image _imgLocked;

		// Token: 0x0400048B RID: 1163
		[SerializeField]
		private Image _imgBanned;

		// Token: 0x0400048C RID: 1164
		[SerializeField]
		private Button _btnLocked;
	}
}
