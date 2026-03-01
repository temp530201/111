using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B8 RID: 696
	[TaskDescription("Returns success when a collision starts. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasEnteredCollision : Conditional
	{
		// Token: 0x06003785 RID: 14213 RVA: 0x0019CB59 File Offset: 0x0019AD59
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.enteredCollision)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x0019CB66 File Offset: 0x0019AD66
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.enteredCollision = false;
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x0019CB66 File Offset: 0x0019AD66
		public virtual void ckz()
		{
			this.enteredCollision = false;
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x0019CB70 File Offset: 0x0019AD70
		public virtual void ikh(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x0019CBD7 File Offset: 0x0019ADD7
		public virtual void jpq()
		{
			this.tag = a.xnm();
			this.collidedGameObject = null;
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x0019CB66 File Offset: 0x0019AD66
		public virtual void mfg()
		{
			this.enteredCollision = false;
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x0019CB66 File Offset: 0x0019AD66
		public virtual void xg()
		{
			this.enteredCollision = false;
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x0019CBF0 File Offset: 0x0019ADF0
		public virtual void hac()
		{
			this.tag = a.xnn();
			this.collidedGameObject = null;
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x0019CC09 File Offset: 0x0019AE09
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag = a.s();
			this.collidedGameObject = null;
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x0019CB66 File Offset: 0x0019AD66
		public virtual void ner()
		{
			this.enteredCollision = false;
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x0019CC24 File Offset: 0x0019AE24
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnCollisionEnter(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x0019CC74 File Offset: 0x0019AE74
		public virtual void keu(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x0019CCC4 File Offset: 0x0019AEC4
		public virtual void kqr(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || collision.gameObject.CompareTag(this.tag.Value))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x04001011 RID: 4113
		[Tooltip("The tag of the GameObject to check for a collision against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x04001012 RID: 4114
		[Tooltip("The object that started the collision")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject collidedGameObject;

		// Token: 0x04001013 RID: 4115
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool enteredCollision;
	}
}
