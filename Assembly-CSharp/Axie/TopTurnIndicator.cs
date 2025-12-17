using System;
using System.Collections.Generic;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020007AE RID: 1966
	public class TopTurnIndicator : ITurnIndicator
	{
		// Token: 0x06005B0F RID: 23311 RVA: 0x000A6BDB File Offset: 0x000A4DDB
		[Button]
		public override void Reverse()
		{
			this.turns.Reverse();
			this.colors.Reverse();
			this.coloringImages.Reverse();
		}

		// Token: 0x06005B10 RID: 23312 RVA: 0x000A6C00 File Offset: 0x000A4E00
		[Button]
		public override void SetCurrentTurn(uint playerIndex, bool yourTurn, Action onComplete = null)
		{
			if ((ulong)playerIndex < (ulong)((long)this.turns.Count))
			{
				for (int i = 0; i < this.turns.Count; i++)
				{
					if (this.turns[i] != null)
					{
						this.turns[i].SetActive((long)i == (long)((ulong)playerIndex));
					}
				}
			}
			if ((ulong)playerIndex < (ulong)((long)this.colors.Count))
			{
				foreach (Image image in this.coloringImages)
				{
					image.color = this.colors[(int)playerIndex];
				}
			}
			if (onComplete != null)
			{
				onComplete();
			}
		}

		// Token: 0x06005B11 RID: 23313 RVA: 0x000A6CC8 File Offset: 0x000A4EC8
		public override void SetTurnNumber(uint turnNumber)
		{
			this.turnTexts.ForEach(delegate(TextMeshProUGUI x)
			{
				x.SafeText(I2L.turn_x.Replace("{x}", turnNumber.ToString()));
			});
			int turnsPerRound = HttpConstants.Current.battle.turnsPerRound;
			if (turnsPerRound > 0)
			{
				int num = Mathf.FloorToInt((turnNumber + 1U) / (float)turnsPerRound);
				this.roundText.SafeText(I2L.round_number.Replace("{number}", num.ToString()));
			}
			this.roundText.SafeActive(turnsPerRound > 0);
		}

		// Token: 0x04001B8B RID: 7051
		public List<GameObject> turns;

		// Token: 0x04001B8C RID: 7052
		public List<Color> colors;

		// Token: 0x04001B8D RID: 7053
		public List<Image> coloringImages;

		// Token: 0x04001B8E RID: 7054
		public List<TextMeshProUGUI> turnTexts;

		// Token: 0x04001B8F RID: 7055
		public TextMeshProUGUI roundText;
	}
}
