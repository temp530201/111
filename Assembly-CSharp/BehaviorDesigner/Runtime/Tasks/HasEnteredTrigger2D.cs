using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002BB RID: 699
	[TaskDescription("Returns success when an object enters the 2D trigger. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasEnteredTrigger2D : Conditional
	{
		// Token: 0x060037AB RID: 14251 RVA: 0x0019CF60 File Offset: 0x0019B160
		public virtual void hra(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x0019CFAF File Offset: 0x0019B1AF
		public virtual void egm()
		{
			this.tag = a.xns();
			this.otherGameObject = null;
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x0019CFC8 File Offset: 0x0019B1C8
		public virtual void hce()
		{
			this.tag = a.xnt();
			this.otherGameObject = null;
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x0019CFE1 File Offset: 0x0019B1E1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.enteredTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x0019CFF0 File Offset: 0x0019B1F0
		public virtual void mnm(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x0019D03F File Offset: 0x0019B23F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.enteredTrigger = false;
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x0019D048 File Offset: 0x0019B248
		public virtual void kjh(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x0019D098 File Offset: 0x0019B298
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerEnter2D(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x0019D0E7 File Offset: 0x0019B2E7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag = a.s();
			this.otherGameObject = null;
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x0019D100 File Offset: 0x0019B300
		public virtual void mpj()
		{
			this.tag = a.xnu();
			this.otherGameObject = null;
		}

		// Token: 0x0400101A RID: 4122
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x0400101B RID: 4123
		[Tooltip("The object that entered the trigger")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject otherGameObject;

		// Token: 0x0400101C RID: 4124
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool enteredTrigger;
	}
}
