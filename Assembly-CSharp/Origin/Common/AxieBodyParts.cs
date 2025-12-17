using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200051D RID: 1309
	public sealed class AxieBodyParts : IState
	{
		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x0600411B RID: 16667 RVA: 0x0006FCED File Offset: 0x0006DEED
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x0600411C RID: 16668 RVA: 0x0006FCF5 File Offset: 0x0006DEF5
		// (set) Token: 0x0600411D RID: 16669 RVA: 0x0006FCFD File Offset: 0x0006DEFD
		public AxiePartGroup Eyes { get; set; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x0600411E RID: 16670 RVA: 0x0006FD06 File Offset: 0x0006DF06
		// (set) Token: 0x0600411F RID: 16671 RVA: 0x0006FD0E File Offset: 0x0006DF0E
		public AxiePartGroup Ears { get; set; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06004120 RID: 16672 RVA: 0x0006FD17 File Offset: 0x0006DF17
		// (set) Token: 0x06004121 RID: 16673 RVA: 0x0006FD1F File Offset: 0x0006DF1F
		public AxiePartGroup Mouth { get; set; }

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06004122 RID: 16674 RVA: 0x0006FD28 File Offset: 0x0006DF28
		// (set) Token: 0x06004123 RID: 16675 RVA: 0x0006FD30 File Offset: 0x0006DF30
		public AxiePartGroup Horn { get; set; }

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x0006FD39 File Offset: 0x0006DF39
		// (set) Token: 0x06004125 RID: 16677 RVA: 0x0006FD41 File Offset: 0x0006DF41
		public AxiePartGroup Back { get; set; }

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x0006FD4A File Offset: 0x0006DF4A
		// (set) Token: 0x06004127 RID: 16679 RVA: 0x0006FD52 File Offset: 0x0006DF52
		public AxiePartGroup Tail { get; set; }

		// Token: 0x06004128 RID: 16680 RVA: 0x0006FD5C File Offset: 0x0006DF5C
		public AxieBodyParts(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Eyes = new AxiePartGroup(this.Path.GetNested(0U));
			this.Ears = new AxiePartGroup(this.Path.GetNested(1U));
			this.Mouth = new AxiePartGroup(this.Path.GetNested(2U));
			this.Horn = new AxiePartGroup(this.Path.GetNested(3U));
			this.Back = new AxiePartGroup(this.Path.GetNested(4U));
			this.Tail = new AxiePartGroup(this.Path.GetNested(5U));
		}

		// Token: 0x14000276 RID: 630
		// (add) Token: 0x06004129 RID: 16681 RVA: 0x0006FE0C File Offset: 0x0006E00C
		// (remove) Token: 0x0600412A RID: 16682 RVA: 0x0006FE40 File Offset: 0x0006E040
		public static event EventHandler<FieldUpdateEventArgs<AxiePartGroup, AxieBodyParts>> OnEyesUpdate;

		// Token: 0x14000277 RID: 631
		// (add) Token: 0x0600412B RID: 16683 RVA: 0x0006FE74 File Offset: 0x0006E074
		// (remove) Token: 0x0600412C RID: 16684 RVA: 0x0006FEA8 File Offset: 0x0006E0A8
		public static event EventHandler<FieldUpdateEventArgs<AxiePartGroup, AxieBodyParts>> OnEarsUpdate;

		// Token: 0x14000278 RID: 632
		// (add) Token: 0x0600412D RID: 16685 RVA: 0x0006FEDC File Offset: 0x0006E0DC
		// (remove) Token: 0x0600412E RID: 16686 RVA: 0x0006FF10 File Offset: 0x0006E110
		public static event EventHandler<FieldUpdateEventArgs<AxiePartGroup, AxieBodyParts>> OnMouthUpdate;

		// Token: 0x14000279 RID: 633
		// (add) Token: 0x0600412F RID: 16687 RVA: 0x0006FF44 File Offset: 0x0006E144
		// (remove) Token: 0x06004130 RID: 16688 RVA: 0x0006FF78 File Offset: 0x0006E178
		public static event EventHandler<FieldUpdateEventArgs<AxiePartGroup, AxieBodyParts>> OnHornUpdate;

		// Token: 0x1400027A RID: 634
		// (add) Token: 0x06004131 RID: 16689 RVA: 0x0006FFAC File Offset: 0x0006E1AC
		// (remove) Token: 0x06004132 RID: 16690 RVA: 0x0006FFE0 File Offset: 0x0006E1E0
		public static event EventHandler<FieldUpdateEventArgs<AxiePartGroup, AxieBodyParts>> OnBackUpdate;

		// Token: 0x1400027B RID: 635
		// (add) Token: 0x06004133 RID: 16691 RVA: 0x00070014 File Offset: 0x0006E214
		// (remove) Token: 0x06004134 RID: 16692 RVA: 0x00070048 File Offset: 0x0006E248
		public static event EventHandler<FieldUpdateEventArgs<AxiePartGroup, AxieBodyParts>> OnTailUpdate;

		// Token: 0x06004135 RID: 16693 RVA: 0x0007007B File Offset: 0x0006E27B
		public static void ClearEyesUpdateHandlers()
		{
			AxieBodyParts.OnEyesUpdate = null;
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x00070083 File Offset: 0x0006E283
		public static void ClearEarsUpdateHandlers()
		{
			AxieBodyParts.OnEarsUpdate = null;
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x0007008B File Offset: 0x0006E28B
		public static void ClearMouthUpdateHandlers()
		{
			AxieBodyParts.OnMouthUpdate = null;
		}

		// Token: 0x06004138 RID: 16696 RVA: 0x00070093 File Offset: 0x0006E293
		public static void ClearHornUpdateHandlers()
		{
			AxieBodyParts.OnHornUpdate = null;
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x0007009B File Offset: 0x0006E29B
		public static void ClearBackUpdateHandlers()
		{
			AxieBodyParts.OnBackUpdate = null;
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x000700A3 File Offset: 0x0006E2A3
		public static void ClearTailUpdateHandlers()
		{
			AxieBodyParts.OnTailUpdate = null;
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x000700AB File Offset: 0x0006E2AB
		public static void ClearUpdateHandlers()
		{
			AxieBodyParts.OnEyesUpdate = null;
			AxieBodyParts.OnEarsUpdate = null;
			AxieBodyParts.OnMouthUpdate = null;
			AxieBodyParts.OnHornUpdate = null;
			AxieBodyParts.OnBackUpdate = null;
			AxieBodyParts.OnTailUpdate = null;
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x000700D1 File Offset: 0x0006E2D1
		public static AxieBodyParts Deserialize(IReader reader, Path path = null)
		{
			AxieBodyParts axieBodyParts = new AxieBodyParts(path);
			axieBodyParts.Replace(reader, false);
			return axieBodyParts;
		}

		// Token: 0x0600413D RID: 16701 RVA: 0x000700E4 File Offset: 0x0006E2E4
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x00070144 File Offset: 0x0006E344
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return this.Eyes;
			case 1U:
				return this.Ears;
			case 2U:
				return this.Mouth;
			case 3U:
				return this.Horn;
			case 4U:
				return this.Back;
			case 5U:
				return this.Tail;
			default:
				return null;
			}
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x0007019C File Offset: 0x0006E39C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Eyes = this.MaybeNotify<AxiePartGroup>(0U, AxiePartGroup.Deserialize(reader, this.Path.GetNested(0U)), this.Eyes, AxieBodyParts.OnEyesUpdate, shouldNotify);
				return;
			case 1U:
				this.Ears = this.MaybeNotify<AxiePartGroup>(1U, AxiePartGroup.Deserialize(reader, this.Path.GetNested(1U)), this.Ears, AxieBodyParts.OnEarsUpdate, shouldNotify);
				return;
			case 2U:
				this.Mouth = this.MaybeNotify<AxiePartGroup>(2U, AxiePartGroup.Deserialize(reader, this.Path.GetNested(2U)), this.Mouth, AxieBodyParts.OnMouthUpdate, shouldNotify);
				return;
			case 3U:
				this.Horn = this.MaybeNotify<AxiePartGroup>(3U, AxiePartGroup.Deserialize(reader, this.Path.GetNested(3U)), this.Horn, AxieBodyParts.OnHornUpdate, shouldNotify);
				return;
			case 4U:
				this.Back = this.MaybeNotify<AxiePartGroup>(4U, AxiePartGroup.Deserialize(reader, this.Path.GetNested(4U)), this.Back, AxieBodyParts.OnBackUpdate, shouldNotify);
				return;
			case 5U:
				this.Tail = this.MaybeNotify<AxiePartGroup>(5U, AxiePartGroup.Deserialize(reader, this.Path.GetNested(5U)), this.Tail, AxieBodyParts.OnTailUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06004140 RID: 16704 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004141 RID: 16705 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x000702E4 File Offset: 0x0006E4E4
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBodyParts>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, AxieBodyParts> e = new FieldUpdateEventArgs<TValue, AxieBodyParts>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x06004144 RID: 16708 RVA: 0x00070310 File Offset: 0x0006E510
		public List<string> GetAbilities()
		{
			List<AxiePartGroup> list = new List<AxiePartGroup>();
			list.Add(this.Eyes);
			list.Add(this.Ears);
			list.Add(this.Mouth);
			list.Add(this.Horn);
			list.Add(this.Back);
			list.Add(this.Tail);
			return list.Select(delegate(AxiePartGroup x)
			{
				CharacterClass arg = x.Dominant.PartClass();
				AxiePartType arg2 = x.Dominant.PartType();
				uint num = x.Dominant.PartValue();
				return string.Format("{0}-{1}-{2:D2}", arg2, arg, num).ToLower();
			}).ToList<string>();
		}
	}
}
