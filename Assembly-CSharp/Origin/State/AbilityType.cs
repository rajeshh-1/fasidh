using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200020F RID: 527
	public sealed class AbilityType : IEnumState, IState
	{
		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x000257BB File Offset: 0x000239BB
		public bool IsSecret
		{
			get
			{
				return this.SkillVariant != null && this.SkillVariant.F0.SecretVariant != null;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x000257DA File Offset: 0x000239DA
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x000257E2 File Offset: 0x000239E2
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x000257EA File Offset: 0x000239EA
		public uint Tag { get; set; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x000257F3 File Offset: 0x000239F3
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x000257FB File Offset: 0x000239FB
		public IState Variant { get; set; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00025804 File Offset: 0x00023A04
		[JsonIgnore]
		public AbilityType.Attack AttackVariant
		{
			get
			{
				return this.Variant as AbilityType.Attack;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00025811 File Offset: 0x00023A11
		[JsonIgnore]
		public AbilityType.Skill SkillVariant
		{
			get
			{
				return this.Variant as AbilityType.Skill;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0002581E File Offset: 0x00023A1E
		[JsonIgnore]
		public AbilityType.NotImplementedAttack NotImplementedAttackVariant
		{
			get
			{
				return this.Variant as AbilityType.NotImplementedAttack;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0002582B File Offset: 0x00023A2B
		[JsonIgnore]
		public AbilityType.NotImplementedSkill NotImplementedSkillVariant
		{
			get
			{
				return this.Variant as AbilityType.NotImplementedSkill;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00025838 File Offset: 0x00023A38
		[JsonIgnore]
		public AbilityType.Status StatusVariant
		{
			get
			{
				return this.Variant as AbilityType.Status;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00025845 File Offset: 0x00023A45
		[JsonIgnore]
		public AbilityType.Power PowerVariant
		{
			get
			{
				return this.Variant as AbilityType.Power;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00025852 File Offset: 0x00023A52
		[JsonIgnore]
		public AbilityType.Curse CurseVariant
		{
			get
			{
				return this.Variant as AbilityType.Curse;
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0002585F File Offset: 0x00023A5F
		public AbilityType(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0002586C File Offset: 0x00023A6C
		public AbilityType(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AbilityType.Attack(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AbilityType.Skill(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AbilityType.NotImplementedAttack(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AbilityType.NotImplementedSkill(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AbilityType.Status(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AbilityType.Power(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AbilityType.Curse(this.Path.GetNested(6U));
				return;
			default:
				this.Variant = new AbilityType.Attack(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0002597C File Offset: 0x00023B7C
		public static AbilityType NewAttack(Path path = null)
		{
			return new AbilityType(path, 0U);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00025985 File Offset: 0x00023B85
		public static AbilityType NewSkill(Path path = null)
		{
			return new AbilityType(path, 1U);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0002598E File Offset: 0x00023B8E
		public static AbilityType NewNotImplementedAttack(Path path = null)
		{
			return new AbilityType(path, 2U);
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00025997 File Offset: 0x00023B97
		public static AbilityType NewNotImplementedSkill(Path path = null)
		{
			return new AbilityType(path, 3U);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000259A0 File Offset: 0x00023BA0
		public static AbilityType NewStatus(Path path = null)
		{
			return new AbilityType(path, 4U);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x000259A9 File Offset: 0x00023BA9
		public static AbilityType NewPower(Path path = null)
		{
			return new AbilityType(path, 5U);
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x000259B2 File Offset: 0x00023BB2
		public static AbilityType NewCurse(Path path = null)
		{
			return new AbilityType(path, 6U);
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000DA7 RID: 3495 RVA: 0x000259BC File Offset: 0x00023BBC
		// (remove) Token: 0x06000DA8 RID: 3496 RVA: 0x000259F0 File Offset: 0x00023BF0
		public static event EventHandler<VariantUpdateEventArgs<AbilityType>> OnUpdate;

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00025A23 File Offset: 0x00023C23
		public static void ClearUpdateHandlers()
		{
			AbilityType.OnUpdate = null;
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00025A2B File Offset: 0x00023C2B
		public static AbilityType Deserialize(IReader reader, Path path = null)
		{
			AbilityType abilityType = new AbilityType(path);
			abilityType.Replace(reader, false);
			return abilityType;
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00025A3C File Offset: 0x00023C3C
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
			case 6U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00025AA7 File Offset: 0x00023CA7
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x00025ABC File Offset: 0x00023CBC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AbilityType.Attack.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AbilityType.Skill.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AbilityType.NotImplementedAttack.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AbilityType.NotImplementedSkill.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AbilityType.Status.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AbilityType.Power.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AbilityType.Curse.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00025BBC File Offset: 0x00023DBC
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AbilityType> e = new VariantUpdateEventArgs<AbilityType>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AbilityType>> onUpdate = AbilityType.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x040007C9 RID: 1993
		public const uint AttackTag = 0U;

		// Token: 0x040007CA RID: 1994
		public const uint SkillTag = 1U;

		// Token: 0x040007CB RID: 1995
		public const uint NotImplementedAttackTag = 2U;

		// Token: 0x040007CC RID: 1996
		public const uint NotImplementedSkillTag = 3U;

		// Token: 0x040007CD RID: 1997
		public const uint StatusTag = 4U;

		// Token: 0x040007CE RID: 1998
		public const uint PowerTag = 5U;

		// Token: 0x040007CF RID: 1999
		public const uint CurseTag = 6U;

		// Token: 0x02000210 RID: 528
		public sealed class Attack : IState
		{
			// Token: 0x170004A0 RID: 1184
			// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00025C01 File Offset: 0x00023E01
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170004A1 RID: 1185
			// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00025C09 File Offset: 0x00023E09
			// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x00025C11 File Offset: 0x00023E11
			public AttackRange F0 { get; set; }

			// Token: 0x06000DB5 RID: 3509 RVA: 0x00025C1A File Offset: 0x00023E1A
			internal Attack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AttackRange(this.Path.GetNested(0U));
			}

			// Token: 0x14000017 RID: 23
			// (add) Token: 0x06000DB6 RID: 3510 RVA: 0x00025C4C File Offset: 0x00023E4C
			// (remove) Token: 0x06000DB7 RID: 3511 RVA: 0x00025C80 File Offset: 0x00023E80
			public static event EventHandler<FieldUpdateEventArgs<AttackRange, AbilityType.Attack>> OnF0Update;

			// Token: 0x06000DB8 RID: 3512 RVA: 0x00025CB3 File Offset: 0x00023EB3
			public static void ClearF0UpdateHandlers()
			{
				AbilityType.Attack.OnF0Update = null;
			}

			// Token: 0x06000DB9 RID: 3513 RVA: 0x00025CB3 File Offset: 0x00023EB3
			public static void ClearUpdateHandlers()
			{
				AbilityType.Attack.OnF0Update = null;
			}

			// Token: 0x06000DBA RID: 3514 RVA: 0x00025CBB File Offset: 0x00023EBB
			internal static AbilityType.Attack Deserialize(IReader reader, Path path = null)
			{
				AbilityType.Attack attack = new AbilityType.Attack(path);
				attack.Replace(reader, false);
				return attack;
			}

			// Token: 0x06000DBB RID: 3515 RVA: 0x00025CCC File Offset: 0x00023ECC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06000DBC RID: 3516 RVA: 0x00025CEC File Offset: 0x00023EEC
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06000DBD RID: 3517 RVA: 0x00025CF9 File Offset: 0x00023EF9
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AttackRange>(0U, AttackRange.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AbilityType.Attack.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000DBE RID: 3518 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DBF RID: 3519 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DC0 RID: 3520 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DC1 RID: 3521 RVA: 0x00025D34 File Offset: 0x00023F34
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityType.Attack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityType.Attack> e = new FieldUpdateEventArgs<TValue, AbilityType.Attack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000211 RID: 529
		public sealed class Skill : IState
		{
			// Token: 0x170004A2 RID: 1186
			// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00025D5D File Offset: 0x00023F5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170004A3 RID: 1187
			// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00025D65 File Offset: 0x00023F65
			// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x00025D6D File Offset: 0x00023F6D
			public SkillVisibility F0 { get; set; }

			// Token: 0x06000DC5 RID: 3525 RVA: 0x00025D76 File Offset: 0x00023F76
			internal Skill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new SkillVisibility(this.Path.GetNested(0U));
			}

			// Token: 0x14000018 RID: 24
			// (add) Token: 0x06000DC6 RID: 3526 RVA: 0x00025DA8 File Offset: 0x00023FA8
			// (remove) Token: 0x06000DC7 RID: 3527 RVA: 0x00025DDC File Offset: 0x00023FDC
			public static event EventHandler<FieldUpdateEventArgs<SkillVisibility, AbilityType.Skill>> OnF0Update;

			// Token: 0x06000DC8 RID: 3528 RVA: 0x00025E0F File Offset: 0x0002400F
			public static void ClearF0UpdateHandlers()
			{
				AbilityType.Skill.OnF0Update = null;
			}

			// Token: 0x06000DC9 RID: 3529 RVA: 0x00025E0F File Offset: 0x0002400F
			public static void ClearUpdateHandlers()
			{
				AbilityType.Skill.OnF0Update = null;
			}

			// Token: 0x06000DCA RID: 3530 RVA: 0x00025E17 File Offset: 0x00024017
			internal static AbilityType.Skill Deserialize(IReader reader, Path path = null)
			{
				AbilityType.Skill skill = new AbilityType.Skill(path);
				skill.Replace(reader, false);
				return skill;
			}

			// Token: 0x06000DCB RID: 3531 RVA: 0x00025E28 File Offset: 0x00024028
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06000DCC RID: 3532 RVA: 0x00025E48 File Offset: 0x00024048
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06000DCD RID: 3533 RVA: 0x00025E55 File Offset: 0x00024055
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<SkillVisibility>(0U, SkillVisibility.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AbilityType.Skill.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000DCE RID: 3534 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DCF RID: 3535 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DD0 RID: 3536 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DD1 RID: 3537 RVA: 0x00025E90 File Offset: 0x00024090
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityType.Skill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityType.Skill> e = new FieldUpdateEventArgs<TValue, AbilityType.Skill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000212 RID: 530
		public sealed class NotImplementedAttack : IState
		{
			// Token: 0x170004A4 RID: 1188
			// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x00025EB9 File Offset: 0x000240B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000DD3 RID: 3539 RVA: 0x00025EC1 File Offset: 0x000240C1
			internal NotImplementedAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06000DD4 RID: 3540 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06000DD5 RID: 3541 RVA: 0x00025ED9 File Offset: 0x000240D9
			internal static AbilityType.NotImplementedAttack Deserialize(IReader reader, Path path = null)
			{
				AbilityType.NotImplementedAttack notImplementedAttack = new AbilityType.NotImplementedAttack(path);
				notImplementedAttack.Replace(reader, false);
				return notImplementedAttack;
			}

			// Token: 0x06000DD6 RID: 3542 RVA: 0x00025EEC File Offset: 0x000240EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06000DD7 RID: 3543 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06000DD8 RID: 3544 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06000DD9 RID: 3545 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DDA RID: 3546 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DDB RID: 3547 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DDC RID: 3548 RVA: 0x00025F04 File Offset: 0x00024104
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityType.NotImplementedAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityType.NotImplementedAttack> e = new FieldUpdateEventArgs<TValue, AbilityType.NotImplementedAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000213 RID: 531
		public sealed class NotImplementedSkill : IState
		{
			// Token: 0x170004A5 RID: 1189
			// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00025F2D File Offset: 0x0002412D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170004A6 RID: 1190
			// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00025F35 File Offset: 0x00024135
			// (set) Token: 0x06000DDF RID: 3551 RVA: 0x00025F3D File Offset: 0x0002413D
			public SkillVisibility F0 { get; set; }

			// Token: 0x06000DE0 RID: 3552 RVA: 0x00025F46 File Offset: 0x00024146
			internal NotImplementedSkill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new SkillVisibility(this.Path.GetNested(0U));
			}

			// Token: 0x14000019 RID: 25
			// (add) Token: 0x06000DE1 RID: 3553 RVA: 0x00025F78 File Offset: 0x00024178
			// (remove) Token: 0x06000DE2 RID: 3554 RVA: 0x00025FAC File Offset: 0x000241AC
			public static event EventHandler<FieldUpdateEventArgs<SkillVisibility, AbilityType.NotImplementedSkill>> OnF0Update;

			// Token: 0x06000DE3 RID: 3555 RVA: 0x00025FDF File Offset: 0x000241DF
			public static void ClearF0UpdateHandlers()
			{
				AbilityType.NotImplementedSkill.OnF0Update = null;
			}

			// Token: 0x06000DE4 RID: 3556 RVA: 0x00025FDF File Offset: 0x000241DF
			public static void ClearUpdateHandlers()
			{
				AbilityType.NotImplementedSkill.OnF0Update = null;
			}

			// Token: 0x06000DE5 RID: 3557 RVA: 0x00025FE7 File Offset: 0x000241E7
			internal static AbilityType.NotImplementedSkill Deserialize(IReader reader, Path path = null)
			{
				AbilityType.NotImplementedSkill notImplementedSkill = new AbilityType.NotImplementedSkill(path);
				notImplementedSkill.Replace(reader, false);
				return notImplementedSkill;
			}

			// Token: 0x06000DE6 RID: 3558 RVA: 0x00025FF8 File Offset: 0x000241F8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06000DE7 RID: 3559 RVA: 0x00026018 File Offset: 0x00024218
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06000DE8 RID: 3560 RVA: 0x00026025 File Offset: 0x00024225
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<SkillVisibility>(0U, SkillVisibility.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AbilityType.NotImplementedSkill.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000DE9 RID: 3561 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DEA RID: 3562 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DEB RID: 3563 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DEC RID: 3564 RVA: 0x00026060 File Offset: 0x00024260
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityType.NotImplementedSkill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityType.NotImplementedSkill> e = new FieldUpdateEventArgs<TValue, AbilityType.NotImplementedSkill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000214 RID: 532
		public sealed class Status : IState
		{
			// Token: 0x170004A7 RID: 1191
			// (get) Token: 0x06000DED RID: 3565 RVA: 0x00026089 File Offset: 0x00024289
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170004A8 RID: 1192
			// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00026091 File Offset: 0x00024291
			// (set) Token: 0x06000DEF RID: 3567 RVA: 0x00026099 File Offset: 0x00024299
			public Playability F0 { get; set; }

			// Token: 0x06000DF0 RID: 3568 RVA: 0x000260A2 File Offset: 0x000242A2
			internal Status(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new Playability(this.Path.GetNested(0U));
			}

			// Token: 0x1400001A RID: 26
			// (add) Token: 0x06000DF1 RID: 3569 RVA: 0x000260D4 File Offset: 0x000242D4
			// (remove) Token: 0x06000DF2 RID: 3570 RVA: 0x00026108 File Offset: 0x00024308
			public static event EventHandler<FieldUpdateEventArgs<Playability, AbilityType.Status>> OnF0Update;

			// Token: 0x06000DF3 RID: 3571 RVA: 0x0002613B File Offset: 0x0002433B
			public static void ClearF0UpdateHandlers()
			{
				AbilityType.Status.OnF0Update = null;
			}

			// Token: 0x06000DF4 RID: 3572 RVA: 0x0002613B File Offset: 0x0002433B
			public static void ClearUpdateHandlers()
			{
				AbilityType.Status.OnF0Update = null;
			}

			// Token: 0x06000DF5 RID: 3573 RVA: 0x00026143 File Offset: 0x00024343
			internal static AbilityType.Status Deserialize(IReader reader, Path path = null)
			{
				AbilityType.Status status = new AbilityType.Status(path);
				status.Replace(reader, false);
				return status;
			}

			// Token: 0x06000DF6 RID: 3574 RVA: 0x00026154 File Offset: 0x00024354
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06000DF7 RID: 3575 RVA: 0x00026174 File Offset: 0x00024374
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06000DF8 RID: 3576 RVA: 0x00026181 File Offset: 0x00024381
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<Playability>(0U, Playability.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AbilityType.Status.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000DF9 RID: 3577 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DFA RID: 3578 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DFB RID: 3579 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000DFC RID: 3580 RVA: 0x000261BC File Offset: 0x000243BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityType.Status>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityType.Status> e = new FieldUpdateEventArgs<TValue, AbilityType.Status>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000215 RID: 533
		public sealed class Power : IState
		{
			// Token: 0x170004A9 RID: 1193
			// (get) Token: 0x06000DFD RID: 3581 RVA: 0x000261E5 File Offset: 0x000243E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06000DFE RID: 3582 RVA: 0x000261ED File Offset: 0x000243ED
			internal Power(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06000DFF RID: 3583 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06000E00 RID: 3584 RVA: 0x00026205 File Offset: 0x00024405
			internal static AbilityType.Power Deserialize(IReader reader, Path path = null)
			{
				AbilityType.Power power = new AbilityType.Power(path);
				power.Replace(reader, false);
				return power;
			}

			// Token: 0x06000E01 RID: 3585 RVA: 0x00026218 File Offset: 0x00024418
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06000E02 RID: 3586 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06000E03 RID: 3587 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06000E04 RID: 3588 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000E05 RID: 3589 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000E06 RID: 3590 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000E07 RID: 3591 RVA: 0x00026230 File Offset: 0x00024430
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityType.Power>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityType.Power> e = new FieldUpdateEventArgs<TValue, AbilityType.Power>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000216 RID: 534
		public sealed class Curse : IState
		{
			// Token: 0x170004AA RID: 1194
			// (get) Token: 0x06000E08 RID: 3592 RVA: 0x00026259 File Offset: 0x00024459
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170004AB RID: 1195
			// (get) Token: 0x06000E09 RID: 3593 RVA: 0x00026261 File Offset: 0x00024461
			// (set) Token: 0x06000E0A RID: 3594 RVA: 0x00026269 File Offset: 0x00024469
			public Playability Playability { get; set; }

			// Token: 0x170004AC RID: 1196
			// (get) Token: 0x06000E0B RID: 3595 RVA: 0x00026272 File Offset: 0x00024472
			// (set) Token: 0x06000E0C RID: 3596 RVA: 0x0002627A File Offset: 0x0002447A
			public Curability Curability { get; set; }

			// Token: 0x06000E0D RID: 3597 RVA: 0x00026284 File Offset: 0x00024484
			internal Curse(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Playability = new Playability(this.Path.GetNested(0U));
				this.Curability = new Curability(this.Path.GetNested(1U));
			}

			// Token: 0x1400001B RID: 27
			// (add) Token: 0x06000E0E RID: 3598 RVA: 0x000262D8 File Offset: 0x000244D8
			// (remove) Token: 0x06000E0F RID: 3599 RVA: 0x0002630C File Offset: 0x0002450C
			public static event EventHandler<FieldUpdateEventArgs<Playability, AbilityType.Curse>> OnPlayabilityUpdate;

			// Token: 0x1400001C RID: 28
			// (add) Token: 0x06000E10 RID: 3600 RVA: 0x00026340 File Offset: 0x00024540
			// (remove) Token: 0x06000E11 RID: 3601 RVA: 0x00026374 File Offset: 0x00024574
			public static event EventHandler<FieldUpdateEventArgs<Curability, AbilityType.Curse>> OnCurabilityUpdate;

			// Token: 0x06000E12 RID: 3602 RVA: 0x000263A7 File Offset: 0x000245A7
			public static void ClearPlayabilityUpdateHandlers()
			{
				AbilityType.Curse.OnPlayabilityUpdate = null;
			}

			// Token: 0x06000E13 RID: 3603 RVA: 0x000263AF File Offset: 0x000245AF
			public static void ClearCurabilityUpdateHandlers()
			{
				AbilityType.Curse.OnCurabilityUpdate = null;
			}

			// Token: 0x06000E14 RID: 3604 RVA: 0x000263B7 File Offset: 0x000245B7
			public static void ClearUpdateHandlers()
			{
				AbilityType.Curse.OnPlayabilityUpdate = null;
				AbilityType.Curse.OnCurabilityUpdate = null;
			}

			// Token: 0x06000E15 RID: 3605 RVA: 0x000263C5 File Offset: 0x000245C5
			internal static AbilityType.Curse Deserialize(IReader reader, Path path = null)
			{
				AbilityType.Curse curse = new AbilityType.Curse(path);
				curse.Replace(reader, false);
				return curse;
			}

			// Token: 0x06000E16 RID: 3606 RVA: 0x000263D8 File Offset: 0x000245D8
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

			// Token: 0x06000E17 RID: 3607 RVA: 0x00026405 File Offset: 0x00024605
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Playability;
				}
				if (tag != 1U)
				{
					return null;
				}
				return this.Curability;
			}

			// Token: 0x06000E18 RID: 3608 RVA: 0x00026420 File Offset: 0x00024620
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Playability = this.MaybeNotify<Playability>(0U, Playability.Deserialize(reader, this.Path.GetNested(0U)), this.Playability, AbilityType.Curse.OnPlayabilityUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.Curability = this.MaybeNotify<Curability>(1U, Curability.Deserialize(reader, this.Path.GetNested(1U)), this.Curability, AbilityType.Curse.OnCurabilityUpdate, shouldNotify);
			}

			// Token: 0x06000E19 RID: 3609 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000E1A RID: 3610 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000E1B RID: 3611 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000E1C RID: 3612 RVA: 0x00026498 File Offset: 0x00024698
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityType.Curse>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityType.Curse> e = new FieldUpdateEventArgs<TValue, AbilityType.Curse>(tag, newValue, oldValue, this);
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
