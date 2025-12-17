using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000291 RID: 657
	public sealed class Intent : IEnumState, IState
	{
		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001C10 RID: 7184 RVA: 0x0004337E File Offset: 0x0004157E
		public string type
		{
			get
			{
				return this.Variant.GetType().Name;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x00043390 File Offset: 0x00041590
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x00043398 File Offset: 0x00041598
		// (set) Token: 0x06001C13 RID: 7187 RVA: 0x000433A0 File Offset: 0x000415A0
		public uint Tag { get; set; }

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x000433A9 File Offset: 0x000415A9
		// (set) Token: 0x06001C15 RID: 7189 RVA: 0x000433B1 File Offset: 0x000415B1
		public IState Variant { get; set; }

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x000433BA File Offset: 0x000415BA
		[JsonIgnore]
		public Intent.WeakAttack WeakAttackVariant
		{
			get
			{
				return this.Variant as Intent.WeakAttack;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x000433C7 File Offset: 0x000415C7
		[JsonIgnore]
		public Intent.WeakDefend WeakDefendVariant
		{
			get
			{
				return this.Variant as Intent.WeakDefend;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x000433D4 File Offset: 0x000415D4
		[JsonIgnore]
		public Intent.ModerateAttack ModerateAttackVariant
		{
			get
			{
				return this.Variant as Intent.ModerateAttack;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x000433E1 File Offset: 0x000415E1
		[JsonIgnore]
		public Intent.ModerateDefend ModerateDefendVariant
		{
			get
			{
				return this.Variant as Intent.ModerateDefend;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x000433EE File Offset: 0x000415EE
		[JsonIgnore]
		public Intent.StrongAttack StrongAttackVariant
		{
			get
			{
				return this.Variant as Intent.StrongAttack;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001C1B RID: 7195 RVA: 0x000433FB File Offset: 0x000415FB
		[JsonIgnore]
		public Intent.StrongDefend StrongDefendVariant
		{
			get
			{
				return this.Variant as Intent.StrongDefend;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x00043408 File Offset: 0x00041608
		[JsonIgnore]
		public Intent.AttackAndDefend AttackAndDefendVariant
		{
			get
			{
				return this.Variant as Intent.AttackAndDefend;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x00043415 File Offset: 0x00041615
		[JsonIgnore]
		public Intent.Buff BuffVariant
		{
			get
			{
				return this.Variant as Intent.Buff;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x00043422 File Offset: 0x00041622
		[JsonIgnore]
		public Intent.Debuff DebuffVariant
		{
			get
			{
				return this.Variant as Intent.Debuff;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001C1F RID: 7199 RVA: 0x0004342F File Offset: 0x0004162F
		[JsonIgnore]
		public Intent.AttackAndBuff AttackAndBuffVariant
		{
			get
			{
				return this.Variant as Intent.AttackAndBuff;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x0004343C File Offset: 0x0004163C
		[JsonIgnore]
		public Intent.AttackAndDebuff AttackAndDebuffVariant
		{
			get
			{
				return this.Variant as Intent.AttackAndDebuff;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x00043449 File Offset: 0x00041649
		[JsonIgnore]
		public Intent.DefendAndBuff DefendAndBuffVariant
		{
			get
			{
				return this.Variant as Intent.DefendAndBuff;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x00043456 File Offset: 0x00041656
		[JsonIgnore]
		public Intent.DefendAndDebuff DefendAndDebuffVariant
		{
			get
			{
				return this.Variant as Intent.DefendAndDebuff;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x00043463 File Offset: 0x00041663
		[JsonIgnore]
		public Intent.DangerousAction DangerousActionVariant
		{
			get
			{
				return this.Variant as Intent.DangerousAction;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x00043470 File Offset: 0x00041670
		[JsonIgnore]
		public Intent.SecretAction SecretActionVariant
		{
			get
			{
				return this.Variant as Intent.SecretAction;
			}
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x0004347D File Offset: 0x0004167D
		public Intent(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x00043488 File Offset: 0x00041688
		public Intent(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new Intent.WeakAttack(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new Intent.WeakDefend(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new Intent.ModerateAttack(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new Intent.ModerateDefend(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new Intent.StrongAttack(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new Intent.StrongDefend(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new Intent.AttackAndDefend(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new Intent.Buff(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new Intent.Debuff(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new Intent.AttackAndBuff(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new Intent.AttackAndDebuff(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new Intent.DefendAndBuff(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new Intent.DefendAndDebuff(this.Path.GetNested(12U));
				return;
			case 13U:
				this.Variant = new Intent.DangerousAction(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new Intent.SecretAction(this.Path.GetNested(14U));
				return;
			default:
				this.Variant = new Intent.WeakAttack(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x0004367E File Offset: 0x0004187E
		public static Intent NewWeakAttack(Path path = null)
		{
			return new Intent(path, 0U);
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00043687 File Offset: 0x00041887
		public static Intent NewWeakDefend(Path path = null)
		{
			return new Intent(path, 1U);
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x00043690 File Offset: 0x00041890
		public static Intent NewModerateAttack(Path path = null)
		{
			return new Intent(path, 2U);
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00043699 File Offset: 0x00041899
		public static Intent NewModerateDefend(Path path = null)
		{
			return new Intent(path, 3U);
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000436A2 File Offset: 0x000418A2
		public static Intent NewStrongAttack(Path path = null)
		{
			return new Intent(path, 4U);
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000436AB File Offset: 0x000418AB
		public static Intent NewStrongDefend(Path path = null)
		{
			return new Intent(path, 5U);
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000436B4 File Offset: 0x000418B4
		public static Intent NewAttackAndDefend(Path path = null)
		{
			return new Intent(path, 6U);
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x000436BD File Offset: 0x000418BD
		public static Intent NewBuff(Path path = null)
		{
			return new Intent(path, 7U);
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x000436C6 File Offset: 0x000418C6
		public static Intent NewDebuff(Path path = null)
		{
			return new Intent(path, 8U);
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x000436CF File Offset: 0x000418CF
		public static Intent NewAttackAndBuff(Path path = null)
		{
			return new Intent(path, 9U);
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x000436D9 File Offset: 0x000418D9
		public static Intent NewAttackAndDebuff(Path path = null)
		{
			return new Intent(path, 10U);
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x000436E3 File Offset: 0x000418E3
		public static Intent NewDefendAndBuff(Path path = null)
		{
			return new Intent(path, 11U);
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x000436ED File Offset: 0x000418ED
		public static Intent NewDefendAndDebuff(Path path = null)
		{
			return new Intent(path, 12U);
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x000436F7 File Offset: 0x000418F7
		public static Intent NewDangerousAction(Path path = null)
		{
			return new Intent(path, 13U);
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00043701 File Offset: 0x00041901
		public static Intent NewSecretAction(Path path = null)
		{
			return new Intent(path, 14U);
		}

		// Token: 0x140001B0 RID: 432
		// (add) Token: 0x06001C36 RID: 7222 RVA: 0x0004370C File Offset: 0x0004190C
		// (remove) Token: 0x06001C37 RID: 7223 RVA: 0x00043740 File Offset: 0x00041940
		public static event EventHandler<VariantUpdateEventArgs<Intent>> OnUpdate;

		// Token: 0x06001C38 RID: 7224 RVA: 0x00043773 File Offset: 0x00041973
		public static void ClearUpdateHandlers()
		{
			Intent.OnUpdate = null;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x0004377B File Offset: 0x0004197B
		public static Intent Deserialize(IReader reader, Path path = null)
		{
			Intent intent = new Intent(path);
			intent.Replace(reader, false);
			return intent;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x0004378C File Offset: 0x0004198C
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
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 11U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Sized);
			case 14U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x0004384F File Offset: 0x00041A4F
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x00043864 File Offset: 0x00041A64
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, Intent.WeakAttack.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, Intent.WeakDefend.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, Intent.ModerateAttack.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, Intent.ModerateDefend.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, Intent.StrongAttack.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, Intent.StrongDefend.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, Intent.AttackAndDefend.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, Intent.Buff.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, Intent.Debuff.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, Intent.AttackAndBuff.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, Intent.AttackAndDebuff.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, Intent.DefendAndBuff.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, Intent.DefendAndDebuff.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, Intent.DangerousAction.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, Intent.SecretAction.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x00043A70 File Offset: 0x00041C70
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Intent> e = new VariantUpdateEventArgs<Intent>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Intent>> onUpdate = Intent.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000C26 RID: 3110
		public const uint WeakAttackTag = 0U;

		// Token: 0x04000C27 RID: 3111
		public const uint WeakDefendTag = 1U;

		// Token: 0x04000C28 RID: 3112
		public const uint ModerateAttackTag = 2U;

		// Token: 0x04000C29 RID: 3113
		public const uint ModerateDefendTag = 3U;

		// Token: 0x04000C2A RID: 3114
		public const uint StrongAttackTag = 4U;

		// Token: 0x04000C2B RID: 3115
		public const uint StrongDefendTag = 5U;

		// Token: 0x04000C2C RID: 3116
		public const uint AttackAndDefendTag = 6U;

		// Token: 0x04000C2D RID: 3117
		public const uint BuffTag = 7U;

		// Token: 0x04000C2E RID: 3118
		public const uint DebuffTag = 8U;

		// Token: 0x04000C2F RID: 3119
		public const uint AttackAndBuffTag = 9U;

		// Token: 0x04000C30 RID: 3120
		public const uint AttackAndDebuffTag = 10U;

		// Token: 0x04000C31 RID: 3121
		public const uint DefendAndBuffTag = 11U;

		// Token: 0x04000C32 RID: 3122
		public const uint DefendAndDebuffTag = 12U;

		// Token: 0x04000C33 RID: 3123
		public const uint DangerousActionTag = 13U;

		// Token: 0x04000C34 RID: 3124
		public const uint SecretActionTag = 14U;

		// Token: 0x02000292 RID: 658
		public sealed class WeakAttack : IState
		{
			// Token: 0x1700074A RID: 1866
			// (get) Token: 0x06001C41 RID: 7233 RVA: 0x00043AB5 File Offset: 0x00041CB5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C42 RID: 7234 RVA: 0x00043ABD File Offset: 0x00041CBD
			internal WeakAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C43 RID: 7235 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C44 RID: 7236 RVA: 0x00043AD5 File Offset: 0x00041CD5
			internal static Intent.WeakAttack Deserialize(IReader reader, Path path = null)
			{
				Intent.WeakAttack weakAttack = new Intent.WeakAttack(path);
				weakAttack.Replace(reader, false);
				return weakAttack;
			}

			// Token: 0x06001C45 RID: 7237 RVA: 0x00043AE8 File Offset: 0x00041CE8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C46 RID: 7238 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C47 RID: 7239 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C48 RID: 7240 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C49 RID: 7241 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C4A RID: 7242 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C4B RID: 7243 RVA: 0x00043B00 File Offset: 0x00041D00
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.WeakAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.WeakAttack> e = new FieldUpdateEventArgs<TValue, Intent.WeakAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000293 RID: 659
		public sealed class WeakDefend : IState
		{
			// Token: 0x1700074B RID: 1867
			// (get) Token: 0x06001C4C RID: 7244 RVA: 0x00043B29 File Offset: 0x00041D29
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C4D RID: 7245 RVA: 0x00043B31 File Offset: 0x00041D31
			internal WeakDefend(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C4E RID: 7246 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C4F RID: 7247 RVA: 0x00043B49 File Offset: 0x00041D49
			internal static Intent.WeakDefend Deserialize(IReader reader, Path path = null)
			{
				Intent.WeakDefend weakDefend = new Intent.WeakDefend(path);
				weakDefend.Replace(reader, false);
				return weakDefend;
			}

			// Token: 0x06001C50 RID: 7248 RVA: 0x00043B5C File Offset: 0x00041D5C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C51 RID: 7249 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C52 RID: 7250 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C53 RID: 7251 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C54 RID: 7252 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C55 RID: 7253 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C56 RID: 7254 RVA: 0x00043B74 File Offset: 0x00041D74
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.WeakDefend>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.WeakDefend> e = new FieldUpdateEventArgs<TValue, Intent.WeakDefend>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000294 RID: 660
		public sealed class ModerateAttack : IState
		{
			// Token: 0x1700074C RID: 1868
			// (get) Token: 0x06001C57 RID: 7255 RVA: 0x00043B9D File Offset: 0x00041D9D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C58 RID: 7256 RVA: 0x00043BA5 File Offset: 0x00041DA5
			internal ModerateAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C59 RID: 7257 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C5A RID: 7258 RVA: 0x00043BBD File Offset: 0x00041DBD
			internal static Intent.ModerateAttack Deserialize(IReader reader, Path path = null)
			{
				Intent.ModerateAttack moderateAttack = new Intent.ModerateAttack(path);
				moderateAttack.Replace(reader, false);
				return moderateAttack;
			}

			// Token: 0x06001C5B RID: 7259 RVA: 0x00043BD0 File Offset: 0x00041DD0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C5C RID: 7260 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C5D RID: 7261 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C5E RID: 7262 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C5F RID: 7263 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C60 RID: 7264 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C61 RID: 7265 RVA: 0x00043BE8 File Offset: 0x00041DE8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.ModerateAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.ModerateAttack> e = new FieldUpdateEventArgs<TValue, Intent.ModerateAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000295 RID: 661
		public sealed class ModerateDefend : IState
		{
			// Token: 0x1700074D RID: 1869
			// (get) Token: 0x06001C62 RID: 7266 RVA: 0x00043C11 File Offset: 0x00041E11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C63 RID: 7267 RVA: 0x00043C19 File Offset: 0x00041E19
			internal ModerateDefend(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C64 RID: 7268 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C65 RID: 7269 RVA: 0x00043C31 File Offset: 0x00041E31
			internal static Intent.ModerateDefend Deserialize(IReader reader, Path path = null)
			{
				Intent.ModerateDefend moderateDefend = new Intent.ModerateDefend(path);
				moderateDefend.Replace(reader, false);
				return moderateDefend;
			}

			// Token: 0x06001C66 RID: 7270 RVA: 0x00043C44 File Offset: 0x00041E44
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C67 RID: 7271 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C68 RID: 7272 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C69 RID: 7273 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C6A RID: 7274 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C6B RID: 7275 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C6C RID: 7276 RVA: 0x00043C5C File Offset: 0x00041E5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.ModerateDefend>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.ModerateDefend> e = new FieldUpdateEventArgs<TValue, Intent.ModerateDefend>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000296 RID: 662
		public sealed class StrongAttack : IState
		{
			// Token: 0x1700074E RID: 1870
			// (get) Token: 0x06001C6D RID: 7277 RVA: 0x00043C85 File Offset: 0x00041E85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C6E RID: 7278 RVA: 0x00043C8D File Offset: 0x00041E8D
			internal StrongAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C6F RID: 7279 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C70 RID: 7280 RVA: 0x00043CA5 File Offset: 0x00041EA5
			internal static Intent.StrongAttack Deserialize(IReader reader, Path path = null)
			{
				Intent.StrongAttack strongAttack = new Intent.StrongAttack(path);
				strongAttack.Replace(reader, false);
				return strongAttack;
			}

			// Token: 0x06001C71 RID: 7281 RVA: 0x00043CB8 File Offset: 0x00041EB8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C72 RID: 7282 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C73 RID: 7283 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C74 RID: 7284 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C75 RID: 7285 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C76 RID: 7286 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C77 RID: 7287 RVA: 0x00043CD0 File Offset: 0x00041ED0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.StrongAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.StrongAttack> e = new FieldUpdateEventArgs<TValue, Intent.StrongAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000297 RID: 663
		public sealed class StrongDefend : IState
		{
			// Token: 0x1700074F RID: 1871
			// (get) Token: 0x06001C78 RID: 7288 RVA: 0x00043CF9 File Offset: 0x00041EF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C79 RID: 7289 RVA: 0x00043D01 File Offset: 0x00041F01
			internal StrongDefend(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C7A RID: 7290 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C7B RID: 7291 RVA: 0x00043D19 File Offset: 0x00041F19
			internal static Intent.StrongDefend Deserialize(IReader reader, Path path = null)
			{
				Intent.StrongDefend strongDefend = new Intent.StrongDefend(path);
				strongDefend.Replace(reader, false);
				return strongDefend;
			}

			// Token: 0x06001C7C RID: 7292 RVA: 0x00043D2C File Offset: 0x00041F2C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C7D RID: 7293 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C7E RID: 7294 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C7F RID: 7295 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C80 RID: 7296 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C81 RID: 7297 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C82 RID: 7298 RVA: 0x00043D44 File Offset: 0x00041F44
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.StrongDefend>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.StrongDefend> e = new FieldUpdateEventArgs<TValue, Intent.StrongDefend>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000298 RID: 664
		public sealed class AttackAndDefend : IState
		{
			// Token: 0x17000750 RID: 1872
			// (get) Token: 0x06001C83 RID: 7299 RVA: 0x00043D6D File Offset: 0x00041F6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C84 RID: 7300 RVA: 0x00043D75 File Offset: 0x00041F75
			internal AttackAndDefend(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C85 RID: 7301 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C86 RID: 7302 RVA: 0x00043D8D File Offset: 0x00041F8D
			internal static Intent.AttackAndDefend Deserialize(IReader reader, Path path = null)
			{
				Intent.AttackAndDefend attackAndDefend = new Intent.AttackAndDefend(path);
				attackAndDefend.Replace(reader, false);
				return attackAndDefend;
			}

			// Token: 0x06001C87 RID: 7303 RVA: 0x00043DA0 File Offset: 0x00041FA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C88 RID: 7304 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C89 RID: 7305 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C8A RID: 7306 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C8B RID: 7307 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C8C RID: 7308 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C8D RID: 7309 RVA: 0x00043DB8 File Offset: 0x00041FB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.AttackAndDefend>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.AttackAndDefend> e = new FieldUpdateEventArgs<TValue, Intent.AttackAndDefend>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000299 RID: 665
		public sealed class Buff : IState
		{
			// Token: 0x17000751 RID: 1873
			// (get) Token: 0x06001C8E RID: 7310 RVA: 0x00043DE1 File Offset: 0x00041FE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C8F RID: 7311 RVA: 0x00043DE9 File Offset: 0x00041FE9
			internal Buff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C90 RID: 7312 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C91 RID: 7313 RVA: 0x00043E01 File Offset: 0x00042001
			internal static Intent.Buff Deserialize(IReader reader, Path path = null)
			{
				Intent.Buff buff = new Intent.Buff(path);
				buff.Replace(reader, false);
				return buff;
			}

			// Token: 0x06001C92 RID: 7314 RVA: 0x00043E14 File Offset: 0x00042014
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C93 RID: 7315 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C94 RID: 7316 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001C95 RID: 7317 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C96 RID: 7318 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C97 RID: 7319 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001C98 RID: 7320 RVA: 0x00043E2C File Offset: 0x0004202C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.Buff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.Buff> e = new FieldUpdateEventArgs<TValue, Intent.Buff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200029A RID: 666
		public sealed class Debuff : IState
		{
			// Token: 0x17000752 RID: 1874
			// (get) Token: 0x06001C99 RID: 7321 RVA: 0x00043E55 File Offset: 0x00042055
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001C9A RID: 7322 RVA: 0x00043E5D File Offset: 0x0004205D
			internal Debuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001C9B RID: 7323 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001C9C RID: 7324 RVA: 0x00043E75 File Offset: 0x00042075
			internal static Intent.Debuff Deserialize(IReader reader, Path path = null)
			{
				Intent.Debuff debuff = new Intent.Debuff(path);
				debuff.Replace(reader, false);
				return debuff;
			}

			// Token: 0x06001C9D RID: 7325 RVA: 0x00043E88 File Offset: 0x00042088
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001C9E RID: 7326 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001C9F RID: 7327 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001CA0 RID: 7328 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CA1 RID: 7329 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CA2 RID: 7330 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CA3 RID: 7331 RVA: 0x00043EA0 File Offset: 0x000420A0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.Debuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.Debuff> e = new FieldUpdateEventArgs<TValue, Intent.Debuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200029B RID: 667
		public sealed class AttackAndBuff : IState
		{
			// Token: 0x17000753 RID: 1875
			// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x00043EC9 File Offset: 0x000420C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001CA5 RID: 7333 RVA: 0x00043ED1 File Offset: 0x000420D1
			internal AttackAndBuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001CA6 RID: 7334 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001CA7 RID: 7335 RVA: 0x00043EE9 File Offset: 0x000420E9
			internal static Intent.AttackAndBuff Deserialize(IReader reader, Path path = null)
			{
				Intent.AttackAndBuff attackAndBuff = new Intent.AttackAndBuff(path);
				attackAndBuff.Replace(reader, false);
				return attackAndBuff;
			}

			// Token: 0x06001CA8 RID: 7336 RVA: 0x00043EFC File Offset: 0x000420FC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001CA9 RID: 7337 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001CAA RID: 7338 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001CAB RID: 7339 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CAC RID: 7340 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CAD RID: 7341 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CAE RID: 7342 RVA: 0x00043F14 File Offset: 0x00042114
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.AttackAndBuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.AttackAndBuff> e = new FieldUpdateEventArgs<TValue, Intent.AttackAndBuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200029C RID: 668
		public sealed class AttackAndDebuff : IState
		{
			// Token: 0x17000754 RID: 1876
			// (get) Token: 0x06001CAF RID: 7343 RVA: 0x00043F3D File Offset: 0x0004213D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001CB0 RID: 7344 RVA: 0x00043F45 File Offset: 0x00042145
			internal AttackAndDebuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001CB1 RID: 7345 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001CB2 RID: 7346 RVA: 0x00043F5D File Offset: 0x0004215D
			internal static Intent.AttackAndDebuff Deserialize(IReader reader, Path path = null)
			{
				Intent.AttackAndDebuff attackAndDebuff = new Intent.AttackAndDebuff(path);
				attackAndDebuff.Replace(reader, false);
				return attackAndDebuff;
			}

			// Token: 0x06001CB3 RID: 7347 RVA: 0x00043F70 File Offset: 0x00042170
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001CB4 RID: 7348 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001CB5 RID: 7349 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001CB6 RID: 7350 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CB7 RID: 7351 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CB8 RID: 7352 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CB9 RID: 7353 RVA: 0x00043F88 File Offset: 0x00042188
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.AttackAndDebuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.AttackAndDebuff> e = new FieldUpdateEventArgs<TValue, Intent.AttackAndDebuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200029D RID: 669
		public sealed class DefendAndBuff : IState
		{
			// Token: 0x17000755 RID: 1877
			// (get) Token: 0x06001CBA RID: 7354 RVA: 0x00043FB1 File Offset: 0x000421B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001CBB RID: 7355 RVA: 0x00043FB9 File Offset: 0x000421B9
			internal DefendAndBuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001CBC RID: 7356 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001CBD RID: 7357 RVA: 0x00043FD1 File Offset: 0x000421D1
			internal static Intent.DefendAndBuff Deserialize(IReader reader, Path path = null)
			{
				Intent.DefendAndBuff defendAndBuff = new Intent.DefendAndBuff(path);
				defendAndBuff.Replace(reader, false);
				return defendAndBuff;
			}

			// Token: 0x06001CBE RID: 7358 RVA: 0x00043FE4 File Offset: 0x000421E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001CBF RID: 7359 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001CC0 RID: 7360 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001CC1 RID: 7361 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CC2 RID: 7362 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CC3 RID: 7363 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CC4 RID: 7364 RVA: 0x00043FFC File Offset: 0x000421FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.DefendAndBuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.DefendAndBuff> e = new FieldUpdateEventArgs<TValue, Intent.DefendAndBuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200029E RID: 670
		public sealed class DefendAndDebuff : IState
		{
			// Token: 0x17000756 RID: 1878
			// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x00044025 File Offset: 0x00042225
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001CC6 RID: 7366 RVA: 0x0004402D File Offset: 0x0004222D
			internal DefendAndDebuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001CC7 RID: 7367 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001CC8 RID: 7368 RVA: 0x00044045 File Offset: 0x00042245
			internal static Intent.DefendAndDebuff Deserialize(IReader reader, Path path = null)
			{
				Intent.DefendAndDebuff defendAndDebuff = new Intent.DefendAndDebuff(path);
				defendAndDebuff.Replace(reader, false);
				return defendAndDebuff;
			}

			// Token: 0x06001CC9 RID: 7369 RVA: 0x00044058 File Offset: 0x00042258
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001CCA RID: 7370 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001CCB RID: 7371 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001CCC RID: 7372 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CCD RID: 7373 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CCE RID: 7374 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CCF RID: 7375 RVA: 0x00044070 File Offset: 0x00042270
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.DefendAndDebuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.DefendAndDebuff> e = new FieldUpdateEventArgs<TValue, Intent.DefendAndDebuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200029F RID: 671
		public sealed class DangerousAction : IState
		{
			// Token: 0x17000757 RID: 1879
			// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x00044099 File Offset: 0x00042299
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001CD1 RID: 7377 RVA: 0x000440A1 File Offset: 0x000422A1
			internal DangerousAction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001CD2 RID: 7378 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001CD3 RID: 7379 RVA: 0x000440B9 File Offset: 0x000422B9
			internal static Intent.DangerousAction Deserialize(IReader reader, Path path = null)
			{
				Intent.DangerousAction dangerousAction = new Intent.DangerousAction(path);
				dangerousAction.Replace(reader, false);
				return dangerousAction;
			}

			// Token: 0x06001CD4 RID: 7380 RVA: 0x000440CC File Offset: 0x000422CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001CD5 RID: 7381 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001CD6 RID: 7382 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001CD7 RID: 7383 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CD8 RID: 7384 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CD9 RID: 7385 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CDA RID: 7386 RVA: 0x000440E4 File Offset: 0x000422E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.DangerousAction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.DangerousAction> e = new FieldUpdateEventArgs<TValue, Intent.DangerousAction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002A0 RID: 672
		public sealed class SecretAction : IState
		{
			// Token: 0x17000758 RID: 1880
			// (get) Token: 0x06001CDB RID: 7387 RVA: 0x0004410D File Offset: 0x0004230D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001CDC RID: 7388 RVA: 0x00044115 File Offset: 0x00042315
			internal SecretAction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001CDD RID: 7389 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001CDE RID: 7390 RVA: 0x0004412D File Offset: 0x0004232D
			internal static Intent.SecretAction Deserialize(IReader reader, Path path = null)
			{
				Intent.SecretAction secretAction = new Intent.SecretAction(path);
				secretAction.Replace(reader, false);
				return secretAction;
			}

			// Token: 0x06001CDF RID: 7391 RVA: 0x00044140 File Offset: 0x00042340
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001CE0 RID: 7392 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001CE1 RID: 7393 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001CE2 RID: 7394 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CE3 RID: 7395 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CE4 RID: 7396 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001CE5 RID: 7397 RVA: 0x00044158 File Offset: 0x00042358
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Intent.SecretAction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Intent.SecretAction> e = new FieldUpdateEventArgs<TValue, Intent.SecretAction>(tag, newValue, oldValue, this);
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
