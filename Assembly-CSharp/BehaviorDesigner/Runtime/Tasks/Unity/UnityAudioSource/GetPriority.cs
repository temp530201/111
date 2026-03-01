using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000451 RID: 1105
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the priority value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetPriority : Action
	{
		// Token: 0x06004596 RID: 17814 RVA: 0x001BC5BD File Offset: 0x001BA7BD
		public virtual TaskStatus iu()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yie());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.priority;
			return TaskStatus.Success;
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x001BC5F0 File Offset: 0x001BA7F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1;
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x001BC605 File Offset: 0x001BA805
		public virtual TaskStatus heh()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yif());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.priority;
			return TaskStatus.Success;
		}

		// Token: 0x06004599 RID: 17817 RVA: 0x001BC638 File Offset: 0x001BA838
		public virtual void iun()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600459A RID: 17818 RVA: 0x001BC678 File Offset: 0x001BA878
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

		// Token: 0x0600459B RID: 17819 RVA: 0x001BC6B8 File Offset: 0x001BA8B8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.priority;
			return TaskStatus.Success;
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x001BC6EC File Offset: 0x001BA8EC
		public virtual void kxy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600459D RID: 17821 RVA: 0x001BC72C File Offset: 0x001BA92C
		public virtual void jmu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600459E RID: 17822 RVA: 0x001BC76C File Offset: 0x001BA96C
		public virtual TaskStatus nft()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yig());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.priority;
			return TaskStatus.Success;
		}

		// Token: 0x0600459F RID: 17823 RVA: 0x001BC79F File Offset: 0x001BA99F
		public virtual TaskStatus erh()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yih());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.priority;
			return TaskStatus.Success;
		}

		// Token: 0x04001561 RID: 5473
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001562 RID: 5474
		[Tooltip("The priority value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeValue;

		// Token: 0x04001563 RID: 5475
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001564 RID: 5476
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
