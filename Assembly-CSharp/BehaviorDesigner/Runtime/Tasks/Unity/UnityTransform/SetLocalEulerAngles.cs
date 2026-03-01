using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x0200030A RID: 778
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Sets the local euler angles of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetLocalEulerAngles : Action
	{
		// Token: 0x06003A96 RID: 14998 RVA: 0x001A3D2B File Offset: 0x001A1F2B
		public virtual void dia()
		{
			this.targetGameObject = null;
			this.localEulerAngles = Vector3.zero;
		}

		// Token: 0x06003A97 RID: 14999 RVA: 0x001A3D2B File Offset: 0x001A1F2B
		public virtual void osc()
		{
			this.targetGameObject = null;
			this.localEulerAngles = Vector3.zero;
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x001A3D44 File Offset: 0x001A1F44
		public virtual void kon()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x001A3D84 File Offset: 0x001A1F84
		public virtual void jic()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x001A3DC4 File Offset: 0x001A1FC4
		public virtual void hss()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A9B RID: 15003 RVA: 0x001A3E04 File Offset: 0x001A2004
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.localEulerAngles = this.localEulerAngles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A9C RID: 15004 RVA: 0x001A3E38 File Offset: 0x001A2038
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A9D RID: 15005 RVA: 0x001A3E78 File Offset: 0x001A2078
		public virtual TaskStatus blc()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrc());
				return TaskStatus.Failure;
			}
			this.targetTransform.localEulerAngles = this.localEulerAngles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x001A3D2B File Offset: 0x001A1F2B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.localEulerAngles = Vector3.zero;
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x001A3D2B File Offset: 0x001A1F2B
		public virtual void bjj()
		{
			this.targetGameObject = null;
			this.localEulerAngles = Vector3.zero;
		}

		// Token: 0x04001119 RID: 4377
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400111A RID: 4378
		[Tooltip("The local euler angles of the Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 localEulerAngles;

		// Token: 0x0400111B RID: 4379
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x0400111C RID: 4380
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
