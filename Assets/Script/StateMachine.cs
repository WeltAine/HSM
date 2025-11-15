using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace HSM 
{
    public class StateMachine
    {
        public readonly State root;
        public readonly TransitionSequencer sequencer;

        private bool started = false;


        public StateMachine(State root)
        {
            this.root = root;
            sequencer = new TransitionSequencer(this);
        }

        public void Start()
        {
            if (started) return;

            started = true;
            root.Enter();
        }


        //暂时看不出来为什么这么写
        public void Tick(float deltaTime)
        {
            if(!started) Start();

            InternalTick(deltaTime);
            //sequencer.Tick(deltaTime);//完全由序列器来负责更新
        }

        internal void InternalTick(float deltaTime) => root.Update(deltaTime);



        public void ChangeState(State from, State to)
        {

            if (from == to || from == null || to == null) return;

            State lca = sequencer.Lca(from, to);

            for(State s = from; s != lca; s = s.parent)
            {
                s.Exit();//？？？为什么不直接重lca触发wxit，反正递归
            }


            Stack<State> stack = new Stack<State>();
            for(State s = to; s != lca; s = s.parent)
            {
                stack.Push(s);
            }

            while (stack.Count > 0)
            {
                stack.Pop().Enter();
            }
        }


        
    }

}
