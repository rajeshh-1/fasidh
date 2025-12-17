using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005BE RID: 1470
	public sealed class AxiePartGroup : IState
	{
		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06004AF2 RID: 19186 RVA: 0x0007C6D1 File Offset: 0x0007A8D1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06004AF3 RID: 19187 RVA: 0x0007C6D9 File Offset: 0x0007A8D9
		// (set) Token: 0x06004AF4 RID: 19188 RVA: 0x0007C6E1 File Offset: 0x0007A8E1
		public AxiePart Dominant { get; set; }

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06004AF5 RID: 19189 RVA: 0x0007C6EA File Offset: 0x0007A8EA
		// (set) Token: 0x06004AF6 RID: 19190 RVA: 0x0007C6F2 File Offset: 0x0007A8F2
		public byte Stage { get; set; }

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06004AF7 RID: 19191 RVA: 0x0007C6FB File Offset: 0x0007A8FB
		// (set) Token: 0x06004AF8 RID: 19192 RVA: 0x0007C703 File Offset: 0x0007A903
		public Vector<AxiePart> Recessives { get; set; }

		// Token: 0x06004AF9 RID: 19193 RVA: 0x0007C70C File Offset: 0x0007A90C
		public AxiePartGroup(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Dominant = new AxiePart(this.Path.GetNested(0U));
			this.Recessives = new Vector<AxiePart>(this.Path.GetNested(2U), null);
		}

		// Token: 0x140002BC RID: 700
		// (add) Token: 0x06004AFA RID: 19194 RVA: 0x0007C760 File Offset: 0x0007A960
		// (remove) Token: 0x06004AFB RID: 19195 RVA: 0x0007C794 File Offset: 0x0007A994
		public static event EventHandler<FieldUpdateEventArgs<AxiePart, AxiePartGroup>> OnDominantUpdate;

		// Token: 0x140002BD RID: 701
		// (add) Token: 0x06004AFC RID: 19196 RVA: 0x0007C7C8 File Offset: 0x0007A9C8
		// (remove) Token: 0x06004AFD RID: 19197 RVA: 0x0007C7FC File Offset: 0x0007A9FC
		public static event EventHandler<FieldUpdateEventArgs<byte, AxiePartGroup>> OnStageUpdate;

		// Token: 0x140002BE RID: 702
		// (add) Token: 0x06004AFE RID: 19198 RVA: 0x0007C830 File Offset: 0x0007AA30
		// (remove) Token: 0x06004AFF RID: 19199 RVA: 0x0007C864 File Offset: 0x0007AA64
		public static event EventHandler<FieldUpdateEventArgs<Vector<AxiePart>, AxiePartGroup>> OnRecessivesUpdate;

		// Token: 0x06004B00 RID: 19200 RVA: 0x0007C897 File Offset: 0x0007AA97
		public static void ClearDominantUpdateHandlers()
		{
			AxiePartGroup.OnDominantUpdate = null;
		}

		// Token: 0x06004B01 RID: 19201 RVA: 0x0007C89F File Offset: 0x0007AA9F
		public static void ClearStageUpdateHandlers()
		{
			AxiePartGroup.OnStageUpdate = null;
		}

		// Token: 0x06004B02 RID: 19202 RVA: 0x0007C8A7 File Offset: 0x0007AAA7
		public static void ClearRecessivesUpdateHandlers()
		{
			AxiePartGroup.OnRecessivesUpdate = null;
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x0007C8AF File Offset: 0x0007AAAF
		public static void ClearUpdateHandlers()
		{
			AxiePartGroup.OnDominantUpdate = null;
			AxiePartGroup.OnStageUpdate = null;
			AxiePartGroup.OnRecessivesUpdate = null;
		}

		// Token: 0x06004B04 RID: 19204 RVA: 0x0007C8C3 File Offset: 0x0007AAC3
		public static AxiePartGroup Deserialize(IReader reader, Path path = null)
		{
			AxiePartGroup axiePartGroup = new AxiePartGroup(path);
			axiePartGroup.Replace(reader, false);
			return axiePartGroup;
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x0007C8D4 File Offset: 0x0007AAD4
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Varint);
			case 2U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x0007C913 File Offset: 0x0007AB13
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.Dominant;
			}
			if (tag != 2U)
			{
				return null;
			}
			return this.Recessives;
		}

		// Token: 0x06004B07 RID: 19207 RVA: 0x0007C930 File Offset: 0x0007AB30
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Dominant = this.MaybeNotify<AxiePart>(0U, AxiePart.Deserialize(reader, this.Path.GetNested(0U)), this.Dominant, AxiePartGroup.OnDominantUpdate, shouldNotify);
				return;
			case 1U:
				this.Stage = this.MaybeNotify<byte>(1U, reader.ReadByte(), this.Stage, AxiePartGroup.OnStageUpdate, shouldNotify);
				return;
			case 2U:
				this.Recessives = this.MaybeNotify<Vector<AxiePart>>(2U, Vector<AxiePart>.Deserialize(reader, this.Path.GetNested(2U)), this.Recessives, AxiePartGroup.OnRecessivesUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06004B08 RID: 19208 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B09 RID: 19209 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B0A RID: 19210 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x0007C9D4 File Offset: 0x0007ABD4
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePartGroup>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, AxiePartGroup> e = new FieldUpdateEventArgs<TValue, AxiePartGroup>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
