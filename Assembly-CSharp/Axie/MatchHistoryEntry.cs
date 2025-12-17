using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C20 RID: 3104
	public class MatchHistoryEntry : MonoBehaviour
	{
		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x06006EFA RID: 28410 RVA: 0x000CB683 File Offset: 0x000C9883
		public string MyUserId
		{
			get
			{
				return GameServerAPI.LoginState.userID;
			}
		}

		// Token: 0x06006EFB RID: 28411 RVA: 0x000EDD08 File Offset: 0x000EBF08
		public void SetInfo(BattleHistoryInfo data)
		{
			this.battleData = data;
			int myTeamIndex = this.GetMyTeamIndex(this.battleData);
			this.battleTypeText.text = I2L.SafeGet("battle_history_type_" + this.battleData.battleType, "battle_history_type_" + this.battleData.battleType, null);
			this.idText.text = this.Truncate("#" + this.battleData.uuid, 15);
			string localizedTimeAgo = ((int)DateTime.UtcNow.Subtract(this.battleData.ended_time.FromUnixTimeS()).TotalSeconds).GetLocalizedTimeAgo();
			this.timeText.text = localizedTimeAgo;
			this.SetOwnerName(this.teams[myTeamIndex].ownerNameText, this.battleData.firstClientId, I2L.team_id.Replace("{id}", this.battleData.firstTeamId.ToString()));
			this.SetOwnerName(this.teams[1 - myTeamIndex].ownerNameText, this.battleData.secondClientId, I2L.team_id.Replace("{id}", this.battleData.secondTeamId.ToString()));
			for (int i = 0; i < this.battleData.firstTeamFighters.Count; i++)
			{
				FighterInHistory fighterInHistory = this.battleData.firstTeamFighters[i];
				int index = i;
				SkeletonGraphic graphic = this.teams[myTeamIndex].skeletons[index];
				this.RenderAxie(graphic, fighterInHistory.packedId, GeneStore.ParseGene(fighterInHistory.gene), null, false, null);
			}
			for (int j = 0; j < this.battleData.secondTeamFighters.Count; j++)
			{
				FighterInHistory fighterInHistory2 = this.battleData.secondTeamFighters[j];
				int index2 = j;
				SkeletonGraphic graphic2 = this.teams[1 - myTeamIndex].skeletons[index2];
				this.RenderAxie(graphic2, fighterInHistory2.packedId, GeneStore.ParseGene(fighterInHistory2.gene), null, false, null);
			}
			bool flag = this.battleData.winner == myTeamIndex;
			bool flag2 = this.battleData.winner == 1 - myTeamIndex;
			bool active = !flag && !flag2;
			this.backgroundWin.SafeActive(flag);
			this.backgroundLose.SafeActive(flag2);
			this.backgroundDraw.SafeActive(active);
		}

		// Token: 0x06006EFC RID: 28412 RVA: 0x000EDF78 File Offset: 0x000EC178
		public void SetInfo(BattleHistories.HistoryInfo info)
		{
			BattleHistories.GameData gameData = this.gameData = info.gameData;
			bool flag = false;
			bool flag2 = false;
			BattleHistories.PveInfo pveInfo = gameData.pveInfo;
			string battleType = this.GetBattleType(gameData.gameMode, gameData.opponentType);
			string text = "battle_history_type_" + battleType;
			string localizedTimeAgo = ((int)DateTime.UtcNow.Subtract(gameData.endedAt.FromUnixTimeS()).TotalSeconds).GetLocalizedTimeAgo();
			this.battleTypeText.text = I2L.SafeGet(text, text, null);
			this.idText.text = this.Truncate("#" + gameData.uuid, 15);
			this.timeText.text = localizedTimeAgo;
			if (gameData.HasPlayer)
			{
				BattleHistories.Player myPlayer = gameData.GetMyPlayer(this.MyUserId);
				BattleHistories.Player opponentPlayer = gameData.GetOpponentPlayer(this.MyUserId);
				int myTeamIndex = this.GetMyTeamIndex(gameData);
				int num = 1 - myTeamIndex;
				string text2 = (opponentPlayer != null) ? opponentPlayer.userID : "";
				List<BattleHistories.Fighter> fighters = myPlayer.GetFighters();
				List<BattleHistories.Fighter> fighters2 = opponentPlayer.GetFighters();
				MatchHistoryEntry.TeamEntry teamEntry = this.teams[0];
				MatchHistoryEntry.TeamEntry teamEntry2 = this.teams[1];
				List<string> chimeraIds = new List<string>();
				string teamName;
				if (fighters2.Count == 0 && pveInfo != null)
				{
					int chimeraTeamID = pveInfo.chimeraTeamID;
					ChimeraTeamInfo chimeraTeamInfo;
					if (Locators.DataSystem.Get<ChimeraTeamInfos>(null).TryGet(chimeraTeamID, out chimeraTeamInfo))
					{
						chimeraIds = chimeraTeamInfo.members.Split(",", StringSplitOptions.None).Distinct<string>().ToList<string>();
					}
					teamName = Utils.GetChimeraTeamName(chimeraTeamID);
				}
				else
				{
					teamName = I2L.team_id.Replace("{id}", text2);
				}
				this.SetOwnerName(teamEntry.ownerNameText, this.MyUserId, I2L.team_id.Replace("{id}", this.MyUserId));
				this.SetOwnerName(teamEntry2.ownerNameText, text2, teamName);
				this.FillAxies(teamEntry, fighters, new List<string>(), false);
				this.FillAxies(teamEntry2, fighters2, chimeraIds, true);
				flag = (gameData.winner == myTeamIndex);
				flag2 = (gameData.winner == num);
			}
			bool active = !flag && !flag2;
			this.backgroundWin.SafeActive(flag);
			this.backgroundLose.SafeActive(flag2);
			this.backgroundDraw.SafeActive(active);
		}

		// Token: 0x06006EFD RID: 28413 RVA: 0x000EE1B0 File Offset: 0x000EC3B0
		private void FillAxies(MatchHistoryEntry.TeamEntry entry, List<BattleHistories.Fighter> fighters, List<string> chimeraIds, bool isRightSide)
		{
			entry.contentSkeletons.SafeActive(fighters.Count > 0);
			entry.contentAvatars.SafeActive(fighters.Count == 0 && chimeraIds.Count > 0);
			for (int i = 0; i < 3; i++)
			{
				AxieFigure axieFigure = entry.figures[i];
				Image image = entry.avatars[i];
				if (fighters.Count > 0)
				{
					if (i < fighters.Count)
					{
						BattleHistories.Fighter fighter = fighters[i];
						AxieFigure.CreateBuilder(fighter.PackedId, GeneStore.ParseGene(fighter.genes)).LookTo(isRightSide ? AxieFigure.Side.Left : AxieFigure.Side.Right).SetScale(32f).Build(axieFigure);
						axieFigure.Graphic.freeze = true;
					}
					else
					{
						axieFigure.SafeActive(false);
					}
				}
				else if (chimeraIds.Count > 0)
				{
					if (i < chimeraIds.Count)
					{
						string id = chimeraIds[i];
						ChimeraInfo chimeraInfo = Locators.DataSystem.Get<ChimeraInfos>(null).Get(id);
						Sprite sprite = Locators.AssetDB.Get<Sprite>(chimeraInfo.avatar);
						image.SafeSprite(sprite);
						image.SafeActive(true);
					}
					else
					{
						image.SafeActive(false);
					}
				}
			}
		}

		// Token: 0x06006EFE RID: 28414 RVA: 0x000EE2DC File Offset: 0x000EC4DC
		private void RenderAxie(SkeletonGraphic graphic, string packedId, BigInteger genes, Action<string, Axie2dBuilderResult> onComplete, bool flipX, string anim)
		{
			Locators.Axie2dSpineGenerator.RenderAxieAsync(graphic, packedId, genes, null, onComplete, flipX, anim, false);
			graphic.freeze = true;
		}

		// Token: 0x06006EFF RID: 28415 RVA: 0x000EE308 File Offset: 0x000EC508
		private string GetBattleType(BattleHistories.GameMode gameMode, BattleHistories.OpponentType opType)
		{
			string text = gameMode.ToString().ToLower();
			if (!text.EndsWith("_pvp") && !text.EndsWith("_pvb"))
			{
				if (opType == BattleHistories.OpponentType.Bot)
				{
					text += "_pvb";
				}
				else if (opType == BattleHistories.OpponentType.Human)
				{
					text += "_pvp";
				}
			}
			return text;
		}

		// Token: 0x06006F00 RID: 28416 RVA: 0x000EE364 File Offset: 0x000EC564
		private void SetOwnerName(TMP_Text txt, string address, string teamName)
		{
			AddressBookStateCache.GetProfile(address, delegate(IProfileData profile)
			{
				if (profile != null)
				{
					txt.text = profile.name;
					return;
				}
				txt.text = teamName;
			});
		}

		// Token: 0x06006F01 RID: 28417 RVA: 0x000EE397 File Offset: 0x000EC597
		private string Truncate(string id, int length)
		{
			if (id.IsNullOrEmpty())
			{
				return "";
			}
			if (id.Length > length)
			{
				id = id.Substring(0, length - 3) + "...";
			}
			return id;
		}

		// Token: 0x06006F02 RID: 28418 RVA: 0x000EE3C8 File Offset: 0x000EC5C8
		public void OnClick_Replay()
		{
			UnitySingleton<UIManager>.instance.ShowLoading("replay", -1f, null);
			if (!HttpConstants.Current.common.enableBattleHistoryV2)
			{
				this.battleData.CacheFighterGenes();
				int myTeamIndex = this.GetMyTeamIndex(this.battleData);
				BattleReplayController.RequestReplay(this.battleData.uuid, this.battleData.client_ids[myTeamIndex], delegate(bool valid, string errorMessage)
				{
					UnitySingleton<UIManager>.instance.HideLoading("replay");
				});
				return;
			}
			this.gameData.CacheFighterGenes();
			if (this.gameData.gameMode == BattleHistories.GameMode.PVE)
			{
				BattleReplayController.RequestReplay_PvE_v2(this.gameData, delegate(bool success, string errorMsg)
				{
					UnitySingleton<UIManager>.instance.HideLoading("replay");
					if (!success)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.warning, errorMsg, true, null, true);
					}
				});
				return;
			}
			BattleReplayController.RequestReplay_PvP_v2(this.gameData, delegate(bool success, string errorMsg)
			{
				UnitySingleton<UIManager>.instance.HideLoading("replay");
			});
		}

		// Token: 0x06006F03 RID: 28419 RVA: 0x000EE4C4 File Offset: 0x000EC6C4
		public void OnClick_Share()
		{
			string text;
			if (HttpConstants.Current.common.enableBattleHistoryV2)
			{
				this.gameData.CacheFighterGenes();
				string userID = GameServerAPI.LoginState.userID;
				text = DeeplinkUtils.GenerateLinkReplay(this.gameData.uuid, userID);
			}
			else
			{
				this.battleData.CacheFighterGenes();
				int myTeamIndex = this.GetMyTeamIndex(this.battleData);
				text = DeeplinkUtils.GenerateLinkReplay(this.battleData.uuid, this.battleData.client_ids[myTeamIndex]);
			}
			if (text.IsOk())
			{
				Utils.Share(I2L.share_replay_battle_link.Replace("{link}", text), null, null, Application.productName, "text/plain", true, I2L.replay_link_copied);
				return;
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.error, true, null, true);
		}

		// Token: 0x06006F04 RID: 28420 RVA: 0x000EE594 File Offset: 0x000EC794
		private int GetMyTeamIndex(BattleHistoryInfo info)
		{
			int result = 0;
			if (string.Compare(GameServerAPI.LoginState.userID, this.battleData.secondClientId, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x06006F05 RID: 28421 RVA: 0x000EE5C4 File Offset: 0x000EC7C4
		private int GetMyTeamIndex(BattleHistories.GameData gameData)
		{
			int num = gameData.GetPlayerIndex(this.MyUserId);
			if (num == -1)
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x04002D9D RID: 11677
		public Image backgroundWin;

		// Token: 0x04002D9E RID: 11678
		public Image backgroundLose;

		// Token: 0x04002D9F RID: 11679
		public Image backgroundDraw;

		// Token: 0x04002DA0 RID: 11680
		public TextMeshProUGUI idText;

		// Token: 0x04002DA1 RID: 11681
		public TextMeshProUGUI timeText;

		// Token: 0x04002DA2 RID: 11682
		public MatchHistoryEntry.TeamEntry[] teams;

		// Token: 0x04002DA3 RID: 11683
		private BattleHistoryInfo battleData;

		// Token: 0x04002DA4 RID: 11684
		private BattleHistories.GameData gameData;

		// Token: 0x04002DA5 RID: 11685
		public TextMeshProUGUI battleTypeText;

		// Token: 0x04002DA6 RID: 11686
		public Action<SkeletonGraphic, string, BigInteger, Action<string, Axie2dBuilderResult>, bool, string> requestRender;

		// Token: 0x02000C21 RID: 3105
		[Serializable]
		public class TeamEntry
		{
			// Token: 0x04002DA7 RID: 11687
			public TextMeshProUGUI ownerNameText;

			// Token: 0x04002DA8 RID: 11688
			public RectTransform contentSkeletons;

			// Token: 0x04002DA9 RID: 11689
			public RectTransform contentAvatars;

			// Token: 0x04002DAA RID: 11690
			public List<SkeletonGraphic> skeletons;

			// Token: 0x04002DAB RID: 11691
			public List<AxieFigure> figures;

			// Token: 0x04002DAC RID: 11692
			public List<Image> avatars;
		}
	}
}
