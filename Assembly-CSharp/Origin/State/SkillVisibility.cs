using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000444 RID: 1092
	public sealed class SkillVisibility : IEnumState, IState
	{
		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060034B6 RID: 13494 RVA: 0x00061009 File Offset: 0x0005F209
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060034B7 RID: 13495 RVA: 0x00061011 File Offset: 0x0005F211
		// (set) Token: 0x060034B8 RID: 13496 RVA: 0x00061019 File Offset: 0x0005F219
		public uint Tag { get; set; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060034B9 RID: 13497 RVA: 0x00061022 File Offset: 0x0005F222
		// (set) Token: 0x060034BA RID: 13498 RVA: 0x0006102A File Offset: 0x0005F22A
		public IState Variant { get; set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x060034BB RID: 13499 RVA: 0x00061033 File Offset: 0x0005F233
		[JsonIgnore]
		public SkillVisibility.GlobalPublic GlobalPublicVariant
		{
			get
			{
				return this.Variant as SkillVisibility.GlobalPublic;
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x060034BC RID: 13500 RVA: 0x00061040 File Offset: 0x0005F240
		[JsonIgnore]
		public SkillVisibility.Secret SecretVariant
		{
			get
			{
				return this.Variant as SkillVisibility.Secret;
			}
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x0006104D File Offset: 0x0005F24D
		public SkillVisibility(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x00061058 File Offset: 0x0005F258
		public SkillVisibility(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new SkillVisibility.GlobalPublic(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new SkillVisibility.GlobalPublic(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new SkillVisibility.Secret(this.Path.GetNested(1U));
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x000610D2 File Offset: 0x0005F2D2
		public static SkillVisibility NewGlobalPublic(Path path = null)
		{
			return new SkillVisibility(path, 0U);
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x000610DB File Offset: 0x0005F2DB
		public static SkillVisibility NewSecret(Path path = null)
		{
			return new SkillVisibility(path, 1U);
		}

		// Token: 0x1400023C RID: 572
		// (add) Token: 0x060034C1 RID: 13505 RVA: 0x000610E4 File Offset: 0x0005F2E4
		// (remove) Token: 0x060034C2 RID: 13506 RVA: 0x00061118 File Offset: 0x0005F318
		public static event EventHandler<VariantUpdateEventArgs<SkillVisibility>> OnUpdate;

		// Token: 0x060034C3 RID: 13507 RVA: 0x0006114B File Offset: 0x0005F34B
		public static void ClearUpdateHandlers()
		{
			SkillVisibility.OnUpdate = null;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x00061153 File Offset: 0x0005F353
		public static SkillVisibility Deserialize(IReader reader, Path path = null)
		{
			SkillVisibility skillVisibility = new SkillVisibility(path);
			skillVisibility.Replace(reader, false);
			return skillVisibility;
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x00061164 File Offset: 0x0005F364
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

		// Token: 0x060034C6 RID: 13510 RVA: 0x00061191 File Offset: 0x0005F391
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x000611A4 File Offset: 0x0005F3A4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, SkillVisibility.GlobalPublic.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, SkillVisibility.Secret.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000611F8 File Offset: 0x0005F3F8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<SkillVisibility> e = new VariantUpdateEventArgs<SkillVisibility>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<SkillVisibility>> onUpdate = SkillVisibility.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0400119A RID: 4506
		public const uint GlobalPublicTag = 0U;

		// Token: 0x0400119B RID: 4507
		public const uint SecretTag = 1U;

		// Token: 0x02000445 RID: 1093
		public sealed class GlobalPublic : IState
		{
			// Token: 0x17000B23 RID: 2851
			// (get) Token: 0x060034CC RID: 13516 RVA: 0x0006123D File Offset: 0x0005F43D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060034CD RID: 13517 RVA: 0x00061245 File Offset: 0x0005F445
			internal GlobalPublic(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060034CE RID: 13518 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060034CF RID: 13519 RVA: 0x0006125D File Offset: 0x0005F45D
			internal static SkillVisibility.GlobalPublic Deserialize(IReader reader, Path path = null)
			{
				SkillVisibility.GlobalPublic globalPublic = new SkillVisibility.GlobalPublic(path);
				globalPublic.Replace(reader, false);
				return globalPublic;
			}

			// Token: 0x060034D0 RID: 13520 RVA: 0x00061270 File Offset: 0x0005F470
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060034D1 RID: 13521 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060034D2 RID: 13522 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060034D3 RID: 13523 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060034D4 RID: 13524 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060034D5 RID: 13525 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060034D6 RID: 13526 RVA: 0x00061288 File Offset: 0x0005F488
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, SkillVisibility.GlobalPublic>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, SkillVisibility.GlobalPublic> e = new FieldUpdateEventArgs<TValue, SkillVisibility.GlobalPublic>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000446 RID: 1094
		public sealed class Secret : IState
		{
			// Token: 0x17000B24 RID: 2852
			// (get) Token: 0x060034D7 RID: 13527 RVA: 0x000612B1 File Offset: 0x0005F4B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060034D8 RID: 13528 RVA: 0x000612B9 File Offset: 0x0005F4B9
			internal Secret(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060034D9 RID: 13529 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060034DA RID: 13530 RVA: 0x000612D1 File Offset: 0x0005F4D1
			internal static SkillVisibility.Secret Deserialize(IReader reader, Path path = null)
			{
				SkillVisibility.Secret secret = new SkillVisibility.Secret(path);
				secret.Replace(reader, false);
				return secret;
			}

			// Token: 0x060034DB RID: 13531 RVA: 0x000612E4 File Offset: 0x0005F4E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060034DC RID: 13532 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060034DD RID: 13533 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060034DE RID: 13534 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060034DF RID: 13535 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060034E0 RID: 13536 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060034E1 RID: 13537 RVA: 0x000612FC File Offset: 0x0005F4FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, SkillVisibility.Secret>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, SkillVisibility.Secret> e = new FieldUpdateEventArgs<TValue, SkillVisibility.Secret>(tag, newValue, oldValue, this);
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
