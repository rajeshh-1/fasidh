using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Axie
{
	// Token: 0x02000EF1 RID: 3825
	public class Part : IEquatable<Part>
	{
		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06007B88 RID: 31624 RVA: 0x00113E87 File Offset: 0x00112087
		public string abilityId
		{
			get
			{
				return string.Format("{0}-{1}-{2:D2}", this.@class, this.type, this.index).ToLower();
			}
		}

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x06007B89 RID: 31625 RVA: 0x00113EBC File Offset: 0x001120BC
		public string abilityStageId
		{
			get
			{
				return string.Format("{0}-{1}-{2:D2}-{3:D2}", new object[]
				{
					this.@class,
					this.type,
					this.index,
					this.stage
				}).ToLower();
			}
		}

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x06007B8A RID: 31626 RVA: 0x00113F16 File Offset: 0x00112116
		[JsonIgnore]
		public string SkinName
		{
			get
			{
				return HttpConstants.Current.axieGeneMap.GetPartSkin(this.skin);
			}
		}

		// Token: 0x06007B8B RID: 31627 RVA: 0x00113F2D File Offset: 0x0011212D
		public bool Equals(Part other)
		{
			return !(other == null) && this.abilityStageId == other.abilityStageId;
		}

		// Token: 0x06007B8C RID: 31628 RVA: 0x00113F4C File Offset: 0x0011214C
		public override bool Equals(object other)
		{
			Part part = other as Part;
			return part != null && this.Equals(part);
		}

		// Token: 0x06007B8D RID: 31629 RVA: 0x00113F6C File Offset: 0x0011216C
		public override int GetHashCode()
		{
			return this.abilityStageId.GetHashCode();
		}

		// Token: 0x06007B8E RID: 31630 RVA: 0x00113F79 File Offset: 0x00112179
		public static bool operator ==(Part left, Part right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x06007B8F RID: 31631 RVA: 0x00113F8A File Offset: 0x0011218A
		public static bool operator !=(Part left, Part right)
		{
			return !(left == right);
		}

		// Token: 0x0400366A RID: 13930
		[JsonProperty("part_class")]
		[JsonConverter(typeof(StringEnumConverter))]
		public AxieClass @class;

		// Token: 0x0400366B RID: 13931
		[JsonProperty("index_id")]
		public int index;

		// Token: 0x0400366C RID: 13932
		[JsonProperty("part_value")]
		public int value;

		// Token: 0x0400366D RID: 13933
		[JsonProperty("part_type")]
		public PartType type;

		// Token: 0x0400366E RID: 13934
		[JsonProperty("part_skin")]
		public int skin;

		// Token: 0x0400366F RID: 13935
		[JsonProperty("part_stage")]
		public int stage;

		// Token: 0x04003670 RID: 13936
		[JsonIgnore]
		public bool isMorphed;
	}
}
