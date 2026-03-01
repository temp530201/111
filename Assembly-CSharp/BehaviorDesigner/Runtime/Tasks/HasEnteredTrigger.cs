using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002BA RID: 698
	[TaskDescription("Returns success when an object enters the trigger. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
	[TaskCategory("Physics")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasEnteredTrigger : Conditional
	{
		// Token: 0x0600379F RID: 14239 RVA: 0x0019CDDC File Offset: 0x0019AFDC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnTriggerEnter(Collider other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x0019CE2B File Offset: 0x0019B02B
		public virtual void cdw()
		{
			this.tag = a.xnq();
			this.otherGameObject = null;
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x0019CE44 File Offset: 0x0019B044
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.enteredTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037A2 RID: 14242 RVA: 0x0019CE54 File Offset: 0x0019B054
		public virtual void gdv(Collider other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x0019CEA3 File Offset: 0x0019B0A3
		public virtual void gsw()
		{
			this.tag = a.xnr();
			this.otherGameObject = null;
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x0019CEBC File Offset: 0x0019B0BC
		public virtual void iol(Collider other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || other.gameObject.CompareTag(this.tag.Value))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x0019CE44 File Offset: 0x0019B044
		public virtual TaskStatus hoc()
		{
			if (!this.enteredTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x0019CF23 File Offset: 0x0019B123
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.enteredTrigger = false;
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x0019CF2C File Offset: 0x0019B12C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag = a.s();
			this.otherGameObject = null;
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x0019CE44 File Offset: 0x0019B044
		public virtual TaskStatus dct()
		{
			if (!this.enteredTrigger)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001017 RID: 4119
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag = a.s();

		// Token: 0x04001018 RID: 4120
		[Tooltip("The object that entered the trigger")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject otherGameObject;

		// Token: 0x04001019 RID: 4121
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool enteredTrigger;
	}
}
