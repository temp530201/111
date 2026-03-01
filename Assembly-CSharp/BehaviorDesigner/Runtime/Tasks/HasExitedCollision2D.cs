using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002BD RID: 701
	[TaskDescription("Returns success when a 2D collision ends. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasExitedCollision2D : Conditional
	{
		// Token: 0x060037C6 RID: 14278 RVA: 0x0019D2F7 File Offset: 0x0019B4F7
		public virtual void czl()
		{
			this.tag = a.xnv();
			this.collidedGameObject = null;
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x0019D310 File Offset: 0x0019B510
		public virtual void hpg(Collision2D collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x0019D35F File Offset: 0x0019B55F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.exitedCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x0019D36C File Offset: 0x0019B56C
		public virtual void eio()
		{
			this.tag = a.xnw();
			this.collidedGameObject = null;
		}

		// Token: 0x060037CA RID: 14282 RVA: 0x0019D385 File Offset: 0x0019B585
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.exitedCollision = false;
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x0019D38E File Offset: 0x0019B58E
		public virtual void ooh()
		{
			this.tag = a.xnx();
			this.collidedGameObject = null;
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x0019D3A7 File Offset: 0x0019B5A7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag = a.s();
			this.collidedGameObject = null;
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x0019D3C0 File Offset: 0x0019B5C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionExit2D(Collision2D collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x04001020 RID: 4128
		[Tooltip("The tag of the GameObject to check for a collision against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x04001021 RID: 4129
		[Tooltip("The object that exited the collision")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject collidedGameObject;

		// Token: 0x04001022 RID: 4130
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool exitedCollision;
	}
}
