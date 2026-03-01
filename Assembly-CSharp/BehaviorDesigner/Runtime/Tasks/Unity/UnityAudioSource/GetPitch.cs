using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000450 RID: 1104
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the pitch value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetPitch : Action
	{
		// Token: 0x06004588 RID: 17800 RVA: 0x001BC394 File Offset: 0x001BA594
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

		// Token: 0x06004589 RID: 17801 RVA: 0x001BC3D4 File Offset: 0x001BA5D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x0600458A RID: 17802 RVA: 0x001BC3ED File Offset: 0x001BA5ED
		public virtual TaskStatus ctj()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yia());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.pitch;
			return TaskStatus.Success;
		}

		// Token: 0x0600458B RID: 17803 RVA: 0x001BC420 File Offset: 0x001BA620
		public virtual void bpm()
		{
			this.targetGameObject = null;
			this.storeValue = -5862f;
		}

		// Token: 0x0600458C RID: 17804 RVA: 0x001BC43C File Offset: 0x001BA63C
		public virtual void bvd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600458D RID: 17805 RVA: 0x001BC47C File Offset: 0x001BA67C
		public virtual void fhb()
		{
			this.targetGameObject = null;
			this.storeValue = -6090f;
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x001BC495 File Offset: 0x001BA695
		public virtual TaskStatus dcg()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yib());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.pitch;
			return TaskStatus.Success;
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x001BC4C8 File Offset: 0x001BA6C8
		public virtual TaskStatus ome()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yic());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.pitch;
			return TaskStatus.Success;
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x001BC4FB File Offset: 0x001BA6FB
		public virtual TaskStatus bkj()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yid());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.pitch;
			return TaskStatus.Success;
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x001BC52E File Offset: 0x001BA72E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.pitch;
			return TaskStatus.Success;
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x001BC564 File Offset: 0x001BA764
		public virtual void mil()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x001BC5A4 File Offset: 0x001BA7A4
		public virtual void caq()
		{
			this.targetGameObject = null;
			this.storeValue = -3697f;
		}

		// Token: 0x0400155D RID: 5469
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400155E RID: 5470
		[Tooltip("The pitch value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x0400155F RID: 5471
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001560 RID: 5472
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
