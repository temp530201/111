using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000454 RID: 1108
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the time samples value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetTimeSamples : Action
	{
		// Token: 0x060045B5 RID: 17845 RVA: 0x001BCB80 File Offset: 0x001BAD80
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

		// Token: 0x060045B7 RID: 17847 RVA: 0x001BCBC0 File Offset: 0x001BADC0
		public virtual void iwh()
		{
			this.targetGameObject = null;
			this.storeValue = 4572f;
		}

		// Token: 0x060045B8 RID: 17848 RVA: 0x001BCBD9 File Offset: 0x001BADD9
		public virtual void lrm()
		{
			this.targetGameObject = null;
			this.storeValue = -5551f;
		}

		// Token: 0x060045B9 RID: 17849 RVA: 0x001BCBF2 File Offset: 0x001BADF2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = (float)this.audioSource.timeSamples;
			return TaskStatus.Success;
		}

		// Token: 0x060045BA RID: 17850 RVA: 0x001BCC26 File Offset: 0x001BAE26
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x060045BB RID: 17851 RVA: 0x001BCC40 File Offset: 0x001BAE40
		public virtual void fts()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045BC RID: 17852 RVA: 0x001BCC80 File Offset: 0x001BAE80
		public virtual void isn()
		{
			this.targetGameObject = null;
			this.storeValue = -9215f;
		}

		// Token: 0x0400156D RID: 5485
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400156E RID: 5486
		[Tooltip("The time samples value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x0400156F RID: 5487
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001570 RID: 5488
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
