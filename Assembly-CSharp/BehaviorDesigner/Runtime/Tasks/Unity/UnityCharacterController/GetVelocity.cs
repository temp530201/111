using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x0200042F RID: 1071
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Stores the velocity of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetVelocity : Action
	{
		// Token: 0x06004454 RID: 17492 RVA: 0x001B986D File Offset: 0x001B7A6D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06004455 RID: 17493 RVA: 0x001B9886 File Offset: 0x001B7A86
		public virtual TaskStatus git()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfh());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x06004456 RID: 17494 RVA: 0x001B98B9 File Offset: 0x001B7AB9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x06004457 RID: 17495 RVA: 0x001B986D File Offset: 0x001B7A6D
		public virtual void eyz()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06004458 RID: 17496 RVA: 0x001B98EC File Offset: 0x001B7AEC
		public virtual TaskStatus fab()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfi());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x06004459 RID: 17497 RVA: 0x001B9920 File Offset: 0x001B7B20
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

		// Token: 0x0600445A RID: 17498 RVA: 0x001B986D File Offset: 0x001B7A6D
		public virtual void fdo()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x001B9960 File Offset: 0x001B7B60
		public virtual void fmd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040014E1 RID: 5345
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014E2 RID: 5346
		[Tooltip("The velocity of the CharacterController")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040014E3 RID: 5347
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014E4 RID: 5348
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
