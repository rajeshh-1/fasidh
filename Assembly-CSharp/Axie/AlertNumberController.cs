using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000911 RID: 2321
	public class AlertNumberController : MonoBehaviour
	{
		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06006165 RID: 24933 RVA: 0x000BE3CE File Offset: 0x000BC5CE
		// (set) Token: 0x06006166 RID: 24934 RVA: 0x000BE3D6 File Offset: 0x000BC5D6
		public Image bgImage { get; private set; }

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06006167 RID: 24935 RVA: 0x000BE3DF File Offset: 0x000BC5DF
		// (set) Token: 0x06006168 RID: 24936 RVA: 0x000BE3E7 File Offset: 0x000BC5E7
		public TextMeshProUGUI numberText { get; private set; }

		// Token: 0x06006169 RID: 24937 RVA: 0x000BE3F0 File Offset: 0x000BC5F0
		private void Awake()
		{
			this.bgImage = base.GetComponent<Image>();
			this.numberText = UIHelper.SafeFindComponent<TextMeshProUGUI>(base.transform, "Text");
		}
	}
}
