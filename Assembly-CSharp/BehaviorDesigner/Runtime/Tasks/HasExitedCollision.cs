using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002BC RID: 700
	[TaskDescription("Returns success when a collision ends. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasExitedCollision : Conditional
	{
		// Token: 0x060037B5 RID: 14261 RVA: 0x0019D119 File Offset: 0x0019B319
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.exitedCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x0019D119 File Offset: 0x0019B319
		public virtual TaskStatus huz()
		{
			if (!this.exitedCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x0019D126 File Offset: 0x0019B326
		public virtual void bmk()
		{
			this.collidedGameObject = null;
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x0019D12F File Offset: 0x0019B32F
		public virtual void kpw()
		{
			this.exitedCollision = false;
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x0019D138 File Offset: 0x0019B338
		public virtual void ikz(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x0019D12F File Offset: 0x0019B32F
		public virtual void kus()
		{
			this.exitedCollision = false;
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x0019D188 File Offset: 0x0019B388
		public virtual void od(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x0019D1D8 File Offset: 0x0019B3D8
		public virtual void cxz(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x0019D240 File Offset: 0x0019B440
		public virtual void kjq(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x0019D126 File Offset: 0x0019B326
		public virtual void eqr()
		{
			this.collidedGameObject = null;
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x0019D126 File Offset: 0x0019B326
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.collidedGameObject = null;
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x0019D12F File Offset: 0x0019B32F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.exitedCollision = false;
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x0019D126 File Offset: 0x0019B326
		public virtual void njq()
		{
			this.collidedGameObject = null;
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x0019D290 File Offset: 0x0019B490
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionExit(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x0019D119 File Offset: 0x0019B319
		public virtual TaskStatus ob()
		{
			if (!this.exitedCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400101D RID: 4125
		[Tooltip("The tag of the GameObject to check for a collision against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x0400101E RID: 4126
		[Tooltip("The object that exited the collision")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject collidedGameObject;

		// Token: 0x0400101F RID: 4127
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool exitedCollision;
	}
}
