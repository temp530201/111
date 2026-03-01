using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003FA RID: 1018
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the culling mask of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCullingMask : Action
	{
		// Token: 0x060042A9 RID: 17065 RVA: 0x001B6708 File Offset: 0x001B4908
		public virtual void gxu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x001B6748 File Offset: 0x001B4948
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.cullingMask = -1;
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x001B675D File Offset: 0x001B495D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.cullingMask = this.cullingMask.value;
			return TaskStatus.Success;
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x001B6790 File Offset: 0x001B4990
		public virtual void kne()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x001B67D0 File Offset: 0x001B49D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x001B6810 File Offset: 0x001B4A10
		public virtual void ifa()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x001B6748 File Offset: 0x001B4948
		public virtual void bn()
		{
			this.targetGameObject = null;
			this.cullingMask = -1;
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x001B6850 File Offset: 0x001B4A50
		public virtual TaskStatus jzv()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycw());
				return TaskStatus.Failure;
			}
			this.light.cullingMask = this.cullingMask.value;
			return TaskStatus.Success;
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x001B6883 File Offset: 0x001B4A83
		public virtual TaskStatus nnz()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycx());
				return TaskStatus.Failure;
			}
			this.light.cullingMask = this.cullingMask.value;
			return TaskStatus.Success;
		}

		// Token: 0x060042B3 RID: 17075 RVA: 0x001B68B8 File Offset: 0x001B4AB8
		public virtual void iix()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042B4 RID: 17076 RVA: 0x001B6748 File Offset: 0x001B4948
		public virtual void nfc()
		{
			this.targetGameObject = null;
			this.cullingMask = -1;
		}

		// Token: 0x04001452 RID: 5202
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001453 RID: 5203
		[Tooltip("The culling mask to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LayerMask cullingMask;

		// Token: 0x04001454 RID: 5204
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001455 RID: 5205
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
