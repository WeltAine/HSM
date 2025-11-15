using System.Collections.Generic;
using UnityEngine;

namespace HSM
{
    //我们的基础结构就保证了一个一定可以向回访问的树结构（层级结构），也就是我们定义的parent，state的子类可以增添新的结构
    public abstract class State
    {
        private readonly StateMachine stateMachine;//状态机，用于发起切换
        public readonly State parent;//层级中的父节点
        private State activeChild;//活跃的直接子节点


        public State(StateMachine machine, State parent)
        {
            stateMachine = machine;
            this.parent = parent;
        }

        protected virtual State GetInitialState() => null;//进入该节点后的子节点初始化，没有则为叶子节点
        protected virtual State GetTransition() => null;//转换状态时的目标节点，没有则表明回到自己

        //生命周期钩子函数(虚函数)（暂时看不出来什么用处）
        protected virtual void OnEnter() { }
        protected virtual void OnExit() { }
        protected virtual void OnUpdate(float deltaTime) { }



        //内部方法，强制顺序，自定义钩子，但同时不破坏顺序约束？顺序约束的意义是什么

        //其实这两个方法最大的差异是，递归入口的调用时机与On时机之间的顺序与间隔（间隔间是否还有逻辑），Enter是向外构建（最后递归），Exit是向内拆毁（开头递归直奔外层，从外层开拆）
        internal void Enter()
        {
            if (parent != null)
            {
                parent.activeChild = this;
            }
            this.OnEnter();

            State init = GetInitialState();
            init?.Enter();
        }

        internal void Exit()
        {
            activeChild?.Exit();
            activeChild = null;
            OnExit();
        }


        internal void Update(float deltaTime)
        {

            //如果存在要切换的状态，那么请求切换
            State t = GetTransition();
            if(t != null)
            {
                stateMachine.sequencer.RequestTransition(this, t);
                return;
            }

            //否者正常更新（更新和exit是类似的）
            activeChild?.Update(deltaTime);//递归入口，也就是说是从末端向回执行
            OnUpdate(deltaTime);
        }

        //查找活跃的叶子状态节点
        public State Leaf()
        {
            State leaf = this;
            while (leaf.activeChild != null)
            {
                leaf = leaf.activeChild;
            }
            return leaf;
        }

        //返回节点到root路径上的所有节点（包括自己和root）
        public IEnumerable<State> PathToRoot()
        {
            State path = this;
            while (path != null)
            {
                yield return path;
                path = path.parent;
            }
        }
    }

}
