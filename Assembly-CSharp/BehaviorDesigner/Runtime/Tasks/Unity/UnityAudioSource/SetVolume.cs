using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200046B RID: 1131
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the volume value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetVolume : Action
	{
		// Token: 0x0600468D RID: 18061 RVA: 0x001BEE14 File Offset: 0x001BD014
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.volume = this.volume.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x001BEE47 File Offset: 0x001BD047
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.volume = 1f;
		}

		// Token: 0x0600468F RID: 18063 RVA: 0x001BEE60 File Offset: 0x001BD060
		public virtual void nkf()
		{
			this.targetGameObject = null;
			this.volume = -4051f;
		}

		// Token: 0x06004690 RID: 18064 RVA: 0x001BEE7C File Offset: 0x001BD07C
		public virtual void okx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004691 RID: 18065 RVA: 0x001BEEBC File Offset: 0x001BD0BC
		public virtual void dyl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004693 RID: 18067 RVA: 0x001BEEFC File Offset: 0x001BD0FC
		public virtual void eut()
		{
			this.targetGameObject = null;
			this.volume = 3190f;
		}

		// Token: 0x06004694 RID: 18068 RVA: 0x001BEF18 File Offset: 0x001BD118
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

		// Token: 0x040015C7 RID: 5575
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015C8 RID: 5576
		[Tooltip("The volume value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat volume;

		// Token: 0x040015C9 RID: 5577
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015CA RID: 5578
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
