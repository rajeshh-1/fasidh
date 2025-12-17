using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010FE RID: 4350
	public class Mission : IIdentifiable
	{
		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06008446 RID: 33862 RVA: 0x00131845 File Offset: 0x0012FA45
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x06008447 RID: 33863 RVA: 0x0013184D File Offset: 0x0012FA4D
		public Mission.State GetState(Mission.Milestone milestone)
		{
			if (milestone.isClaimed)
			{
				return Mission.State.Claimed;
			}
			if (this.point >= milestone.point)
			{
				return Mission.State.Completed;
			}
			return Mission.State.InProgress;
		}

		// Token: 0x06008448 RID: 33864 RVA: 0x0013186C File Offset: 0x0012FA6C
		public Mission.Quest GetQuest(string id)
		{
			List<Mission.Quest> list = this.quests;
			if (list == null)
			{
				return null;
			}
			return list.Find((Mission.Quest quest) => quest.questID == id);
		}

		// Token: 0x06008449 RID: 33865 RVA: 0x001318A3 File Offset: 0x0012FAA3
		public bool HasAnyClaimableMissionRewards()
		{
			List<Mission.Quest> list = this.quests;
			if (list == null)
			{
				return false;
			}
			return list.Any((Mission.Quest quest) => quest.State == Mission.State.Completed);
		}

		// Token: 0x0600844A RID: 33866 RVA: 0x001318D5 File Offset: 0x0012FAD5
		public bool HasAnyClaimableMilestoneRewards()
		{
			List<Mission.Milestone> list = this.milestones;
			return list != null && list.Any((Mission.Milestone milestone) => this.GetState(milestone) == Mission.State.Completed);
		}

		// Token: 0x0600844B RID: 33867 RVA: 0x001318F4 File Offset: 0x0012FAF4
		public bool HasAnyClaimableRewards()
		{
			return this.HasAnyClaimableMissionRewards() || this.HasAnyClaimableMilestoneRewards();
		}

		// Token: 0x0600844C RID: 33868 RVA: 0x00131908 File Offset: 0x0012FB08
		public void SortQuestsAndMilestones()
		{
			for (int i = 0; i < this.milestones.Count; i++)
			{
				this.milestones[i].index = i;
			}
			this.quests.Sort(delegate(Mission.Quest quest1, Mission.Quest quest2)
			{
				if (quest1.State != quest2.State)
				{
					return quest1.State.CompareTo(quest2.State);
				}
				return quest1.displayOrder.CompareTo(quest2.displayOrder);
			});
		}

		// Token: 0x04003DD5 RID: 15829
		public string id;

		// Token: 0x04003DD6 RID: 15830
		public string name;

		// Token: 0x04003DD7 RID: 15831
		public string description;

		// Token: 0x04003DD8 RID: 15832
		public int point;

		// Token: 0x04003DD9 RID: 15833
		public int displayOrder;

		// Token: 0x04003DDA RID: 15834
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime startTime;

		// Token: 0x04003DDB RID: 15835
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime endTime;

		// Token: 0x04003DDC RID: 15836
		public List<Mission.Quest> quests;

		// Token: 0x04003DDD RID: 15837
		public List<Mission.Milestone> milestones;

		// Token: 0x020010FF RID: 4351
		public enum State
		{
			// Token: 0x04003DDF RID: 15839
			[EnumMember(Value = "in_progress")]
			InProgress = 1,
			// Token: 0x04003DE0 RID: 15840
			[EnumMember(Value = "completed")]
			Completed = 0,
			// Token: 0x04003DE1 RID: 15841
			[EnumMember(Value = "claimed")]
			Claimed = 2
		}

		// Token: 0x02001100 RID: 4352
		public class Milestone : IItemPackRef
		{
			// Token: 0x170016E3 RID: 5859
			// (get) Token: 0x0600844F RID: 33871 RVA: 0x00131973 File Offset: 0x0012FB73
			public string ItemPackId
			{
				get
				{
					return this.reward;
				}
			}

			// Token: 0x04003DE2 RID: 15842
			public int index;

			// Token: 0x04003DE3 RID: 15843
			public int point;

			// Token: 0x04003DE4 RID: 15844
			public string reward;

			// Token: 0x04003DE5 RID: 15845
			public string boxImage;

			// Token: 0x04003DE6 RID: 15846
			public bool isClaimed;
		}

		// Token: 0x02001101 RID: 4353
		public class Quest : IItemPackRef
		{
			// Token: 0x170016E4 RID: 5860
			// (get) Token: 0x06008451 RID: 33873 RVA: 0x0013197B File Offset: 0x0012FB7B
			public string Name
			{
				get
				{
					return I2L.SafeGet("Mission/mission_name_" + this.questID, null, null);
				}
			}

			// Token: 0x170016E5 RID: 5861
			// (get) Token: 0x06008452 RID: 33874 RVA: 0x00131994 File Offset: 0x0012FB94
			public string Desc
			{
				get
				{
					return I2L.SafeGet("Mission/mission_desc_" + this.questID, null, null);
				}
			}

			// Token: 0x170016E6 RID: 5862
			// (get) Token: 0x06008453 RID: 33875 RVA: 0x001319AD File Offset: 0x0012FBAD
			public Mission.State State
			{
				get
				{
					if (this.isClaimed)
					{
						return Mission.State.Claimed;
					}
					if (this.progress >= this.total)
					{
						return Mission.State.Completed;
					}
					return Mission.State.InProgress;
				}
			}

			// Token: 0x170016E7 RID: 5863
			// (get) Token: 0x06008454 RID: 33876 RVA: 0x001319CA File Offset: 0x0012FBCA
			public string ItemPackId
			{
				get
				{
					return this.reward;
				}
			}

			// Token: 0x06008455 RID: 33877 RVA: 0x001319D4 File Offset: 0x0012FBD4
			public bool UpdateProgress(int value)
			{
				Mission.State state = this.State;
				this.progress = value;
				Mission.State state2 = this.State;
				return state != state2 && state2 == Mission.State.Completed;
			}

			// Token: 0x04003DE7 RID: 15847
			public string questID;

			// Token: 0x04003DE8 RID: 15848
			[JsonProperty("maxCompletion")]
			public int total;

			// Token: 0x04003DE9 RID: 15849
			[JsonProperty("count")]
			public int progress;

			// Token: 0x04003DEA RID: 15850
			public int point;

			// Token: 0x04003DEB RID: 15851
			public string reward;

			// Token: 0x04003DEC RID: 15852
			public bool isClaimed;

			// Token: 0x04003DED RID: 15853
			public int displayOrder;

			// Token: 0x04003DEE RID: 15854
			[JsonProperty("isBonusQuest")]
			public bool isBonus;

			// Token: 0x04003DEF RID: 15855
			[JsonConverter(typeof(UTCDateTimeConverter))]
			public DateTime endTime;

			// Token: 0x04003DF0 RID: 15856
			public string action;
		}
	}
}
