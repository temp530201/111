using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000455 RID: 1109
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the volume value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetVolume : Action
	{
		// Token: 0x060045BD RID: 17853 RVA: 0x001BCC99 File Offset: 0x001BAE99
		public virtual TaskStatus lfo()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yin());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.volume;
			return TaskStatus.Success;
		}

		// Token: 0x060045BE RID: 17854 RVA: 0x001BCCCC File Offset: 0x001BAECC
		public virtual void dbj()
		{
			this.targetGameObject = null;
			this.storeValue = 2345f;
		}

		// Token: 0x060045BF RID: 17855 RVA: 0x001BCCE5 File Offset: 0x001BAEE5
		public virtual TaskStatus jee()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yio());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.volume;
			return TaskStatus.Success;
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x001BCD18 File Offset: 0x001BAF18
		public virtual void fef()
		{
			this.targetGameObject = null;
			this.storeValue = 587f;
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x001BCD31 File Offset: 0x001BAF31
		public virtual TaskStatus td()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yip());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.volume;
			return TaskStatus.Success;
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x001BCD64 File Offset: 0x001BAF64
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x001BCD7D File Offset: 0x001BAF7D
		public virtual TaskStatus mft()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yiq());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.volume;
			return TaskStatus.Success;
		}

		// Token: 0x060045C5 RID: 17861 RVA: 0x001BCDB0 File Offset: 0x001BAFB0
		public virtual void si()
		{
			this.targetGameObject = null;
			this.storeValue = -7250f;
		}

		// Token: 0x060045C6 RID: 17862 RVA: 0x001BCDC9 File Offset: 0x001BAFC9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.volume;
			return TaskStatus.Success;
		}

		// Token: 0x060045C7 RID: 17863 RVA: 0x001BCDFC File Offset: 0x001BAFFC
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

		// Token: 0x04001571 RID: 5489
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001572 RID: 5490
		[Tooltip("The volume value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001573 RID: 5491
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001574 RID: 5492
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
