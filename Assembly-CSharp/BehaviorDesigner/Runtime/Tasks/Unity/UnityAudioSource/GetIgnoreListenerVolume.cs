using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200044B RID: 1099
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the ignore listener volume value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetIgnoreListenerVolume : Action
	{
		// Token: 0x0600455A RID: 17754 RVA: 0x001BBD38 File Offset: 0x001B9F38
		public virtual void orx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600455B RID: 17755 RVA: 0x001BBD78 File Offset: 0x001B9F78
		public virtual TaskStatus ees()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhx());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.ignoreListenerVolume;
			return TaskStatus.Success;
		}

		// Token: 0x0600455D RID: 17757 RVA: 0x001BBDAB File Offset: 0x001B9FAB
		public virtual TaskStatus jar()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhy());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.ignoreListenerVolume;
			return TaskStatus.Success;
		}

		// Token: 0x0600455E RID: 17758 RVA: 0x001BBDE0 File Offset: 0x001B9FE0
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

		// Token: 0x0600455F RID: 17759 RVA: 0x001BBE20 File Offset: 0x001BA020
		public virtual TaskStatus kyf()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhz());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.ignoreListenerVolume;
			return TaskStatus.Success;
		}

		// Token: 0x06004560 RID: 17760 RVA: 0x001BBE53 File Offset: 0x001BA053
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.ignoreListenerVolume;
			return TaskStatus.Success;
		}

		// Token: 0x06004561 RID: 17761 RVA: 0x001BBE86 File Offset: 0x001BA086
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x04001549 RID: 5449
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400154A RID: 5450
		[Tooltip("The ignore listener volume value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x0400154B RID: 5451
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400154C RID: 5452
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
