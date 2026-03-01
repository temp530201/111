using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000467 RID: 1127
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Changes the time at which a sound that has already been scheduled to play will start. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetScheduledStartTime : Action
	{
		// Token: 0x06004670 RID: 18032 RVA: 0x001BE92E File Offset: 0x001BCB2E
		public virtual TaskStatus gq()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.ykf());
				return TaskStatus.Failure;
			}
			this.audioSource.SetScheduledStartTime((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x001BE962 File Offset: 0x001BCB62
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x001BE97C File Offset: 0x001BCB7C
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

		// Token: 0x06004673 RID: 18035 RVA: 0x001BE9BC File Offset: 0x001BCBBC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.SetScheduledStartTime((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040015B7 RID: 5559
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015B8 RID: 5560
		[Tooltip("Time in seconds")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat time = 0f;

		// Token: 0x040015B9 RID: 5561
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015BA RID: 5562
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
