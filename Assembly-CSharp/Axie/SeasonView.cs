using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D9A RID: 3482
	public class SeasonView : MonoBehaviour
	{
		// Token: 0x06007791 RID: 30609 RVA: 0x0010ADC4 File Offset: 0x00108FC4
		public void Setup(SeasonInfo theSeason)
		{
			this.season = theSeason;
			if (this.season != null)
			{
				this.SetupOnSeason();
				return;
			}
			SeasonInfo previousSeason = UnitySingleton<SeasonService>.instance.GetPreviousSeason();
			if (previousSeason == null)
			{
				return;
			}
			this.tmpName.SafeText(I2L.title_off_season.Replace("{season}", previousSeason.LName()));
			this.tmpTimer.SafeActive(false);
		}

		// Token: 0x06007792 RID: 30610 RVA: 0x0010AE24 File Offset: 0x00109024
		public void SetupSeasonInfoView(SeasonInfo theSeason)
		{
			this.season = theSeason;
			this.tmpDescription.SafeActive(this.season == null);
			if (this.season != null)
			{
				this.SetupOnSeason();
				return;
			}
			SeasonInfo previousSeason = UnitySingleton<SeasonService>.instance.GetPreviousSeason();
			if (previousSeason == null)
			{
				return;
			}
			this.tmpName.SafeText(previousSeason.LName());
			this.tmpTimer.SafeText(I2L.ended);
			this.tmpDescription.SafeText(I2L.notice_off_season_reward);
		}

		// Token: 0x06007793 RID: 30611 RVA: 0x0010AE9C File Offset: 0x0010909C
		private void SetupOnSeason()
		{
			this.tmpName.SafeText(this.season.LName());
			this.tmpDescription.SafeText(this.season.LDesc());
			TimeSpan timeSpan = this.season.endDate - DateTime.UtcNow;
			this.tmpTimer.SafeActive(true);
			this.ShowRemainTime((long)timeSpan.TotalSeconds);
		}

		// Token: 0x06007794 RID: 30612 RVA: 0x0010AF05 File Offset: 0x00109105
		private void ShowRemainTime(long totalSeconds)
		{
			this.tmpTimer.SafeText(I2L.duration_left.Replace("{time}", totalSeconds.GetDayHourFormat(false)));
		}

		// Token: 0x04003269 RID: 12905
		public TextMeshProUGUI tmpName;

		// Token: 0x0400326A RID: 12906
		public TextMeshProUGUI tmpDescription;

		// Token: 0x0400326B RID: 12907
		public TextMeshProUGUI tmpTimer;

		// Token: 0x0400326C RID: 12908
		public SeasonInfo season;
	}
}
