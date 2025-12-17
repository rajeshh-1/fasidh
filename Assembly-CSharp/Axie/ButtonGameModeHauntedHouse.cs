using System;
using Core;
using TMPro;

namespace Axie
{
	// Token: 0x02000D56 RID: 3414
	public class ButtonGameModeHauntedHouse : BaseGameModeButton
	{
		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x060075FE RID: 30206 RVA: 0x00105FDB File Offset: 0x001041DB
		protected TMP_Text TextDesc2
		{
			get
			{
				return base.Get<TMP_Text>("TextDesc2");
			}
		}

		// Token: 0x060075FF RID: 30207 RVA: 0x00105FE8 File Offset: 0x001041E8
		protected override void Setup()
		{
			base.Setup();
			PlayerStats.HauntedBattleStats hauntedBattleStats = GameServerAPI.PlayerStats.hauntedBattleStats;
			int num = 0;
			long timestamp = 0L;
			if (hauntedBattleStats != null)
			{
				num = hauntedBattleStats.remainingBonusBattle;
				timestamp = hauntedBattleStats.nextResetTime;
			}
			string text;
			if (num > 0)
			{
				text = I2L.SafeGet("lobby_haunted_house_desc_2", null, null).Replace("{count}", num.ToString() ?? "");
			}
			else
			{
				string newValue = TimestampUtils.Format_Remaining(TimestampUtils.FromSeconds(timestamp), DateTime.UtcNow, " ", 2);
				text = I2L.SafeGet("lobby_haunted_house_desc_2_next", null, null).Replace("{time}", newValue);
			}
			this.TextDesc2.SafeText(text);
		}

		// Token: 0x06007600 RID: 30208 RVA: 0x0010608C File Offset: 0x0010428C
		protected override void OnClick()
		{
			HauntedHouseRuleView.TryShowPopup(delegate
			{
				GameMode gameMode = HttpConstants.Current.gameModeDictV2[this._gameModeVisual.gameMode];
				MatchMaker.QueueMode(gameMode, 12, null);
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal(gameMode.analyticEvent, "lobby_arena"));
			});
		}
	}
}
