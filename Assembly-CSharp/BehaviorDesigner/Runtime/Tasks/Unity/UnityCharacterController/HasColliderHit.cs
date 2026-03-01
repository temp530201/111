using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000430 RID: 1072
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Returns Success if the collider hit another object, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasColliderHit : Conditional
	{
		// Token: 0x0600445C RID: 17500 RVA: 0x001B99A0 File Offset: 0x001B7BA0
		public virtual void ntz()
		{
			this.targetGameObject = null;
			this.tag = a.yfj();
			this.collidedGameObject = null;
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x001B99C0 File Offset: 0x001B7BC0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.tag = a.s();
			this.collidedGameObject = null;
		}

		// Token: 0x0600445E RID: 17502 RVA: 0x001B99E0 File Offset: 0x001B7BE0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnControllerColliderHit(ControllerColliderHit hit)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(hit.gameObject.tag))
			{
				this.collidedGameObject.Value = hit.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x001B9A34 File Offset: 0x001B7C34
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.enteredCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x001B9A41 File Offset: 0x001B7C41
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.enteredCollision = false;
		}

		// Token: 0x06004461 RID: 17505 RVA: 0x001B9A41 File Offset: 0x001B7C41
		public virtual void fon()
		{
			this.enteredCollision = false;
		}

		// Token: 0x040014E5 RID: 5349
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014E6 RID: 5350
		[Tooltip("The tag of the GameObject to check for a collision against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x040014E7 RID: 5351
		[Tooltip("The object that started the collision")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject collidedGameObject;

		// Token: 0x040014E8 RID: 5352
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool enteredCollision;
	}
}
