using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002AA RID: 682
	[TaskDescription("Start a new behavior tree and return success after it has been started.")]
	[TaskIcon("{SkinColor}StartBehaviorTreeIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StartBehaviorTree : Action
	{
		// Token: 0x0600364C RID: 13900 RVA: 0x0019A6DC File Offset: 0x001988DC
		private void nyj(Behavior behavior)
		{
			this.behaviorComplete = true;
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x0019A6DC File Offset: 0x001988DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void BehaviorEnded(Behavior behavior)
		{
			this.behaviorComplete = true;
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x0019A6DC File Offset: 0x001988DC
		private void mgs(Behavior behavior)
		{
			this.behaviorComplete = true;
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x0019A6E5 File Offset: 0x001988E5
		public virtual void fta()
		{
			this.behaviorGameObject = null;
			this.group = 0;
			this.waitForCompletion = false;
			this.synchronizeVariables = false;
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x0019A714 File Offset: 0x00198914
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
			}
			else if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
			if (this.behavior != null)
			{
				List<SharedVariable> allVariables = base.Owner.GetAllVariables();
				if (allVariables != null && this.synchronizeVariables.Value)
				{
					for (int j = 0; j < allVariables.Count; j++)
					{
						this.behavior.SetVariableValue(allVariables[j].Name, allVariables[j]);
					}
				}
				this.behavior.EnableBehavior();
				if (this.waitForCompletion.Value)
				{
					this.behaviorComplete = false;
					this.behavior.OnBehaviorEnd += this.BehaviorEnded;
				}
			}
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x0019A826 File Offset: 0x00198A26
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			if (this.behavior != null && this.waitForCompletion.Value)
			{
				this.behavior.OnBehaviorEnd -= this.BehaviorEnded;
			}
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x0019A6DC File Offset: 0x001988DC
		private void bof(Behavior behavior)
		{
			this.behaviorComplete = true;
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x0019A85A File Offset: 0x00198A5A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			if (this.waitForCompletion.Value && !this.behaviorComplete)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x0019A826 File Offset: 0x00198A26
		public virtual void bcd()
		{
			if (this.behavior != null && this.waitForCompletion.Value)
			{
				this.behavior.OnBehaviorEnd -= this.BehaviorEnded;
			}
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x0019A826 File Offset: 0x00198A26
		public virtual void obg()
		{
			if (this.behavior != null && this.waitForCompletion.Value)
			{
				this.behavior.OnBehaviorEnd -= this.BehaviorEnded;
			}
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x0019A826 File Offset: 0x00198A26
		public virtual void ltf()
		{
			if (this.behavior != null && this.waitForCompletion.Value)
			{
				this.behavior.OnBehaviorEnd -= this.BehaviorEnded;
			}
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x0019A6E5 File Offset: 0x001988E5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.behaviorGameObject = null;
			this.group = 0;
			this.waitForCompletion = false;
			this.synchronizeVariables = false;
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x0019A6E5 File Offset: 0x001988E5
		public virtual void orq()
		{
			this.behaviorGameObject = null;
			this.group = 0;
			this.waitForCompletion = false;
			this.synchronizeVariables = false;
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x0019A6DC File Offset: 0x001988DC
		private void gnr(Behavior behavior)
		{
			this.behaviorComplete = true;
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x0019A826 File Offset: 0x00198A26
		public virtual void um()
		{
			if (this.behavior != null && this.waitForCompletion.Value)
			{
				this.behavior.OnBehaviorEnd -= this.BehaviorEnded;
			}
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x0019A6E5 File Offset: 0x001988E5
		public virtual void fvr()
		{
			this.behaviorGameObject = null;
			this.group = 0;
			this.waitForCompletion = false;
			this.synchronizeVariables = false;
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x0019A85A File Offset: 0x00198A5A
		public virtual TaskStatus bnx()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			if (this.waitForCompletion.Value && !this.behaviorComplete)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04000FDA RID: 4058
		[Tooltip("The GameObject of the behavior tree that should be started. If null use the current behavior")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject behaviorGameObject;

		// Token: 0x04000FDB RID: 4059
		[Tooltip("The group of the behavior tree that should be started")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt group;

		// Token: 0x04000FDC RID: 4060
		[Tooltip("Should this task wait for the behavior tree to complete?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool waitForCompletion = false;

		// Token: 0x04000FDD RID: 4061
		[Tooltip("Should the variables be synchronized?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool synchronizeVariables;

		// Token: 0x04000FDE RID: 4062
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool behaviorComplete;

		// Token: 0x04000FDF RID: 4063
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Behavior behavior;
	}
}
