using System;
using System.Collections.Generic;
using Origin.State;

namespace Axie
{
	// Token: 0x0200111B RID: 4379
	public class CardBattleReplayStage : BattleReplayStage
	{
		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x0600849C RID: 33948 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override bool isReplay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x0600849D RID: 33949 RVA: 0x000AE491 File Offset: 0x000AC691
		public override GameStage.StageType type
		{
			get
			{
				return GameStage.StageType.BattleReplay;
			}
		}

		// Token: 0x0600849E RID: 33950 RVA: 0x00131F60 File Offset: 0x00130160
		public static CardBattleReplayStage Create(BattleLog replayData, BattleHistoryInfo battleHistoryInfo)
		{
			CardBattleReplayStage cardBattleReplayStage = new CardBattleReplayStage();
			BattleState initiateLog = replayData.InitiateLog;
			if (battleHistoryInfo.client_ids.Count == 1)
			{
				initiateLog.myIndex = 0;
			}
			else
			{
				string b = battleHistoryInfo.viewerId ?? GameServerAPI.LoginState.userID;
				if (battleHistoryInfo.firstClientId == b)
				{
					initiateLog.myIndex = 0;
				}
				else if (battleHistoryInfo.secondClientId == b)
				{
					initiateLog.myIndex = 1;
				}
				else if (initiateLog.Players[0].Info.isBot())
				{
					initiateLog.myIndex = 1;
				}
				else if (initiateLog.Players[1].Info.isBot())
				{
					initiateLog.myIndex = 0;
				}
			}
			initiateLog.startMessageIndex = -1;
			initiateLog.ApplyDataToFighters(battleHistoryInfo.top_ranks);
			cardBattleReplayStage.winner = battleHistoryInfo.winner;
			cardBattleReplayStage.replay = replayData;
			cardBattleReplayStage.battleInfo = new BattleGameInfo(initiateLog);
			cardBattleReplayStage.CopyInfo();
			return cardBattleReplayStage;
		}

		// Token: 0x0600849F RID: 33951 RVA: 0x00132050 File Offset: 0x00130250
		public static CardBattleReplayStage Create(BattleLog battleLog, BattleReplayData replayData)
		{
			if (replayData.MyIndex == -1)
			{
				replayData.MyIndex = 0;
			}
			CardBattleReplayStage cardBattleReplayStage = new CardBattleReplayStage();
			BattleState initiateLog = battleLog.InitiateLog;
			initiateLog.myIndex = replayData.MyIndex;
			initiateLog.startMessageIndex = -1;
			initiateLog.ApplyDataToFighters(replayData.TopRanks);
			cardBattleReplayStage.winner = replayData.Winner;
			cardBattleReplayStage.replay = battleLog;
			cardBattleReplayStage.battleInfo = new BattleGameInfo(initiateLog);
			cardBattleReplayStage.CopyInfo();
			return cardBattleReplayStage;
		}

		// Token: 0x060084A0 RID: 33952 RVA: 0x001320BD File Offset: 0x001302BD
		public override IEnumerable<ActionMessage> GetActions()
		{
			return this.replay.ActionLogs;
		}

		// Token: 0x04003E20 RID: 15904
		public BattleLog replay;
	}
}
