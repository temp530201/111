using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000435 RID: 1077
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Sets the radius of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetRadius : Action
	{
		// Token: 0x06004492 RID: 17554 RVA: 0x001BA1BB File Offset: 0x001B83BB
		public virtual TaskStatus cyt()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfx());
				return TaskStatus.Failure;
			}
			this.characterController.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004494 RID: 17556 RVA: 0x001BA1EE File Offset: 0x001B83EE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.characterController.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x001BA221 File Offset: 0x001B8421
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.radius = 0f;
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x001BA23C File Offset: 0x001B843C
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

		// Token: 0x06004497 RID: 17559 RVA: 0x001BA27C File Offset: 0x001B847C
		public virtual void mpm()
		{
			this.targetGameObject = null;
			this.radius = -4809f;
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x001BA295 File Offset: 0x001B8495
		public virtual void drd()
		{
			this.targetGameObject = null;
			this.radius = 3977f;
		}

		// Token: 0x040014F8 RID: 5368
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014F9 RID: 5369
		[Tooltip("The radius of the CharacterController")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat radius;

		// Token: 0x040014FA RID: 5370
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014FB RID: 5371
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
