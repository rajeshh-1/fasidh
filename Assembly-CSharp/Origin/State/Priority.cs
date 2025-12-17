using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200043D RID: 1085
	public sealed class Priority : IEnumState, IState
	{
		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06003411 RID: 13329 RVA: 0x0005FD7D File Offset: 0x0005DF7D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06003412 RID: 13330 RVA: 0x0005FD85 File Offset: 0x0005DF85
		// (set) Token: 0x06003413 RID: 13331 RVA: 0x0005FD8D File Offset: 0x0005DF8D
		public uint Tag { get; set; }

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06003414 RID: 13332 RVA: 0x0005FD96 File Offset: 0x0005DF96
		// (set) Token: 0x06003415 RID: 13333 RVA: 0x0005FD9E File Offset: 0x0005DF9E
		public IState Variant { get; set; }

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06003416 RID: 13334 RVA: 0x0005FDA7 File Offset: 0x0005DFA7
		[JsonIgnore]
		public Priority.Basic BasicVariant
		{
			get
			{
				return this.Variant as Priority.Basic;
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06003417 RID: 13335 RVA: 0x0005FDB4 File Offset: 0x0005DFB4
		[JsonIgnore]
		public Priority.Replace ReplaceVariant
		{
			get
			{
				return this.Variant as Priority.Replace;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06003418 RID: 13336 RVA: 0x0005FDC1 File Offset: 0x0005DFC1
		[JsonIgnore]
		public Priority.Bonus BonusVariant
		{
			get
			{
				return this.Variant as Priority.Bonus;
			}
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x0005FDCE File Offset: 0x0005DFCE
		public Priority(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x0005FDD8 File Offset: 0x0005DFD8
		public Priority(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new Priority.Basic(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new Priority.Replace(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new Priority.Bonus(this.Path.GetNested(2U));
				return;
			default:
				this.Variant = new Priority.Basic(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x0005FE75 File Offset: 0x0005E075
		public static Priority NewBasic(Path path = null)
		{
			return new Priority(path, 0U);
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x0005FE7E File Offset: 0x0005E07E
		public static Priority NewReplace(Path path = null)
		{
			return new Priority(path, 1U);
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x0005FE87 File Offset: 0x0005E087
		public static Priority NewBonus(Path path = null)
		{
			return new Priority(path, 2U);
		}

		// Token: 0x1400022C RID: 556
		// (add) Token: 0x0600341E RID: 13342 RVA: 0x0005FE90 File Offset: 0x0005E090
		// (remove) Token: 0x0600341F RID: 13343 RVA: 0x0005FEC4 File Offset: 0x0005E0C4
		public static event EventHandler<VariantUpdateEventArgs<Priority>> OnUpdate;

		// Token: 0x06003420 RID: 13344 RVA: 0x0005FEF7 File Offset: 0x0005E0F7
		public static void ClearUpdateHandlers()
		{
			Priority.OnUpdate = null;
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x0005FEFF File Offset: 0x0005E0FF
		public static Priority Deserialize(IReader reader, Path path = null)
		{
			Priority priority = new Priority(path);
			priority.Replace(reader, false);
			return priority;
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x0005FF10 File Offset: 0x0005E110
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
			default:
				return null;
			}
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x0005FF4F File Offset: 0x0005E14F
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x0005FF64 File Offset: 0x0005E164
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, Priority.Basic.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, Priority.Replace.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, Priority.Bonus.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x0005FFE0 File Offset: 0x0005E1E0
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Priority> e = new VariantUpdateEventArgs<Priority>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Priority>> onUpdate = Priority.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0400116F RID: 4463
		public const uint BasicTag = 0U;

		// Token: 0x04001170 RID: 4464
		public const uint ReplaceTag = 1U;

		// Token: 0x04001171 RID: 4465
		public const uint BonusTag = 2U;

		// Token: 0x0200043E RID: 1086
		public sealed class Basic : IState
		{
			// Token: 0x17000B09 RID: 2825
			// (get) Token: 0x06003429 RID: 13353 RVA: 0x00060025 File Offset: 0x0005E225
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600342A RID: 13354 RVA: 0x0006002D File Offset: 0x0005E22D
			internal Basic(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600342B RID: 13355 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600342C RID: 13356 RVA: 0x00060045 File Offset: 0x0005E245
			internal static Priority.Basic Deserialize(IReader reader, Path path = null)
			{
				Priority.Basic basic = new Priority.Basic(path);
				basic.Replace(reader, false);
				return basic;
			}

			// Token: 0x0600342D RID: 13357 RVA: 0x00060058 File Offset: 0x0005E258
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600342E RID: 13358 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600342F RID: 13359 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003430 RID: 13360 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003431 RID: 13361 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003432 RID: 13362 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003433 RID: 13363 RVA: 0x00060070 File Offset: 0x0005E270
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Priority.Basic>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Priority.Basic> e = new FieldUpdateEventArgs<TValue, Priority.Basic>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200043F RID: 1087
		public sealed class Replace : IState
		{
			// Token: 0x17000B0A RID: 2826
			// (get) Token: 0x06003434 RID: 13364 RVA: 0x00060099 File Offset: 0x0005E299
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003435 RID: 13365 RVA: 0x000600A1 File Offset: 0x0005E2A1
			internal Replace(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003436 RID: 13366 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003437 RID: 13367 RVA: 0x000600B9 File Offset: 0x0005E2B9
			internal static Priority.Replace Deserialize(IReader reader, Path path = null)
			{
				Priority.Replace replace = new Priority.Replace(path);
				replace.Replace(reader, false);
				return replace;
			}

			// Token: 0x06003438 RID: 13368 RVA: 0x000600CC File Offset: 0x0005E2CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003439 RID: 13369 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600343A RID: 13370 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600343B RID: 13371 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600343C RID: 13372 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600343D RID: 13373 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600343E RID: 13374 RVA: 0x000600E4 File Offset: 0x0005E2E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Priority.Replace>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Priority.Replace> e = new FieldUpdateEventArgs<TValue, Priority.Replace>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000440 RID: 1088
		public sealed class Bonus : IState
		{
			// Token: 0x17000B0B RID: 2827
			// (get) Token: 0x0600343F RID: 13375 RVA: 0x0006010D File Offset: 0x0005E30D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003440 RID: 13376 RVA: 0x00060115 File Offset: 0x0005E315
			internal Bonus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003441 RID: 13377 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003442 RID: 13378 RVA: 0x0006012D File Offset: 0x0005E32D
			internal static Priority.Bonus Deserialize(IReader reader, Path path = null)
			{
				Priority.Bonus bonus = new Priority.Bonus(path);
				bonus.Replace(reader, false);
				return bonus;
			}

			// Token: 0x06003443 RID: 13379 RVA: 0x00060140 File Offset: 0x0005E340
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003444 RID: 13380 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003445 RID: 13381 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003446 RID: 13382 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003447 RID: 13383 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003448 RID: 13384 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003449 RID: 13385 RVA: 0x00060158 File Offset: 0x0005E358
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Priority.Bonus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Priority.Bonus> e = new FieldUpdateEventArgs<TValue, Priority.Bonus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}
	}
}
