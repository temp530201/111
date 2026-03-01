using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000380 RID: 896
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the center of mass of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCenterOfMass : Action
	{
		// Token: 0x06003EA0 RID: 16032 RVA: 0x001AC387 File Offset: 0x001AA587
		public virtual void nvj()
		{
			this.targetGameObject = null;
			this.centerOfMass = Vector3.zero;
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x001AC3A0 File Offset: 0x001AA5A0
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

		// Token: 0x06003EA3 RID: 16035 RVA: 0x001AC387 File Offset: 0x001AA587
		public virtual void ldd()
		{
			this.targetGameObject = null;
			this.centerOfMass = Vector3.zero;
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x001AC3E0 File Offset: 0x001AA5E0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.centerOfMass = this.centerOfMass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x001AC414 File Offset: 0x001AA614
		public virtual void ngv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x001AC454 File Offset: 0x001AA654
		public virtual TaskStatus car()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwz());
				return TaskStatus.Failure;
			}
			this.rigidbody.centerOfMass = this.centerOfMass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x001AC488 File Offset: 0x001AA688
		public virtual void mwf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EA8 RID: 16040 RVA: 0x001AC387 File Offset: 0x001AA587
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.centerOfMass = Vector3.zero;
		}

		// Token: 0x06003EA9 RID: 16041 RVA: 0x001AC4C8 File Offset: 0x001AA6C8
		public virtual TaskStatus kgl()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxa());
				return TaskStatus.Failure;
			}
			this.rigidbody.centerOfMass = this.centerOfMass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x001AC387 File Offset: 0x001AA587
		public virtual void ewf()
		{
			this.targetGameObject = null;
			this.centerOfMass = Vector3.zero;
		}

		// Token: 0x06003EAB RID: 16043 RVA: 0x001AC387 File Offset: 0x001AA587
		public virtual void bxi()
		{
			this.targetGameObject = null;
			this.centerOfMass = Vector3.zero;
		}

		// Token: 0x06003EAC RID: 16044 RVA: 0x001AC4FB File Offset: 0x001AA6FB
		public virtual TaskStatus gwl()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxb());
				return TaskStatus.Failure;
			}
			this.rigidbody.centerOfMass = this.centerOfMass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EAD RID: 16045 RVA: 0x001AC52E File Offset: 0x001AA72E
		public virtual TaskStatus egg()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxc());
				return TaskStatus.Failure;
			}
			this.rigidbody.centerOfMass = this.centerOfMass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x001AC564 File Offset: 0x001AA764
		public virtual void jij()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001294 RID: 4756
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001295 RID: 4757
		[Tooltip("The center of mass of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 centerOfMass;

		// Token: 0x04001296 RID: 4758
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001297 RID: 4759
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
