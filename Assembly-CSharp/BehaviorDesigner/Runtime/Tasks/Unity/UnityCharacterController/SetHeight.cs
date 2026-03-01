using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000434 RID: 1076
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Sets the height of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetHeight : Action
	{
		// Token: 0x06004488 RID: 17544 RVA: 0x001B9FD0 File Offset: 0x001B81D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.characterController.height = this.height.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004489 RID: 17545 RVA: 0x001BA004 File Offset: 0x001B8204
		public virtual void mhf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600448A RID: 17546 RVA: 0x001BA044 File Offset: 0x001B8244
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.height = 0f;
		}

		// Token: 0x0600448B RID: 17547 RVA: 0x001BA05D File Offset: 0x001B825D
		public virtual void kjk()
		{
			this.targetGameObject = null;
			this.height = 4319f;
		}

		// Token: 0x0600448C RID: 17548 RVA: 0x001BA076 File Offset: 0x001B8276
		public virtual TaskStatus fab()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfv());
				return TaskStatus.Failure;
			}
			this.characterController.height = this.height.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600448D RID: 17549 RVA: 0x001BA0AC File Offset: 0x001B82AC
		public virtual void kaf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600448E RID: 17550 RVA: 0x001BA0EC File Offset: 0x001B82EC
		public virtual void dux()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x001BA12C File Offset: 0x001B832C
		public virtual void gja()
		{
			this.targetGameObject = null;
			this.height = 6833f;
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x001BA148 File Offset: 0x001B8348
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x001BA188 File Offset: 0x001B8388
		public virtual TaskStatus gou()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfw());
				return TaskStatus.Failure;
			}
			this.characterController.height = this.height.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040014F4 RID: 5364
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014F5 RID: 5365
		[Tooltip("The height of the CharacterController")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat height;

		// Token: 0x040014F6 RID: 5366
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014F7 RID: 5367
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
