using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000453 RID: 1107
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the time value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetTime : Action
	{
		// Token: 0x060045AD RID: 17837 RVA: 0x001BCA24 File Offset: 0x001BAC24
		public virtual void ger()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045AE RID: 17838 RVA: 0x001BCA64 File Offset: 0x001BAC64
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.time;
			return TaskStatus.Success;
		}

		// Token: 0x060045AF RID: 17839 RVA: 0x001BCA97 File Offset: 0x001BAC97
		public virtual TaskStatus lv()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yim());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.time;
			return TaskStatus.Success;
		}

		// Token: 0x060045B0 RID: 17840 RVA: 0x001BCACC File Offset: 0x001BACCC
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

		// Token: 0x060045B1 RID: 17841 RVA: 0x001BCB0C File Offset: 0x001BAD0C
		public virtual void ddo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045B3 RID: 17843 RVA: 0x001BCB4C File Offset: 0x001BAD4C
		public virtual void dbr()
		{
			this.targetGameObject = null;
			this.storeValue = 3478f;
		}

		// Token: 0x060045B4 RID: 17844 RVA: 0x001BCB65 File Offset: 0x001BAD65
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x04001569 RID: 5481
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400156A RID: 5482
		[Tooltip("The time value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x0400156B RID: 5483
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400156C RID: 5484
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
