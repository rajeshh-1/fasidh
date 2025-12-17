using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using EasyButtons;
using Origin.State;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie.Sandbox
{
	// Token: 0x02001353 RID: 4947
	public class UpsertStatusDialog : BaseUIView
	{
		// Token: 0x1700187B RID: 6267
		// (get) Token: 0x06008FAC RID: 36780 RVA: 0x001578BD File Offset: 0x00155ABD
		private StatusState status
		{
			get
			{
				return this.viewData.status;
			}
		}

		// Token: 0x1700187C RID: 6268
		// (get) Token: 0x06008FAD RID: 36781 RVA: 0x001578CA File Offset: 0x00155ACA
		private BattleState battleState
		{
			get
			{
				return this.battleController.battleState;
			}
		}

		// Token: 0x06008FAE RID: 36782 RVA: 0x001578D7 File Offset: 0x00155AD7
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as UpsertStatusDialog.ViewData);
			this.battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
		}

		// Token: 0x06008FAF RID: 36783 RVA: 0x001578F0 File Offset: 0x00155AF0
		protected override void OnShown()
		{
			StatusInfos source = Locator<DataSystem>.Instance.Get<StatusInfos>(null);
			this.statusCode.transform.parent.SafeActive(this.status == null);
			this.statusType.transform.parent.SafeActive(this.status == null);
			this.statusCode.options = (from x in source
			select x.id).ToList<string>();
			this.statusCode.singleValue = ((this.status != null) ? this.status.Info.CodeString : source.First<StatusInfo>().id);
			List<string> list = new List<string>(StatusDefine.types);
			if (this.status != null)
			{
				if (this.status.Info.StatusTypeString == "Secret")
				{
					list = new List<string>
					{
						"Secret"
					};
				}
				else
				{
					list.Remove("Secret");
				}
			}
			this.statusType.options = list;
			this.statusType.singleValue = ((this.status != null) ? this.status.Info.StatusTypeString : "Buff");
			this.statusType.onSingleValueChange.RemoveAllListeners();
			this.statusType.onSingleValueChange.AddListener(delegate(string val)
			{
				this.belongsTo.transform.parent.SafeActive(this.status == null && val == "Secret");
			});
			this.belongsTo.transform.parent.SafeActive(this.status == null && this.statusType.singleValue == "Secret");
			if (this.status == null)
			{
				this.belongsTo.options = SandboxDefine.players;
				this.belongsTo.values = new List<string>();
			}
			this.affectedPlayerIndice.options = SandboxDefine.players;
			this.affectedPlayerIndice.values = ((this.status != null) ? this.status.AffectedPlayerIndices.Select(new Func<uint, string>(SandboxUtils.PlayerIndexToString)).ToList<string>() : new List<string>());
			this.affectedFighterIndice.options = (from x in this.battleState.Fighters
			where x.IsAlive
			select x.FighterIndex into x
			select x.ToString()).ToList<string>();
			List<string> values = new List<string>();
			if (this.status != null)
			{
				values = (from x in this.status.AffectedFighterIndices
				select x.ToString()).ToList<string>();
			}
			else if (this.viewData.fighterIndex != null)
			{
				values = new List<string>
				{
					this.viewData.fighterIndex.Value.ToString()
				};
			}
			this.affectedFighterIndice.values = values;
			this.countdownType.ClearOptions();
			this.countdownType.AddOptions(DurationDefine.types);
			if (this.status != null && this.status.Countdown.IsSome)
			{
				this.countdownType.value = DurationDefine.types.IndexOf(this.status.Countdown.Variant.GetType().Name);
				this.countdownValue.text = this.status.Countdown.ValueOrDefault.Value.ToString();
			}
			else
			{
				this.countdownValue.text = 4.ToString();
			}
			list = new List<string>(DurationDefine.types);
			list.Remove("none");
			this.durationType.ClearOptions();
			this.durationType.AddOptions(list);
			if (this.status != null)
			{
				this.durationType.value = list.IndexOf(this.status.Duration.Variant.GetType().Name);
				this.durationValue.text = this.status.Duration.Value.ToString();
			}
			else
			{
				this.durationValue.text = 4.ToString();
			}
			this.stack.text = ((this.status != null) ? this.status.Stacks.ToString() : "1");
			this.maxStack.text = ((this.status != null) ? this.status.MaxStacks.ToString() : "100");
		}

		// Token: 0x06008FB0 RID: 36784 RVA: 0x00157DA8 File Offset: 0x00155FA8
		private void SubmitOne()
		{
			Status status = new Status();
			UpsertStatusDialog.ViewData viewData = this.viewData;
			if (((viewData != null) ? viewData.status : null) != null)
			{
				status.status_id = new uint?(this.viewData.status.Info.Id);
			}
			status.info = new StatusInfo
			{
				status_code = this.statusCode.singleValue,
				status_type = this.statusType.singleValue
			};
			status.affected_player_indices = this.affectedPlayerIndice.values.Select(new Func<string, int>(SandboxUtils.PlayerIndexToInt)).ToList<int>();
			status.affected_fighter_indices = this.affectedFighterIndice.values.Select(new Func<string, int>(int.Parse)).ToList<int>();
			if (status.affected_player_indices.Count == 0)
			{
				status.affected_player_indices = null;
			}
			if (status.affected_fighter_indices.Count == 0)
			{
				status.affected_fighter_indices = null;
			}
			string text = this.countdownType.options[this.countdownType.value].text;
			if (text != "none")
			{
				status.countdown = new Duration
				{
					type = text
				};
				if (status.countdown.type == "turns")
				{
					status.countdown.turns = new int?(int.Parse(this.countdownValue.text));
				}
				else if (status.countdown.type == "uses")
				{
					status.countdown.uses = new int?(int.Parse(this.countdownValue.text));
				}
			}
			status.duration = new Duration
			{
				type = this.durationType.options[this.durationType.value].text
			};
			if (status.duration.type == "turns")
			{
				status.duration.turns = new int?(int.Parse(this.durationValue.text));
			}
			else if (status.duration.type == "uses")
			{
				status.duration.uses = new int?(int.Parse(this.countdownValue.text));
			}
			status.stacks = new uint?(uint.Parse(this.stack.text));
			status.max_stacks = new uint?(uint.Parse(this.maxStack.text));
			UpdateBattleState updateBattleState = new UpdateBattleState();
			if (status.info.status_type == "Secret")
			{
				updateBattleState.player_secrets = new List<PlayerSecret>
				{
					new PlayerSecret
					{
						player_index = new int?(SandboxUtils.PlayerIndexToInt(this.belongsTo.singleValue)),
						statuses = new List<Status>
						{
							status
						}
					}
				};
			}
			else
			{
				updateBattleState.statuses = new List<Status>
				{
					status
				};
			}
			this.battleController.connection.Request(RequestJsons.UpdateBattleState(updateBattleState));
			UpsertStatusDialog.ViewData viewData2 = this.viewData;
			if (viewData2 == null)
			{
				return;
			}
			System.Action onSubmitOne = viewData2.onSubmitOne;
			if (onSubmitOne == null)
			{
				return;
			}
			onSubmitOne();
		}

		// Token: 0x06008FB1 RID: 36785 RVA: 0x001580C0 File Offset: 0x001562C0
		protected override void OnHided()
		{
			UpsertStatusDialog.ViewData viewData = this.viewData;
			if (viewData == null)
			{
				return;
			}
			System.Action onHidden = viewData.onHidden;
			if (onHidden == null)
			{
				return;
			}
			onHidden();
		}

		// Token: 0x06008FB2 RID: 36786 RVA: 0x001580DC File Offset: 0x001562DC
		[Button]
		public void OnSubmitAndClose()
		{
			this.SubmitOne();
			this.Hide();
		}

		// Token: 0x06008FB3 RID: 36787 RVA: 0x001580EA File Offset: 0x001562EA
		[Button]
		public void OnSubmitAndCreateNext()
		{
			this.SubmitOne();
			this.OnBeforeShow(this.viewData);
			this.OnShown();
		}

		// Token: 0x04004595 RID: 17813
		public MassSelection statusCode;

		// Token: 0x04004596 RID: 17814
		public MassSelection statusType;

		// Token: 0x04004597 RID: 17815
		public MassSelection belongsTo;

		// Token: 0x04004598 RID: 17816
		public MassSelection affectedPlayerIndice;

		// Token: 0x04004599 RID: 17817
		public MassSelection affectedFighterIndice;

		// Token: 0x0400459A RID: 17818
		public TMP_Dropdown countdownType;

		// Token: 0x0400459B RID: 17819
		public TMP_InputField countdownValue;

		// Token: 0x0400459C RID: 17820
		public TMP_Dropdown durationType;

		// Token: 0x0400459D RID: 17821
		public TMP_InputField durationValue;

		// Token: 0x0400459E RID: 17822
		public TMP_InputField stack;

		// Token: 0x0400459F RID: 17823
		public TMP_InputField maxStack;

		// Token: 0x040045A0 RID: 17824
		private UpsertStatusDialog.ViewData viewData;

		// Token: 0x040045A1 RID: 17825
		private BattleController battleController;

		// Token: 0x02001354 RID: 4948
		public class ViewData
		{
			// Token: 0x040045A2 RID: 17826
			public int? fighterIndex;

			// Token: 0x040045A3 RID: 17827
			public StatusState status;

			// Token: 0x040045A4 RID: 17828
			public System.Action onSubmitOne;

			// Token: 0x040045A5 RID: 17829
			public System.Action onHidden;
		}
	}
}
