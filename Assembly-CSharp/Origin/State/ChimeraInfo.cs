using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000415 RID: 1045
	public sealed class ChimeraInfo : IState
	{
		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x060031B8 RID: 12728 RVA: 0x0005D015 File Offset: 0x0005B215
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x060031B9 RID: 12729 RVA: 0x0005D01D File Offset: 0x0005B21D
		// (set) Token: 0x060031BA RID: 12730 RVA: 0x0005D025 File Offset: 0x0005B225
		public ChimeraKind ChimeraKind { get; set; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x060031BB RID: 12731 RVA: 0x0005D02E File Offset: 0x0005B22E
		// (set) Token: 0x060031BC RID: 12732 RVA: 0x0005D036 File Offset: 0x0005B236
		public uint Wave { get; set; }

		// Token: 0x060031BD RID: 12733 RVA: 0x0005D03F File Offset: 0x0005B23F
		public ChimeraInfo(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.ChimeraKind = new ChimeraKind(this.Path.GetNested(0U));
		}

		// Token: 0x1400021B RID: 539
		// (add) Token: 0x060031BE RID: 12734 RVA: 0x0005D070 File Offset: 0x0005B270
		// (remove) Token: 0x060031BF RID: 12735 RVA: 0x0005D0A4 File Offset: 0x0005B2A4
		public static event EventHandler<FieldUpdateEventArgs<ChimeraKind, ChimeraInfo>> OnChimeraKindUpdate;

		// Token: 0x1400021C RID: 540
		// (add) Token: 0x060031C0 RID: 12736 RVA: 0x0005D0D8 File Offset: 0x0005B2D8
		// (remove) Token: 0x060031C1 RID: 12737 RVA: 0x0005D10C File Offset: 0x0005B30C
		public static event EventHandler<FieldUpdateEventArgs<uint, ChimeraInfo>> OnWaveUpdate;

		// Token: 0x060031C2 RID: 12738 RVA: 0x0005D13F File Offset: 0x0005B33F
		public static void ClearChimeraKindUpdateHandlers()
		{
			ChimeraInfo.OnChimeraKindUpdate = null;
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x0005D147 File Offset: 0x0005B347
		public static void ClearWaveUpdateHandlers()
		{
			ChimeraInfo.OnWaveUpdate = null;
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x0005D14F File Offset: 0x0005B34F
		public static void ClearUpdateHandlers()
		{
			ChimeraInfo.OnChimeraKindUpdate = null;
			ChimeraInfo.OnWaveUpdate = null;
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x0005D15D File Offset: 0x0005B35D
		public static ChimeraInfo Deserialize(IReader reader, Path path = null)
		{
			ChimeraInfo chimeraInfo = new ChimeraInfo(path);
			chimeraInfo.Replace(reader, false);
			return chimeraInfo;
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x0005D170 File Offset: 0x0005B370
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			if (tag != 2U)
			{
				return null;
			}
			return new WireType?(WireType.Varint);
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x0005D19D File Offset: 0x0005B39D
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.ChimeraKind;
			}
			return null;
		}

		// Token: 0x060031C8 RID: 12744 RVA: 0x0005D1AC File Offset: 0x0005B3AC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.ChimeraKind = this.MaybeNotify<ChimeraKind>(0U, ChimeraKind.Deserialize(reader, this.Path.GetNested(0U)), this.ChimeraKind, ChimeraInfo.OnChimeraKindUpdate, shouldNotify);
				return;
			}
			if (tag != 2U)
			{
				reader.SkipField(wireType);
				return;
			}
			this.Wave = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.Wave, ChimeraInfo.OnWaveUpdate, shouldNotify);
		}

		// Token: 0x060031C9 RID: 12745 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031CB RID: 12747 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x0005D218 File Offset: 0x0005B418
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraInfo>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, ChimeraInfo> e = new FieldUpdateEventArgs<TValue, ChimeraInfo>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
