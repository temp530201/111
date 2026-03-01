using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200044F RID: 1103
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the mute value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMute : Action
	{
		// Token: 0x0600457D RID: 17789 RVA: 0x001BC248 File Offset: 0x001BA448
		public virtual void cns()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600457E RID: 17790 RVA: 0x001BC288 File Offset: 0x001BA488
		public virtual void nmn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600457F RID: 17791 RVA: 0x001BC2C8 File Offset: 0x001BA4C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06004580 RID: 17792 RVA: 0x001BC2E0 File Offset: 0x001BA4E0
		public virtual void eno()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004581 RID: 17793 RVA: 0x001BC2C8 File Offset: 0x001BA4C8
		public virtual void flp()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06004583 RID: 17795 RVA: 0x001BC2C8 File Offset: 0x001BA4C8
		public virtual void euo()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x001BC320 File Offset: 0x001BA520
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.mute;
			return TaskStatus.Success;
		}

		// Token: 0x06004585 RID: 17797 RVA: 0x001BC354 File Offset: 0x001BA554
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

		// Token: 0x06004586 RID: 17798 RVA: 0x001BC2C8 File Offset: 0x001BA4C8
		public virtual void gmb()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06004587 RID: 17799 RVA: 0x001BC2C8 File Offset: 0x001BA4C8
		public virtual void gzk()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x04001559 RID: 5465
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400155A RID: 5466
		[Tooltip("The mute value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x0400155B RID: 5467
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400155C RID: 5468
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
