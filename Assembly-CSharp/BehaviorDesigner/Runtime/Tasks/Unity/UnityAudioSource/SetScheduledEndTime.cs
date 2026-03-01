using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000466 RID: 1126
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Changes the time at which a sound that has already been scheduled to play will end. Notice that depending on the timing not all rescheduling requests can be fulfilled. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetScheduledEndTime : Action
	{
		// Token: 0x06004667 RID: 18023 RVA: 0x001BE7AC File Offset: 0x001BC9AC
		public virtual void his()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x001BE7EC File Offset: 0x001BC9EC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.SetScheduledEndTime((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x001BE820 File Offset: 0x001BCA20
		public virtual void npv()
		{
			this.targetGameObject = null;
			this.time = 2132f;
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x001BE83C File Offset: 0x001BCA3C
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

		// Token: 0x0600466B RID: 18027 RVA: 0x001BE87C File Offset: 0x001BCA7C
		public virtual TaskStatus fdn()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.ykd());
				return TaskStatus.Failure;
			}
			this.audioSource.SetScheduledEndTime((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600466D RID: 18029 RVA: 0x001BE8C8 File Offset: 0x001BCAC8
		public virtual TaskStatus ezs()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yke());
				return TaskStatus.Failure;
			}
			this.audioSource.SetScheduledEndTime((double)this.time.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x001BE8FC File Offset: 0x001BCAFC
		public virtual void fgl()
		{
			this.targetGameObject = null;
			this.time = 6054f;
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x001BE915 File Offset: 0x001BCB15
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x040015B3 RID: 5555
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015B4 RID: 5556
		[Tooltip("Time in seconds")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat time = 0f;

		// Token: 0x040015B5 RID: 5557
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015B6 RID: 5558
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
