using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000459 RID: 1113
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Plays the audio clip with a delay specified in seconds. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class PlayDelayed : Action
	{
		// Token: 0x060045E6 RID: 17894 RVA: 0x001BD2C8 File Offset: 0x001BB4C8
		public virtual TaskStatus rz()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yja());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayDelayed(this.delay.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045E7 RID: 17895 RVA: 0x001BD2FB File Offset: 0x001BB4FB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.delay = 0f;
		}

		// Token: 0x060045E8 RID: 17896 RVA: 0x001BD314 File Offset: 0x001BB514
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.PlayDelayed(this.delay.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060045EA RID: 17898 RVA: 0x001BD360 File Offset: 0x001BB560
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

		// Token: 0x0400157E RID: 5502
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400157F RID: 5503
		[Tooltip("Delay time specified in seconds")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat delay = 0f;

		// Token: 0x04001580 RID: 5504
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001581 RID: 5505
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
