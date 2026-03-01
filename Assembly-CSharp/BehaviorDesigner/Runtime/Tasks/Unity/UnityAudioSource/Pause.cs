using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000457 RID: 1111
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Pauses the audio clip. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Pause : Action
	{
		// Token: 0x060045D2 RID: 17874 RVA: 0x001BCFCC File Offset: 0x001BB1CC
		public virtual TaskStatus oak()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yit());
				return TaskStatus.Failure;
			}
			this.audioSource.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x060045D3 RID: 17875 RVA: 0x001BCFF4 File Offset: 0x001BB1F4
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

		// Token: 0x060045D4 RID: 17876 RVA: 0x001BD034 File Offset: 0x001BB234
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x060045D5 RID: 17877 RVA: 0x001BD05C File Offset: 0x001BB25C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060045D6 RID: 17878 RVA: 0x001BD065 File Offset: 0x001BB265
		public virtual TaskStatus cep()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yiu());
				return TaskStatus.Failure;
			}
			this.audioSource.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x060045D8 RID: 17880 RVA: 0x001BD08D File Offset: 0x001BB28D
		public virtual TaskStatus ggi()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yiv());
				return TaskStatus.Failure;
			}
			this.audioSource.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x04001578 RID: 5496
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001579 RID: 5497
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400157A RID: 5498
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
