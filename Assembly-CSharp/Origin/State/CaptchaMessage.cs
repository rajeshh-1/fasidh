using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000413 RID: 1043
	public sealed class CaptchaMessage : IState
	{
		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06003189 RID: 12681 RVA: 0x0005CABD File Offset: 0x0005ACBD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x0005CAC5 File Offset: 0x0005ACC5
		// (set) Token: 0x0600318B RID: 12683 RVA: 0x0005CACD File Offset: 0x0005ACCD
		public uint RemainTry { get; set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x0005CAD6 File Offset: 0x0005ACD6
		// (set) Token: 0x0600318D RID: 12685 RVA: 0x0005CADE File Offset: 0x0005ACDE
		public Vector<byte> Background { get; set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x0600318E RID: 12686 RVA: 0x0005CAE7 File Offset: 0x0005ACE7
		// (set) Token: 0x0600318F RID: 12687 RVA: 0x0005CAEF File Offset: 0x0005ACEF
		public Vector<byte> Block { get; set; }

		// Token: 0x06003190 RID: 12688 RVA: 0x0005CAF8 File Offset: 0x0005ACF8
		public CaptchaMessage(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Background = new Vector<byte>(this.Path.GetNested(1U), null);
			this.Block = new Vector<byte>(this.Path.GetNested(2U), null);
		}

		// Token: 0x14000216 RID: 534
		// (add) Token: 0x06003191 RID: 12689 RVA: 0x0005CB4C File Offset: 0x0005AD4C
		// (remove) Token: 0x06003192 RID: 12690 RVA: 0x0005CB80 File Offset: 0x0005AD80
		public static event EventHandler<FieldUpdateEventArgs<uint, CaptchaMessage>> OnRemainTryUpdate;

		// Token: 0x14000217 RID: 535
		// (add) Token: 0x06003193 RID: 12691 RVA: 0x0005CBB4 File Offset: 0x0005ADB4
		// (remove) Token: 0x06003194 RID: 12692 RVA: 0x0005CBE8 File Offset: 0x0005ADE8
		public static event EventHandler<FieldUpdateEventArgs<Vector<byte>, CaptchaMessage>> OnBackgroundUpdate;

		// Token: 0x14000218 RID: 536
		// (add) Token: 0x06003195 RID: 12693 RVA: 0x0005CC1C File Offset: 0x0005AE1C
		// (remove) Token: 0x06003196 RID: 12694 RVA: 0x0005CC50 File Offset: 0x0005AE50
		public static event EventHandler<FieldUpdateEventArgs<Vector<byte>, CaptchaMessage>> OnBlockUpdate;

		// Token: 0x06003197 RID: 12695 RVA: 0x0005CC83 File Offset: 0x0005AE83
		public static void ClearRemainTryUpdateHandlers()
		{
			CaptchaMessage.OnRemainTryUpdate = null;
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x0005CC8B File Offset: 0x0005AE8B
		public static void ClearBackgroundUpdateHandlers()
		{
			CaptchaMessage.OnBackgroundUpdate = null;
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x0005CC93 File Offset: 0x0005AE93
		public static void ClearBlockUpdateHandlers()
		{
			CaptchaMessage.OnBlockUpdate = null;
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x0005CC9B File Offset: 0x0005AE9B
		public static void ClearUpdateHandlers()
		{
			CaptchaMessage.OnRemainTryUpdate = null;
			CaptchaMessage.OnBackgroundUpdate = null;
			CaptchaMessage.OnBlockUpdate = null;
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x0005CCAF File Offset: 0x0005AEAF
		public static CaptchaMessage Deserialize(IReader reader, Path path = null)
		{
			CaptchaMessage captchaMessage = new CaptchaMessage(path);
			captchaMessage.Replace(reader, false);
			return captchaMessage;
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x0005CCC0 File Offset: 0x0005AEC0
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Varint);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x0600319D RID: 12701 RVA: 0x0005CCFF File Offset: 0x0005AEFF
		public IState GetNested(uint tag)
		{
			if (tag == 1U)
			{
				return this.Background;
			}
			if (tag != 2U)
			{
				return null;
			}
			return this.Block;
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x0005CD1C File Offset: 0x0005AF1C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.RemainTry = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.RemainTry, CaptchaMessage.OnRemainTryUpdate, shouldNotify);
				return;
			case 1U:
				this.Background = this.MaybeNotify<Vector<byte>>(1U, Vector<byte>.Deserialize(reader, this.Path.GetNested(1U)), this.Background, CaptchaMessage.OnBackgroundUpdate, shouldNotify);
				return;
			case 2U:
				this.Block = this.MaybeNotify<Vector<byte>>(2U, Vector<byte>.Deserialize(reader, this.Path.GetNested(2U)), this.Block, CaptchaMessage.OnBlockUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x0005CDC0 File Offset: 0x0005AFC0
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CaptchaMessage>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, CaptchaMessage> e = new FieldUpdateEventArgs<TValue, CaptchaMessage>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
