using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200036D RID: 877
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Applies a torque to the rigidbody relative to its coordinate system. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AddRelativeTorque : Action
	{
		// Token: 0x06003DE7 RID: 15847 RVA: 0x001AA990 File Offset: 0x001A8B90
		public virtual void ofv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DE8 RID: 15848 RVA: 0x001AA9D0 File Offset: 0x001A8BD0
		public virtual void dqh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DE9 RID: 15849 RVA: 0x001AAA10 File Offset: 0x001A8C10
		public virtual void jyz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DEA RID: 15850 RVA: 0x001AAA50 File Offset: 0x001A8C50
		public virtual TaskStatus lpl()
		{
			this.rigidbody.AddRelativeTorque(this.torque.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x06003DEB RID: 15851 RVA: 0x001AAA6F File Offset: 0x001A8C6F
		public virtual void mvx()
		{
			this.targetGameObject = null;
			this.torque = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DEC RID: 15852 RVA: 0x001AAA50 File Offset: 0x001A8C50
		public virtual TaskStatus eay()
		{
			this.rigidbody.AddRelativeTorque(this.torque.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x001AAA50 File Offset: 0x001A8C50
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.rigidbody.AddRelativeTorque(this.torque.Value, this.forceMode);
			return TaskStatus.Success;
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x001AAA90 File Offset: 0x001A8C90
		public virtual void cit()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x001AAA6F File Offset: 0x001A8C6F
		public virtual void jlh()
		{
			this.targetGameObject = null;
			this.torque = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x06003DF1 RID: 15857 RVA: 0x001AAAD0 File Offset: 0x001A8CD0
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

		// Token: 0x06003DF2 RID: 15858 RVA: 0x001AAA6F File Offset: 0x001A8C6F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.torque = Vector3.zero;
			this.forceMode = ForceMode.Force;
		}

		// Token: 0x04001248 RID: 4680
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001249 RID: 4681
		[Tooltip("The amount of torque to apply")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 torque;

		// Token: 0x0400124A RID: 4682
		[Tooltip("The type of torque")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public ForceMode forceMode;

		// Token: 0x0400124B RID: 4683
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400124C RID: 4684
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
