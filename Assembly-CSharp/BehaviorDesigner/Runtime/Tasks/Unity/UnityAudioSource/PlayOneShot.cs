using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200045A RID: 1114
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Plays an AudioClip, and scales the AudioSource volume by volumeScale. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class PlayOneShot : Action
	{
		// Token: 0x060045EB RID: 17899 RVA: 0x001BD3A0 File Offset: 0x001BB5A0
		public virtual void dul()
		{
			this.targetGameObject = null;
			this.clip = null;
			this.volumeScale = -2888f;
		}

		// Token: 0x060045EC RID: 17900 RVA: 0x001BD3C0 File Offset: 0x001BB5C0
		public virtual void jup()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045ED RID: 17901 RVA: 0x001BD400 File Offset: 0x001BB600
		public virtual void mux()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045EE RID: 17902 RVA: 0x001BD440 File Offset: 0x001BB640
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayOneShot((AudioClip)this.clip.Value, this.volumeScale.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045EF RID: 17903 RVA: 0x001BD48E File Offset: 0x001BB68E
		public virtual void bgm()
		{
			this.targetGameObject = null;
			this.clip = null;
			this.volumeScale = -8966f;
		}

		// Token: 0x060045F0 RID: 17904 RVA: 0x001BD4B0 File Offset: 0x001BB6B0
		public virtual void clw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045F2 RID: 17906 RVA: 0x001BD508 File Offset: 0x001BB708
		public virtual TaskStatus esd()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjb());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayOneShot((AudioClip)this.clip.Value, this.volumeScale.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045F3 RID: 17907 RVA: 0x001BD558 File Offset: 0x001BB758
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

		// Token: 0x060045F4 RID: 17908 RVA: 0x001BD598 File Offset: 0x001BB798
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.clip = null;
			this.volumeScale = 1f;
		}

		// Token: 0x04001582 RID: 5506
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001583 RID: 5507
		[Tooltip("The clip being played")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObject clip;

		// Token: 0x04001584 RID: 5508
		[Tooltip("The scale of the volume (0-1)")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat volumeScale = 1f;

		// Token: 0x04001585 RID: 5509
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001586 RID: 5510
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
