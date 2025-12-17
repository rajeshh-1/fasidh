using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C93 RID: 3219
	public class TeamGuideItemView : MonoBehaviour
	{
		// Token: 0x06007171 RID: 29041 RVA: 0x000F743C File Offset: 0x000F563C
		private void Awake()
		{
			Button component = base.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.AddListener(delegate
				{
					this.OnClicked.Invoke(this.info);
				});
			}
		}

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x06007172 RID: 29042 RVA: 0x000F7470 File Offset: 0x000F5670
		public UnityEvent<GuideInfo> OnClicked { get; } = new UnityEvent<GuideInfo>();

		// Token: 0x06007173 RID: 29043 RVA: 0x000F7478 File Offset: 0x000F5678
		public void SetInfo(GuideInfo guideInfo)
		{
			this.info = guideInfo;
			this.txtTitle.text = I2L.SafeGet(guideInfo.text, null, null);
			this.LoadAxie(guideInfo.axie1, this.imgAxie1);
			this.LoadAxie(guideInfo.axie2, this.imgAxie2);
			this.LoadAxie(guideInfo.axie3, this.imgAxie3);
		}

		// Token: 0x06007174 RID: 29044 RVA: 0x000F74DC File Offset: 0x000F56DC
		private void LoadAxie(string address, Image image)
		{
			if (string.IsNullOrWhiteSpace(address))
			{
				return;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(address, delegate(string s, Sprite sprite)
			{
				image.sprite = sprite;
			}, null);
		}

		// Token: 0x04002F14 RID: 12052
		[SerializeField]
		private TextMeshProUGUI txtTitle;

		// Token: 0x04002F15 RID: 12053
		[SerializeField]
		private Image imgAxie1;

		// Token: 0x04002F16 RID: 12054
		[SerializeField]
		private Image imgAxie2;

		// Token: 0x04002F17 RID: 12055
		[SerializeField]
		private Image imgAxie3;

		// Token: 0x04002F18 RID: 12056
		private GuideInfo info;
	}
}
