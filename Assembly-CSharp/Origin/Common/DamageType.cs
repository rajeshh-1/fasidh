using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000656 RID: 1622
	public sealed class DamageType : IEnumState, IState
	{
		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06005395 RID: 21397 RVA: 0x00086A51 File Offset: 0x00084C51
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06005396 RID: 21398 RVA: 0x00086A59 File Offset: 0x00084C59
		// (set) Token: 0x06005397 RID: 21399 RVA: 0x00086A61 File Offset: 0x00084C61
		public uint Tag { get; set; }

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06005398 RID: 21400 RVA: 0x00086A6A File Offset: 0x00084C6A
		// (set) Token: 0x06005399 RID: 21401 RVA: 0x00086A72 File Offset: 0x00084C72
		public IState Variant { get; set; }

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x0600539A RID: 21402 RVA: 0x00086A7B File Offset: 0x00084C7B
		[JsonIgnore]
		public DamageType.Attack AttackVariant
		{
			get
			{
				return this.Variant as DamageType.Attack;
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x0600539B RID: 21403 RVA: 0x00086A88 File Offset: 0x00084C88
		[JsonIgnore]
		public DamageType.Normal NormalVariant
		{
			get
			{
				return this.Variant as DamageType.Normal;
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x0600539C RID: 21404 RVA: 0x00086A95 File Offset: 0x00084C95
		[JsonIgnore]
		public DamageType.Pure PureVariant
		{
			get
			{
				return this.Variant as DamageType.Pure;
			}
		}

		// Token: 0x0600539D RID: 21405 RVA: 0x00086AA2 File Offset: 0x00084CA2
		public DamageType(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x00086AAC File Offset: 0x00084CAC
		public DamageType(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new DamageType.Attack(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new DamageType.Normal(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new DamageType.Pure(this.Path.GetNested(2U));
				return;
			default:
				this.Variant = new DamageType.Attack(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x0600539F RID: 21407 RVA: 0x00086B49 File Offset: 0x00084D49
		public static DamageType NewAttack(Path path = null)
		{
			return new DamageType(path, 0U);
		}

		// Token: 0x060053A0 RID: 21408 RVA: 0x00086B52 File Offset: 0x00084D52
		public static DamageType NewNormal(Path path = null)
		{
			return new DamageType(path, 1U);
		}

		// Token: 0x060053A1 RID: 21409 RVA: 0x00086B5B File Offset: 0x00084D5B
		public static DamageType NewPure(Path path = null)
		{
			return new DamageType(path, 2U);
		}

		// Token: 0x140002E2 RID: 738
		// (add) Token: 0x060053A2 RID: 21410 RVA: 0x00086B64 File Offset: 0x00084D64
		// (remove) Token: 0x060053A3 RID: 21411 RVA: 0x00086B98 File Offset: 0x00084D98
		public static event EventHandler<VariantUpdateEventArgs<DamageType>> OnUpdate;

		// Token: 0x060053A4 RID: 21412 RVA: 0x00086BCB File Offset: 0x00084DCB
		public static void ClearUpdateHandlers()
		{
			DamageType.OnUpdate = null;
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x00086BD3 File Offset: 0x00084DD3
		public static DamageType Deserialize(IReader reader, Path path = null)
		{
			DamageType damageType = new DamageType(path);
			damageType.Replace(reader, false);
			return damageType;
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x00086BE4 File Offset: 0x00084DE4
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

		// Token: 0x060053A7 RID: 21415 RVA: 0x00086C23 File Offset: 0x00084E23
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060053A8 RID: 21416 RVA: 0x00086C38 File Offset: 0x00084E38
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, DamageType.Attack.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, DamageType.Normal.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, DamageType.Pure.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060053A9 RID: 21417 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060053AA RID: 21418 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060053AB RID: 21419 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060053AC RID: 21420 RVA: 0x00086CB4 File Offset: 0x00084EB4
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<DamageType> e = new VariantUpdateEventArgs<DamageType>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<DamageType>> onUpdate = DamageType.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001704 RID: 5892
		public const uint AttackTag = 0U;

		// Token: 0x04001705 RID: 5893
		public const uint NormalTag = 1U;

		// Token: 0x04001706 RID: 5894
		public const uint PureTag = 2U;

		// Token: 0x02000657 RID: 1623
		public sealed class Attack : IState
		{
			// Token: 0x17000FE9 RID: 4073
			// (get) Token: 0x060053AD RID: 21421 RVA: 0x00086CF9 File Offset: 0x00084EF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060053AE RID: 21422 RVA: 0x00086D01 File Offset: 0x00084F01
			internal Attack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060053AF RID: 21423 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060053B0 RID: 21424 RVA: 0x00086D19 File Offset: 0x00084F19
			internal static DamageType.Attack Deserialize(IReader reader, Path path = null)
			{
				DamageType.Attack attack = new DamageType.Attack(path);
				attack.Replace(reader, false);
				return attack;
			}

			// Token: 0x060053B1 RID: 21425 RVA: 0x00086D2C File Offset: 0x00084F2C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060053B2 RID: 21426 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060053B3 RID: 21427 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060053B4 RID: 21428 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053B5 RID: 21429 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053B6 RID: 21430 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053B7 RID: 21431 RVA: 0x00086D44 File Offset: 0x00084F44
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, DamageType.Attack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, DamageType.Attack> e = new FieldUpdateEventArgs<TValue, DamageType.Attack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000658 RID: 1624
		public sealed class Normal : IState
		{
			// Token: 0x17000FEA RID: 4074
			// (get) Token: 0x060053B8 RID: 21432 RVA: 0x00086D6D File Offset: 0x00084F6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060053B9 RID: 21433 RVA: 0x00086D75 File Offset: 0x00084F75
			internal Normal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060053BA RID: 21434 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060053BB RID: 21435 RVA: 0x00086D8D File Offset: 0x00084F8D
			internal static DamageType.Normal Deserialize(IReader reader, Path path = null)
			{
				DamageType.Normal normal = new DamageType.Normal(path);
				normal.Replace(reader, false);
				return normal;
			}

			// Token: 0x060053BC RID: 21436 RVA: 0x00086DA0 File Offset: 0x00084FA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060053BD RID: 21437 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060053BE RID: 21438 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060053BF RID: 21439 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053C0 RID: 21440 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053C1 RID: 21441 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053C2 RID: 21442 RVA: 0x00086DB8 File Offset: 0x00084FB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, DamageType.Normal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, DamageType.Normal> e = new FieldUpdateEventArgs<TValue, DamageType.Normal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000659 RID: 1625
		public sealed class Pure : IState
		{
			// Token: 0x17000FEB RID: 4075
			// (get) Token: 0x060053C3 RID: 21443 RVA: 0x00086DE1 File Offset: 0x00084FE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060053C4 RID: 21444 RVA: 0x00086DE9 File Offset: 0x00084FE9
			internal Pure(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060053C5 RID: 21445 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060053C6 RID: 21446 RVA: 0x00086E01 File Offset: 0x00085001
			internal static DamageType.Pure Deserialize(IReader reader, Path path = null)
			{
				DamageType.Pure pure = new DamageType.Pure(path);
				pure.Replace(reader, false);
				return pure;
			}

			// Token: 0x060053C7 RID: 21447 RVA: 0x00086E14 File Offset: 0x00085014
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060053C8 RID: 21448 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060053C9 RID: 21449 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060053CA RID: 21450 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053CB RID: 21451 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053CC RID: 21452 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060053CD RID: 21453 RVA: 0x00086E2C File Offset: 0x0008502C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, DamageType.Pure>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, DamageType.Pure> e = new FieldUpdateEventArgs<TValue, DamageType.Pure>(tag, newValue, oldValue, this);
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
