using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001135 RID: 4405
	[RequireComponent(typeof(AudioSource))]
	public class SFXPlayer : MonoBehaviour
	{
		// Token: 0x06008527 RID: 34087 RVA: 0x00133914 File Offset: 0x00131B14
		private void Awake()
		{
			this.OnValidate();
		}

		// Token: 0x06008528 RID: 34088 RVA: 0x0013391C File Offset: 0x00131B1C
		private void OnValidate()
		{
			if (this.audioSource == null)
			{
				this.audioSource = base.gameObject.GetComponent<AudioSource>();
			}
		}

		// Token: 0x06008529 RID: 34089 RVA: 0x00133940 File Offset: 0x00131B40
		private void Update()
		{
			if (this.isPlaying && this.loopCount > 0 && !this.audioSource.isPlaying)
			{
				if (this.loopCount == 1)
				{
					this.Stop();
					return;
				}
				this.loopCount--;
				this.audioSource.Play();
			}
		}

		// Token: 0x0600852A RID: 34090 RVA: 0x00133994 File Offset: 0x00131B94
		public void UpdateVolume(float volume)
		{
			this.audioSource.volume = volume;
		}

		// Token: 0x0600852B RID: 34091 RVA: 0x001339A4 File Offset: 0x00131BA4
		public void Play(AudioClip clip, int loop, float volume)
		{
			base.gameObject.SetActive(true);
			this.loopCount = loop;
			this.audioSource.volume = volume;
			this.audioSource.loop = (this.loopCount < 0);
			this.audioSource.clip = clip;
			this.audioSource.Play();
			this.isPlaying = true;
		}

		// Token: 0x0600852C RID: 34092 RVA: 0x00133A02 File Offset: 0x00131C02
		public void UnLoop()
		{
			if (this.loopCount > 1)
			{
				this.loopCount = 1;
				return;
			}
			if (this.loopCount < 0)
			{
				this.audioSource.loop = false;
				this.loopCount = 1;
			}
		}

		// Token: 0x0600852D RID: 34093 RVA: 0x00133A34 File Offset: 0x00131C34
		public void Stop()
		{
			if (this.audioSource.clip != null)
			{
				if (this.audioSource.isPlaying)
				{
					this.audioSource.Stop();
				}
				this.audioSource.clip = null;
			}
			this.loopCount = 0;
			this.isPlaying = false;
			base.gameObject.SetActive(false);
		}

		// Token: 0x04003E83 RID: 16003
		public AudioSource audioSource;

		// Token: 0x04003E84 RID: 16004
		public bool isPlaying;

		// Token: 0x04003E85 RID: 16005
		public int loopCount = 1;
	}
}
