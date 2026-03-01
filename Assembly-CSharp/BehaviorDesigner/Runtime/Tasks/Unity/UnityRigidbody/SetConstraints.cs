using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000381 RID: 897
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the constraints of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetConstraints : Action
	{
		// Token: 0x06003EB0 RID: 16048 RVA: 0x001AC5A4 File Offset: 0x001AA7A4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x001AC5E4 File Offset: 0x001AA7E4
		public virtual void jnm()
		{
			this.targetGameObject = null;
			this.constraints = RigidbodyConstraints.None;
		}

		// Token: 0x06003EB2 RID: 16050 RVA: 0x001AC5E4 File Offset: 0x001AA7E4
		public virtual void nwd()
		{
			this.targetGameObject = null;
			this.constraints = RigidbodyConstraints.None;
		}

		// Token: 0x06003EB3 RID: 16051 RVA: 0x001AC5F4 File Offset: 0x001AA7F4
		public virtual void irt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EB4 RID: 16052 RVA: 0x001AC5E4 File Offset: 0x001AA7E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.constraints = RigidbodyConstraints.None;
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x001AC5E4 File Offset: 0x001AA7E4
		public virtual void dhu()
		{
			this.targetGameObject = null;
			this.constraints = RigidbodyConstraints.None;
		}

		// Token: 0x06003EB6 RID: 16054 RVA: 0x001AC634 File Offset: 0x001AA834
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.constraints = this.constraints;
			return TaskStatus.Success;
		}

		// Token: 0x04001298 RID: 4760
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001299 RID: 4761
		[Tooltip("The constraints of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public RigidbodyConstraints constraints;

		// Token: 0x0400129A RID: 4762
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400129B RID: 4763
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
