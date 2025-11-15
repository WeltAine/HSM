using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;


namespace HSM
{
    public class TransitionSequencer
    {
        private readonly StateMachine stateMachine;

        ISequence sequencer;//
        Action nextPhase;
        (State from, State to)? pending;//待定
        State lastFrom, lastTo;

        public TransitionSequencer(StateMachine stateMachine)
        {
            this.stateMachine = stateMachine;
        }


        //状态转换，但实际实现不再这里（当然，可以是这里）
        public void RequestTransition(State from, State to)
        {
            stateMachine.ChangeState(from, to);

            ////当接到转换时先看看是否有效，再看看目前是否有别的序列再运行
            ////有就放到待定里头，没有就看是转换状态
            //if (to == null || from == to) return;
            //if (sequencer != null)
            //{
            //    pending = (from, to);
            //    return;
            //}
            //BeginTransition(from, to);
        }

        //开启转换（过度）
        void BeginTransition(State from, State to) {
            //停用旧分支？？？
            {//暂时占位用
                sequencer = new NoopPhase();
                sequencer.Start();
            }

            nextPhase = () =>
            {
                //改变状态
                stateMachine.ChangeState(from, to);
                //启用新分支
                sequencer = new NoopPhase();
                sequencer.Start();
            };

        }

        //完成当前过度流程
        void EndTransition() {
            sequencer = null;

            if (pending.HasValue)
            {
                (State from, State to) p = pending.Value;
                pending = null;
                BeginTransition(p.from, p.to);
            }
        }

        public void Tick(float deltaTime)
        {
            if(sequencer != null)
            {
                if (sequencer.Update())
                {
                    if(nextPhase != null)
                    {//???为什么这么写
                        var n = nextPhase;
                        nextPhase = null;
                        n();
                    }
                    else
                    {
                        EndTransition();
                    }
                    return;//不对状态节点进行更新
                }
            }

            stateMachine.InternalTick(deltaTime);//状态节点更新
        }

        //最低公共父级
        public State Lca(State a, State b)
        {
            HashSet<State> set = new HashSet<State>();

            foreach (State pathNode in a.PathToRoot())
            {
                set.Add(pathNode);
            }

            foreach (State pathNode in b.PathToRoot())
            {
                if (set.Contains(pathNode))
                {
                    return pathNode;
                }
            }
            return null;

        }
    }


    public interface ISequence
    {
        bool IsDone { get; }//序列是否完成
        void Start();//开始序列
        bool Update();//序列执行
    }

    //立即结束序列，类似于空序列
    public class NoopPhase : ISequence
    {
        public bool IsDone { get; private set; }

        public void Start() => IsDone = true;

        public bool Update() => IsDone;
    }
}
