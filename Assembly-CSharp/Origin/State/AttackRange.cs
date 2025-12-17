using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000409 RID: 1033
	public sealed class AttackRange : IEnumState, IState
	{
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x0005AF2D File Offset: 0x0005912D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x0005AF35 File Offset: 0x00059135
		// (set) Token: 0x06003097 RID: 12439 RVA: 0x0005AF3D File Offset: 0x0005913D
		public uint Tag { get; set; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x0005AF46 File Offset: 0x00059146
		// (set) Token: 0x06003099 RID: 12441 RVA: 0x0005AF4E File Offset: 0x0005914E
		public IState Variant { get; set; }

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x0005AF57 File Offset: 0x00059157
		[JsonIgnore]
		public AttackRange.Melee MeleeVariant
		{
			get
			{
				return this.Variant as AttackRange.Melee;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x0005AF64 File Offset: 0x00059164
		[JsonIgnore]
		public AttackRange.Ranged RangedVariant
		{
			get
			{
				return this.Variant as AttackRange.Ranged;
			}
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x0005AF71 File Offset: 0x00059171
		public AttackRange(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x0005AF7C File Offset: 0x0005917C
		public AttackRange(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AttackRange.Melee(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AttackRange.Melee(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AttackRange.Ranged(this.Path.GetNested(1U));
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x0005AFF6 File Offset: 0x000591F6
		public static AttackRange NewMelee(Path path = null)
		{
			return new AttackRange(path, 0U);
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x0005AFFF File Offset: 0x000591FF
		public static AttackRange NewRanged(Path path = null)
		{
			return new AttackRange(path, 1U);
		}

		// Token: 0x140001FE RID: 510
		// (add) Token: 0x060030A0 RID: 12448 RVA: 0x0005B008 File Offset: 0x00059208
		// (remove) Token: 0x060030A1 RID: 12449 RVA: 0x0005B03C File Offset: 0x0005923C
		public static event EventHandler<VariantUpdateEventArgs<AttackRange>> OnUpdate;

		// Token: 0x060030A2 RID: 12450 RVA: 0x0005B06F File Offset: 0x0005926F
		public static void ClearUpdateHandlers()
		{
			AttackRange.OnUpdate = null;
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x0005B077 File Offset: 0x00059277
		public static AttackRange Deserialize(IReader reader, Path path = null)
		{
			AttackRange attackRange = new AttackRange(path);
			attackRange.Replace(reader, false);
			return attackRange;
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x0005B088 File Offset: 0x00059288
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			if (tag != 1U)
			{
				return null;
			}
			return new WireType?(WireType.Sized);
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x0005B0B5 File Offset: 0x000592B5
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x0005B0C8 File Offset: 0x000592C8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AttackRange.Melee.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AttackRange.Ranged.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x0005B11C File Offset: 0x0005931C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AttackRange> e = new VariantUpdateEventArgs<AttackRange>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AttackRange>> onUpdate = AttackRange.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x040010B2 RID: 4274
		public const uint MeleeTag = 0U;

		// Token: 0x040010B3 RID: 4275
		public const uint RangedTag = 1U;

		// Token: 0x0200040A RID: 1034
		public sealed class Melee : IState
		{
			// Token: 0x17000A79 RID: 2681
			// (get) Token: 0x060030AB RID: 12459 RVA: 0x0005B161 File Offset: 0x00059361
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060030AC RID: 12460 RVA: 0x0005B169 File Offset: 0x00059369
			internal Melee(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060030AD RID: 12461 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060030AE RID: 12462 RVA: 0x0005B181 File Offset: 0x00059381
			internal static AttackRange.Melee Deserialize(IReader reader, Path path = null)
			{
				AttackRange.Melee melee = new AttackRange.Melee(path);
				melee.Replace(reader, false);
				return melee;
			}

			// Token: 0x060030AF RID: 12463 RVA: 0x0005B194 File Offset: 0x00059394
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060030B0 RID: 12464 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060030B1 RID: 12465 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060030B2 RID: 12466 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060030B3 RID: 12467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060030B4 RID: 12468 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060030B5 RID: 12469 RVA: 0x0005B1AC File Offset: 0x000593AC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AttackRange.Melee>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AttackRange.Melee> e = new FieldUpdateEventArgs<TValue, AttackRange.Melee>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200040B RID: 1035
		public sealed class Ranged : IState
		{
			// Token: 0x17000A7A RID: 2682
			// (get) Token: 0x060030B6 RID: 12470 RVA: 0x0005B1D5 File Offset: 0x000593D5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060030B7 RID: 12471 RVA: 0x0005B1DD File Offset: 0x000593DD
			internal Ranged(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060030B8 RID: 12472 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060030B9 RID: 12473 RVA: 0x0005B1F5 File Offset: 0x000593F5
			internal static AttackRange.Ranged Deserialize(IReader reader, Path path = null)
			{
				AttackRange.Ranged ranged = new AttackRange.Ranged(path);
				ranged.Replace(reader, false);
				return ranged;
			}

			// Token: 0x060030BA RID: 12474 RVA: 0x0005B208 File Offset: 0x00059408
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060030BB RID: 12475 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060030BC RID: 12476 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060030BD RID: 12477 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060030BE RID: 12478 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060030BF RID: 12479 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060030C0 RID: 12480 RVA: 0x0005B220 File Offset: 0x00059420
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AttackRange.Ranged>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AttackRange.Ranged> e = new FieldUpdateEventArgs<TValue, AttackRange.Ranged>(tag, newValue, oldValue, this);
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
