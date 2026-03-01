using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000452 RID: 1106
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the spread value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSpread : Action
	{
		// Token: 0x060045A0 RID: 17824 RVA: 0x001BC7D4 File Offset: 0x001BA9D4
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

		// Token: 0x060045A1 RID: 17825 RVA: 0x001BC814 File Offset: 0x001BAA14
		public virtual TaskStatus fnv()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yii());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.spread;
			return TaskStatus.Success;
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x001BC847 File Offset: 0x001BAA47
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x001BC860 File Offset: 0x001BAA60
		public virtual TaskStatus ncb()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yij());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.spread;
			return TaskStatus.Success;
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x001BC894 File Offset: 0x001BAA94
		public virtual void dus()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x001BC8D4 File Offset: 0x001BAAD4
		public virtual void gkz()
		{
			this.targetGameObject = null;
			this.storeValue = -1008f;
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x001BC8F0 File Offset: 0x001BAAF0
		public virtual void mdk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x001BC930 File Offset: 0x001BAB30
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.spread;
			return TaskStatus.Success;
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x001BC963 File Offset: 0x001BAB63
		public virtual void gj()
		{
			this.targetGameObject = null;
			this.storeValue = -9017f;
		}

		// Token: 0x060045A9 RID: 17833 RVA: 0x001BC97C File Offset: 0x001BAB7C
		public virtual void isa()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045AA RID: 17834 RVA: 0x001BC9BC File Offset: 0x001BABBC
		public virtual TaskStatus hns()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yik());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.spread;
			return TaskStatus.Success;
		}

		// Token: 0x060045AB RID: 17835 RVA: 0x001BC9EF File Offset: 0x001BABEF
		public virtual TaskStatus fwe()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yil());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.spread;
			return TaskStatus.Success;
		}

		// Token: 0x04001565 RID: 5477
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001566 RID: 5478
		[Tooltip("The spread value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001567 RID: 5479
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001568 RID: 5480
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
