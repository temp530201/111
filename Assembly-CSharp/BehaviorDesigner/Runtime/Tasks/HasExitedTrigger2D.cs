using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002BF RID: 703
	[TaskDescription("Returns success when an object exits the 2D trigger. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasExitedTrigger2D : Conditional
	{
		// Token: 0x060037DB RID: 14299 RVA: 0x0019D50C File Offset: 0x0019B70C
		public virtual void lol(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x0019D55B File Offset: 0x0019B75B
		public virtual TaskStatus kqo()
		{
			if (!this.exitedTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x0019D55B File Offset: 0x0019B75B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.exitedTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x0019D568 File Offset: 0x0019B768
		public virtual void jje(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x0019D5B7 File Offset: 0x0019B7B7
		public virtual void guz()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x0019D5C0 File Offset: 0x0019B7C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag = a.s();
			this.otherGameObject = null;
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x0019D5B7 File Offset: 0x0019B7B7
		public virtual void mta()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x0019D5B7 File Offset: 0x0019B7B7
		public virtual void mbs()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x0019D5B7 File Offset: 0x0019B7B7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x0019D5B7 File Offset: 0x0019B7B7
		public virtual void hlm()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x0019D5DC File Offset: 0x0019B7DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerExit2D(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x0019D644 File Offset: 0x0019B844
		public virtual void cry(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x0019D694 File Offset: 0x0019B894
		public virtual void juu(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x04001026 RID: 4134
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x04001027 RID: 4135
		[Tooltip("The object that exited the trigger")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject otherGameObject;

		// Token: 0x04001028 RID: 4136
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool exitedTrigger;
	}
}
