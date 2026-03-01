using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B9 RID: 697
	[TaskDescription("Returns success when a 2D collision starts. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasEnteredCollision2D : Conditional
	{
		// Token: 0x06003793 RID: 14227 RVA: 0x0019CD13 File Offset: 0x0019AF13
		public virtual TaskStatus nke()
		{
			if (!this.enteredCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x0019CD20 File Offset: 0x0019AF20
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.enteredCollision = false;
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x0019CD29 File Offset: 0x0019AF29
		public virtual void gqj()
		{
			this.tag = a.xno();
			this.collidedGameObject = null;
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x0019CD42 File Offset: 0x0019AF42
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag = a.s();
			this.collidedGameObject = null;
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x0019CD5C File Offset: 0x0019AF5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionEnter2D(Collision2D collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x0019CD13 File Offset: 0x0019AF13
		public virtual TaskStatus fsq()
		{
			if (!this.enteredCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x0019CD13 File Offset: 0x0019AF13
		public virtual TaskStatus nln()
		{
			if (!this.enteredCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x0019CDAB File Offset: 0x0019AFAB
		public virtual void dap()
		{
			this.tag = a.xnp();
			this.collidedGameObject = null;
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x0019CD13 File Offset: 0x0019AF13
		public virtual TaskStatus crs()
		{
			if (!this.enteredCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x0019CD13 File Offset: 0x0019AF13
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.enteredCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x0019CD20 File Offset: 0x0019AF20
		public virtual void lux()
		{
			this.enteredCollision = false;
		}

		// Token: 0x04001014 RID: 4116
		[Tooltip("The tag of the GameObject to check for a collision against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x04001015 RID: 4117
		[Tooltip("The object that started the collision")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject collidedGameObject;

		// Token: 0x04001016 RID: 4118
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool enteredCollision;
	}
}
