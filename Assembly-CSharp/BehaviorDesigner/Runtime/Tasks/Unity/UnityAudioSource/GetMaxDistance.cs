using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200044D RID: 1101
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stores the max distance value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMaxDistance : Action
	{
		// Token: 0x06004569 RID: 17769 RVA: 0x001BBF23 File Offset: 0x001BA123
		public virtual void jxc()
		{
			this.targetGameObject = null;
			this.storeValue = -1943f;
		}

		// Token: 0x0600456A RID: 17770 RVA: 0x001BBF3C File Offset: 0x001BA13C
		public virtual void bfu()
		{
			this.targetGameObject = null;
			this.storeValue = 8519f;
		}

		// Token: 0x0600456B RID: 17771 RVA: 0x001BBF55 File Offset: 0x001BA155
		public virtual void lxu()
		{
			this.targetGameObject = null;
			this.storeValue = 3454f;
		}

		// Token: 0x0600456C RID: 17772 RVA: 0x001BBF6E File Offset: 0x001BA16E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.audioSource.maxDistance;
			return TaskStatus.Success;
		}

		// Token: 0x0600456D RID: 17773 RVA: 0x001BBFA1 File Offset: 0x001BA1A1
		public virtual void fao()
		{
			this.targetGameObject = null;
			this.storeValue = 4464f;
		}

		// Token: 0x0600456E RID: 17774 RVA: 0x001BBFBC File Offset: 0x001BA1BC
		public virtual void hr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600456F RID: 17775 RVA: 0x001BBFFC File Offset: 0x001BA1FC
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

		// Token: 0x06004570 RID: 17776 RVA: 0x001BC03C File Offset: 0x001BA23C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 1f;
		}

		// Token: 0x04001551 RID: 5457
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001552 RID: 5458
		[Tooltip("The max distance value of the AudioSource")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001553 RID: 5459
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001554 RID: 5460
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
