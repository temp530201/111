using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000375 RID: 885
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the mass of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMass : Action
	{
		// Token: 0x06003E3B RID: 15931 RVA: 0x001AB51C File Offset: 0x001A971C
		public virtual void dco()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E3C RID: 15932 RVA: 0x001AB55C File Offset: 0x001A975C
		public virtual void uf()
		{
			this.targetGameObject = null;
			this.storeValue = 7627f;
		}

		// Token: 0x06003E3D RID: 15933 RVA: 0x001AB575 File Offset: 0x001A9775
		public virtual void jal()
		{
			this.targetGameObject = null;
			this.storeValue = 9422f;
		}

		// Token: 0x06003E3E RID: 15934 RVA: 0x001AB58E File Offset: 0x001A978E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003E3F RID: 15935 RVA: 0x001AB5A7 File Offset: 0x001A97A7
		public virtual void nwn()
		{
			this.targetGameObject = null;
			this.storeValue = -3092f;
		}

		// Token: 0x06003E40 RID: 15936 RVA: 0x001AB5C0 File Offset: 0x001A97C0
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

		// Token: 0x06003E41 RID: 15937 RVA: 0x001AB600 File Offset: 0x001A9800
		public virtual void bqn()
		{
			this.targetGameObject = null;
			this.storeValue = -3296f;
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x001AB619 File Offset: 0x001A9819
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.mass;
			return TaskStatus.Success;
		}

		// Token: 0x0400126A RID: 4714
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400126B RID: 4715
		[Tooltip("The mass of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x0400126C RID: 4716
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400126D RID: 4717
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
