using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BE8 RID: 3048
	public class LeaderboardTab : MonoBehaviour
	{
		// Token: 0x06006DB6 RID: 28086 RVA: 0x000E8A7F File Offset: 0x000E6C7F
		public void SetSelected(bool selected)
		{
			this.button.interactable = !selected;
			this.text.SafeAlpha(selected ? 1f : 0.5f);
		}

		// Token: 0x06006DB7 RID: 28087 RVA: 0x000E8AAA File Offset: 0x000E6CAA
		public void OnClicked()
		{
			Action<LeaderboardTab> onClick = this.OnClick;
			if (onClick == null)
			{
				return;
			}
			onClick(this);
		}

		// Token: 0x04002CB2 RID: 11442
		public LeaderboardType type;

		// Token: 0x04002CB3 RID: 11443
		public Button button;

		// Token: 0x04002CB4 RID: 11444
		public TMP_Text text;

		// Token: 0x04002CB5 RID: 11445
		public Action<LeaderboardTab> OnClick;
	}
}
