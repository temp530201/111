using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200044E RID: 1102
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the min distance value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMinDistance : Action
	{
		// Token: 0x06004571 RID: 17777 RVA: 0x001BC055 File Offset: 0x001BA255
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.minDistance;
			return TaskStatus.Success;
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x001BC088 File Offset: 0x001BA288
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

		// Token: 0x06004574 RID: 17780 RVA: 0x001BC0C8 File Offset: 0x001BA2C8
		public virtual void jxq()
		{
			this.targetGameObject = null;
			this.storeValue = 507f;
		}

		// Token: 0x06004575 RID: 17781 RVA: 0x001BC0E1 File Offset: 0x001BA2E1
		public virtual void jej()
		{
			this.targetGameObject = null;
			this.storeValue = -4243f;
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x001BC0FA File Offset: 0x001BA2FA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x06004577 RID: 17783 RVA: 0x001BC113 File Offset: 0x001BA313
		public virtual void dkg()
		{
			this.targetGameObject = null;
			this.storeValue = -2081f;
		}

		// Token: 0x06004578 RID: 17784 RVA: 0x001BC12C File Offset: 0x001BA32C
		public virtual void jep()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004579 RID: 17785 RVA: 0x001BC16C File Offset: 0x001BA36C
		public virtual void has()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600457A RID: 17786 RVA: 0x001BC1AC File Offset: 0x001BA3AC
		public virtual void lyu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600457B RID: 17787 RVA: 0x001BC1EC File Offset: 0x001BA3EC
		public virtual void ojh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600457C RID: 17788 RVA: 0x001BC22C File Offset: 0x001BA42C
		public virtual void iyy()
		{
			this.targetGameObject = null;
			this.storeValue = -5960f;
		}

		// Token: 0x04001555 RID: 5461
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001556 RID: 5462
		[Tooltip("The min distance value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001557 RID: 5463
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001558 RID: 5464
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
