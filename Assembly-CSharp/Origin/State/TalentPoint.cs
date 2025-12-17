using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000458 RID: 1112
	public sealed class TalentPoint : IState
	{
		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060035FB RID: 13819 RVA: 0x00062BA5 File Offset: 0x00060DA5
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x00062BAD File Offset: 0x00060DAD
		// (set) Token: 0x060035FD RID: 13821 RVA: 0x00062BB5 File Offset: 0x00060DB5
		public byte Stage { get; set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060035FE RID: 13822 RVA: 0x00062BBE File Offset: 0x00060DBE
		// (set) Token: 0x060035FF RID: 13823 RVA: 0x00062BC6 File Offset: 0x00060DC6
		public byte Value { get; set; }

		// Token: 0x06003600 RID: 13824 RVA: 0x00062BCF File Offset: 0x00060DCF
		public TalentPoint(Path path = null)
		{
			this.Path = (path ?? Path.Root);
		}

		// Token: 0x14000249 RID: 585
		// (add) Token: 0x06003601 RID: 13825 RVA: 0x00062BE8 File Offset: 0x00060DE8
		// (remove) Token: 0x06003602 RID: 13826 RVA: 0x00062C1C File Offset: 0x00060E1C
		public static event EventHandler<FieldUpdateEventArgs<byte, TalentPoint>> OnStageUpdate;

		// Token: 0x1400024A RID: 586
		// (add) Token: 0x06003603 RID: 13827 RVA: 0x00062C50 File Offset: 0x00060E50
		// (remove) Token: 0x06003604 RID: 13828 RVA: 0x00062C84 File Offset: 0x00060E84
		public static event EventHandler<FieldUpdateEventArgs<byte, TalentPoint>> OnValueUpdate;

		// Token: 0x06003605 RID: 13829 RVA: 0x00062CB7 File Offset: 0x00060EB7
		public static void ClearStageUpdateHandlers()
		{
			TalentPoint.OnStageUpdate = null;
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x00062CBF File Offset: 0x00060EBF
		public static void ClearValueUpdateHandlers()
		{
			TalentPoint.OnValueUpdate = null;
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x00062CC7 File Offset: 0x00060EC7
		public static void ClearUpdateHandlers()
		{
			TalentPoint.OnStageUpdate = null;
			TalentPoint.OnValueUpdate = null;
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x00062CD5 File Offset: 0x00060ED5
		public static TalentPoint Deserialize(IReader reader, Path path = null)
		{
			TalentPoint talentPoint = new TalentPoint(path);
			talentPoint.Replace(reader, false);
			return talentPoint;
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x00062CE8 File Offset: 0x00060EE8
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Varint);
			}
			if (tag != 1U)
			{
				return null;
			}
			return new WireType?(WireType.Varint);
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x0001F930 File Offset: 0x0001DB30
		public IState GetNested(uint tag)
		{
			return null;
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x00062D18 File Offset: 0x00060F18
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.Stage = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.Stage, TalentPoint.OnStageUpdate, shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipField(wireType);
				return;
			}
			this.Value = this.MaybeNotify<byte>(1U, reader.ReadByte(), this.Value, TalentPoint.OnValueUpdate, shouldNotify);
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x00062D78 File Offset: 0x00060F78
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentPoint>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, TalentPoint> e = new FieldUpdateEventArgs<TValue, TalentPoint>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
