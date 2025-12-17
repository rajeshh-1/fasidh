using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B2B RID: 2859
	public class AxieDetailController : MonoBehaviour
	{
		// Token: 0x06006A06 RID: 27142 RVA: 0x000DC961 File Offset: 0x000DAB61
		private void Awake()
		{
			this.sampleCardPartEntry.gameObject.SetActive(false);
		}

		// Token: 0x06006A07 RID: 27143 RVA: 0x000DC974 File Offset: 0x000DAB74
		public void SetInfo(string axieId)
		{
			base.gameObject.SetActive(true);
			AxieData axieData = GameServerAPI.AxiesData.Find(axieId);
			if (axieData != null)
			{
				this.titleText.SafeText(string.Format("<color=#F7E7DD>#{0}</color> <color=green>Lv.{1}</color>", axieId, axieData.xp.currentLevel));
				this.classText.SafeText(GameDefines.ConvertClassToFormatedString(axieData.@class));
				this.levelText.SafeText("");
				this.hpText.SafeText(axieData.stats.hp);
				if (this.partHolder != null)
				{
					UIHelper.ResizeListEntries<CardPartEntry>(this.partEntries, this.sampleCardPartEntry, this.partHolder, axieData.parts.Count);
					for (int i = 0; i < axieData.parts.Count; i++)
					{
						Part info = axieData.parts[i];
						this.partEntries[i].SetInfo(info);
					}
					return;
				}
			}
			else
			{
				this.titleText.SafeText("");
				this.classText.SafeText("");
				this.levelText.SafeText("");
				this.hpText.SafeText("");
				UIHelper.ResizeListEntries<CardPartEntry>(this.partEntries, 0);
			}
		}

		// Token: 0x04002A3D RID: 10813
		[SerializeField]
		private TextMeshProUGUI titleText;

		// Token: 0x04002A3E RID: 10814
		[SerializeField]
		private TextMeshProUGUI classText;

		// Token: 0x04002A3F RID: 10815
		[SerializeField]
		private TextMeshProUGUI levelText;

		// Token: 0x04002A40 RID: 10816
		[SerializeField]
		private TextMeshProUGUI hpText;

		// Token: 0x04002A41 RID: 10817
		[SerializeField]
		private Transform partHolder;

		// Token: 0x04002A42 RID: 10818
		[SerializeField]
		private CardPartEntry sampleCardPartEntry;

		// Token: 0x04002A43 RID: 10819
		private readonly List<CardPartEntry> partEntries = new List<CardPartEntry>();
	}
}
