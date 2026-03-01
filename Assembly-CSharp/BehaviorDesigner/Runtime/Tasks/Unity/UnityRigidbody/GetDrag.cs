using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000372 RID: 882
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the drag of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetDrag : Action
	{
		// Token: 0x06003E1A RID: 15898 RVA: 0x001AB064 File Offset: 0x001A9264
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

		// Token: 0x06003E1B RID: 15899 RVA: 0x001AB0A4 File Offset: 0x001A92A4
		public virtual void bve()
		{
			this.targetGameObject = null;
			this.storeValue = 7174f;
		}

		// Token: 0x06003E1C RID: 15900 RVA: 0x001AB0BD File Offset: 0x001A92BD
		public virtual void kvs()
		{
			this.targetGameObject = null;
			this.storeValue = 1584f;
		}

		// Token: 0x06003E1D RID: 15901 RVA: 0x001AB0D6 File Offset: 0x001A92D6
		public virtual TaskStatus dao()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwe());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.drag;
			return TaskStatus.Success;
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x001AB109 File Offset: 0x001A9309
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x001AB122 File Offset: 0x001A9322
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.drag;
			return TaskStatus.Success;
		}

		// Token: 0x06003E20 RID: 15904 RVA: 0x001AB155 File Offset: 0x001A9355
		public virtual void kdr()
		{
			this.targetGameObject = null;
			this.storeValue = 7002f;
		}

		// Token: 0x06003E21 RID: 15905 RVA: 0x001AB16E File Offset: 0x001A936E
		public virtual void gow()
		{
			this.targetGameObject = null;
			this.storeValue = -6076f;
		}

		// Token: 0x0400125E RID: 4702
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400125F RID: 4703
		[Tooltip("The drag of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001260 RID: 4704
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001261 RID: 4705
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
