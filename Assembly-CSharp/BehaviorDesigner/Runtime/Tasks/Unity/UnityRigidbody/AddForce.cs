using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200036A RID: 874
	[RequiredComponent(typeof(Rigidbody))]
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Applies a force to the rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AddForce : Action
	{
		// Token: 0x06003DCC RID: 15820 RVA: 0x001AA4D4 File Offset: 0x001A86D4
		public virtual void ixo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x001AA514 File Offset: 0x001A8714
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.AddForce(this.force.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x06003DCE RID: 15822 RVA: 0x001AA54D File Offset: 0x001A874D
		public virtual void lcn()
		{
			this.targetGameObject = null;
			if (this.force != null)
			{
				this.force.Value = Vector3.zero;
			}
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x001AA54D File Offset: 0x001A874D
		public virtual void nlb()
		{
			this.targetGameObject = null;
			if (this.force != null)
			{
				this.force.Value = Vector3.zero;
			}
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x001AA54D File Offset: 0x001A874D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			if (this.force != null)
			{
				this.force.Value = Vector3.zero;
			}
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x001AA578 File Offset: 0x001A8778
		public virtual void eva()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x001AA5B8 File Offset: 0x001A87B8
		public virtual TaskStatus dlx()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvz());
				return TaskStatus.Failure;
			}
			this.rigidbody.AddForce(this.force.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x06003DD3 RID: 15827 RVA: 0x001AA54D File Offset: 0x001A874D
		public virtual void bjv()
		{
			this.targetGameObject = null;
			if (this.force != null)
			{
				this.force.Value = Vector3.zero;
			}
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x001AA5F4 File Offset: 0x001A87F4
		public virtual void hdt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DD6 RID: 15830 RVA: 0x001AA54D File Offset: 0x001A874D
		public virtual void kab()
		{
			this.targetGameObject = null;
			if (this.force != null)
			{
				this.force.Value = Vector3.zero;
			}
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x001AA634 File Offset: 0x001A8834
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

		// Token: 0x06003DD8 RID: 15832 RVA: 0x001AA674 File Offset: 0x001A8874
		public virtual void igp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001238 RID: 4664
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001239 RID: 4665
		[Tooltip("The amount of force to apply")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 force;

		// Token: 0x0400123A RID: 4666
		[Tooltip("The type of force")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public ForceMode forceMode;

		// Token: 0x0400123B RID: 4667
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400123C RID: 4668
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
