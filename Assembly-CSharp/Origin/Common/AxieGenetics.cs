using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000597 RID: 1431
	public sealed class AxieGenetics : IState
	{
		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06004863 RID: 18531 RVA: 0x00078CBD File Offset: 0x00076EBD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06004864 RID: 18532 RVA: 0x00078CC5 File Offset: 0x00076EC5
		// (set) Token: 0x06004865 RID: 18533 RVA: 0x00078CCD File Offset: 0x00076ECD
		public CharacterClass AxieClass { get; set; }

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06004866 RID: 18534 RVA: 0x00078CD6 File Offset: 0x00076ED6
		// (set) Token: 0x06004867 RID: 18535 RVA: 0x00078CDE File Offset: 0x00076EDE
		public AxieBodyParts BodyParts { get; set; }

		// Token: 0x06004868 RID: 18536 RVA: 0x00078CE8 File Offset: 0x00076EE8
		public AxieGenetics(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.AxieClass = new CharacterClass(this.Path.GetNested(0U));
			this.BodyParts = new AxieBodyParts(this.Path.GetNested(5U));
		}

		// Token: 0x140002A3 RID: 675
		// (add) Token: 0x06004869 RID: 18537 RVA: 0x00078D3C File Offset: 0x00076F3C
		// (remove) Token: 0x0600486A RID: 18538 RVA: 0x00078D70 File Offset: 0x00076F70
		public static event EventHandler<FieldUpdateEventArgs<CharacterClass, AxieGenetics>> OnAxieClassUpdate;

		// Token: 0x140002A4 RID: 676
		// (add) Token: 0x0600486B RID: 18539 RVA: 0x00078DA4 File Offset: 0x00076FA4
		// (remove) Token: 0x0600486C RID: 18540 RVA: 0x00078DD8 File Offset: 0x00076FD8
		public static event EventHandler<FieldUpdateEventArgs<AxieBodyParts, AxieGenetics>> OnBodyPartsUpdate;

		// Token: 0x0600486D RID: 18541 RVA: 0x00078E0B File Offset: 0x0007700B
		public static void ClearAxieClassUpdateHandlers()
		{
			AxieGenetics.OnAxieClassUpdate = null;
		}

		// Token: 0x0600486E RID: 18542 RVA: 0x00078E13 File Offset: 0x00077013
		public static void ClearBodyPartsUpdateHandlers()
		{
			AxieGenetics.OnBodyPartsUpdate = null;
		}

		// Token: 0x0600486F RID: 18543 RVA: 0x00078E1B File Offset: 0x0007701B
		public static void ClearUpdateHandlers()
		{
			AxieGenetics.OnAxieClassUpdate = null;
			AxieGenetics.OnBodyPartsUpdate = null;
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x00078E29 File Offset: 0x00077029
		public static AxieGenetics Deserialize(IReader reader, Path path = null)
		{
			AxieGenetics axieGenetics = new AxieGenetics(path);
			axieGenetics.Replace(reader, false);
			return axieGenetics;
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x00078E3C File Offset: 0x0007703C
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			if (tag != 5U)
			{
				return null;
			}
			return new WireType?(WireType.Sized);
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x00078E69 File Offset: 0x00077069
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.AxieClass;
			}
			if (tag != 5U)
			{
				return null;
			}
			return this.BodyParts;
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x00078E84 File Offset: 0x00077084
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.AxieClass = this.MaybeNotify<CharacterClass>(0U, CharacterClass.Deserialize(reader, this.Path.GetNested(0U)), this.AxieClass, AxieGenetics.OnAxieClassUpdate, shouldNotify);
				return;
			}
			if (tag != 5U)
			{
				reader.SkipField(wireType);
				return;
			}
			this.BodyParts = this.MaybeNotify<AxieBodyParts>(5U, AxieBodyParts.Deserialize(reader, this.Path.GetNested(5U)), this.BodyParts, AxieGenetics.OnBodyPartsUpdate, shouldNotify);
		}

		// Token: 0x06004874 RID: 18548 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004875 RID: 18549 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004876 RID: 18550 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004877 RID: 18551 RVA: 0x00078EFC File Offset: 0x000770FC
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieGenetics>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, AxieGenetics> e = new FieldUpdateEventArgs<TValue, AxieGenetics>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
