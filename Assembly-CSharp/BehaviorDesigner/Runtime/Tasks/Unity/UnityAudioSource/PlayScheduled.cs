using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200045B RID: 1115
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Plays the audio clip with a delay specified in seconds. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class PlayScheduled : Action
	{
		// Token: 0x060045F5 RID: 17909 RVA: 0x001BD5B8 File Offset: 0x001BB7B8
		public virtual TaskStatus crf()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjc());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayScheduled((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045F6 RID: 17910 RVA: 0x001BD5EC File Offset: 0x001BB7EC
		public virtual TaskStatus bqe()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjd());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayScheduled((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045F7 RID: 17911 RVA: 0x001BD620 File Offset: 0x001BB820
		public virtual TaskStatus lrz()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yje());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayScheduled((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045F8 RID: 17912 RVA: 0x001BD654 File Offset: 0x001BB854
		public virtual void obx()
		{
			this.targetGameObject = null;
			this.time = -3697f;
		}

		// Token: 0x060045F9 RID: 17913 RVA: 0x001BD66D File Offset: 0x001BB86D
		public virtual void nyd()
		{
			this.targetGameObject = null;
			this.time = -2307f;
		}

		// Token: 0x060045FA RID: 17914 RVA: 0x001BD686 File Offset: 0x001BB886
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x060045FB RID: 17915 RVA: 0x001BD69F File Offset: 0x001BB89F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayScheduled((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045FC RID: 17916 RVA: 0x001BD6D3 File Offset: 0x001BB8D3
		public virtual TaskStatus hhd()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjf());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayScheduled((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045FE RID: 17918 RVA: 0x001BD720 File Offset: 0x001BB920
		public virtual void jge()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045FF RID: 17919 RVA: 0x001BD760 File Offset: 0x001BB960
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001587 RID: 5511
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001588 RID: 5512
		[Tooltip("Time in seconds on the absolute time-line that AudioSettings.dspTime refers to for when the sound should start playing")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat time = 0f;

		// Token: 0x04001589 RID: 5513
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400158A RID: 5514
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
