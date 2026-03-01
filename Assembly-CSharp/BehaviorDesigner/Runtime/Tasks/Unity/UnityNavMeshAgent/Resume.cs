using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003CE RID: 974
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Resumes the movement along the current path after a pause. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Resume : Action
	{
		// Token: 0x0600416C RID: 16748 RVA: 0x001B31A8 File Offset: 0x001B13A8
		public virtual void mpa()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x001B31B1 File Offset: 0x001B13B1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = false;
			return TaskStatus.Success;
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x001B31A8 File Offset: 0x001B13A8
		public virtual void oma()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x001B31DC File Offset: 0x001B13DC
		public virtual void ers()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x001B321C File Offset: 0x001B141C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x001B325C File Offset: 0x001B145C
		public virtual void ntv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x001B31A8 File Offset: 0x001B13A8
		public virtual void lpe()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x001B31A8 File Offset: 0x001B13A8
		public virtual void idq()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x001B31A8 File Offset: 0x001B13A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040013B3 RID: 5043
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013B4 RID: 5044
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013B5 RID: 5045
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
