using System;
using System.Collections.Generic;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000DB1 RID: 3505
	public class RpsView : MonoBehaviour
	{
		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x060077E2 RID: 30690 RVA: 0x0010BB71 File Offset: 0x00109D71
		// (set) Token: 0x060077E3 RID: 30691 RVA: 0x0010BB7E File Offset: 0x00109D7E
		public bool isOn
		{
			get
			{
				return this.toggle.isOn;
			}
			set
			{
				this.toggle.isOn = value;
			}
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x060077E4 RID: 30692 RVA: 0x0010BB8C File Offset: 0x00109D8C
		// (set) Token: 0x060077E5 RID: 30693 RVA: 0x0010BB94 File Offset: 0x00109D94
		public RPS rps
		{
			get
			{
				return this._rps;
			}
			set
			{
				this._rps = value;
				this.Refresh();
			}
		}

		// Token: 0x060077E6 RID: 30694 RVA: 0x0010BBA4 File Offset: 0x00109DA4
		[Button]
		private void Refresh()
		{
			foreach (Image image in this.images)
			{
				Image image2 = image;
				Sprite sprite;
				switch (this.rps)
				{
				case RPS.rock:
					sprite = this.sprRock;
					break;
				case RPS.paper:
					sprite = this.sprPaper;
					break;
				case RPS.scissor:
					sprite = this.sprScissor;
					break;
				default:
					sprite = image.sprite;
					break;
				}
				image2.sprite = sprite;
			}
			this.title.SafeText(I2L.SafeGet(string.Format("rps_{0}", this.rps), this.rps.ToString().ToTitleCase(), null));
		}

		// Token: 0x060077E7 RID: 30695 RVA: 0x0010BC78 File Offset: 0x00109E78
		private void OnValidate()
		{
			this.Refresh();
		}

		// Token: 0x040032B9 RID: 12985
		[SerializeField]
		private RPS _rps;

		// Token: 0x040032BA RID: 12986
		[SerializeField]
		private Sprite sprRock;

		// Token: 0x040032BB RID: 12987
		[SerializeField]
		private Sprite sprPaper;

		// Token: 0x040032BC RID: 12988
		[SerializeField]
		private Sprite sprScissor;

		// Token: 0x040032BD RID: 12989
		[SerializeField]
		private List<Image> images;

		// Token: 0x040032BE RID: 12990
		[SerializeField]
		private TextMeshProUGUI title;

		// Token: 0x040032BF RID: 12991
		[SerializeField]
		private Toggle toggle;
	}
}
