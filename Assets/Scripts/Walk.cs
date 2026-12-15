using System;
using System.Collections.Generic;

namespace Brinebell
{
    // 足点在地图像素坐标中移动。按需寻路，避免隔着屋顶交互。
    public sealed class Walker
    {
        public float x,y,step;
        public int face;
        public bool walking;
        public readonly Queue<int> path=new Queue<int>();
        const int W=144,H=81;
        public Walker(float x,float y){this.x=x;this.y=y;}
        public float Distance(float a,float b)=> (float)Math.Sqrt((x-a)*(x-a)+(y-b)*(y-b));
        public static bool Open(float x,float y)
        {
            if(x>=442 && x<=542 && y>=196 && y<=215)return true;
            if(y<90 || y>271 || x<57 || x>446)return false;
            if(y<118 && (x<185||x>340))return false;
            if(y<=97 && x>=232&&x<=315)return false;
            if(y>=159 && y<245 && x<150)return false;
            if(y>145 && y<187 && x>416)return false;
            if(y>227 && x>410)return false;
            if(y>265 && (x<159||x>390))return false;
            if(y<150 && y>142 && (x>=180 && x<=238||x>=320 && x<=378))return false;
            if(y>235 && y<245 && (x>=179 && x<=238||x>=320 && x<=379))return false;
            return true;
        }
        public void MoveTo(float tx,float ty)
        {
            path.Clear();
            int origin=(int)Math.Round(y/4)*W+(int)Math.Round(x/4), goal=origin;
            if(!Open(origin%W*4,origin/W*4))
            {
                float d=float.MaxValue;
                for(int p=0;p<W*H;p++){
                    int u=p%W*4,v=p/W*4;
                    if(!Open(u,v))continue;
                    float error=Distance(u,v);
                    if(error<d){goal=p;d=error;}
                }
                origin=goal;
            }
            float best=float.MaxValue;
            var prev=new int[W*H];
            var q=new Queue<int>(); q.Enqueue(origin);prev[origin]=-1;
            while(q.Count>0)
            {
                int a=q.Dequeue(),cx=(a%W)*4,cy=a/W*4;
                float delta=(cx-tx)*(cx-tx)+(cy-ty)*(cy-ty);
                if(delta<best){best=delta;goal=a;if(delta<=4)break;}
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
                    int next=a+dy*W+dx;
                    if(next<0||next>=prev.Length || prev[next]!=0 || !Open(cx+4*dx,cy+4*dy)) continue;
                    if(dx*dy!=0 && (!Open(cx+4*dx,cy)||!Open(cx,cy+4*dy)))continue;
                    prev[next]=a;q.Enqueue(next);
                }
            }
            var rev=new Stack<int>();
            for(int p=goal;p!=origin;p=prev[p])rev.Push(p);
            foreach(int n in rev)path.Enqueue(n);
        }
        public void Face(float dx,float dy)
        {
            face=Math.Abs(dx)>Math.Abs(dy)?(dx<0?1:2):(dy<0?3:0);
        }
        public void Tick(float distance,int h=0,int v=0)
        {
            float px=x,py=y;
            if(h!=0||v!=0){
                path.Clear();
                if(h*v!=0)distance*=.707107f;
                while(distance>0){
                    float unit=Math.Min(3,distance);
                    if(Open(x+h*unit,y))x+=h*unit;
                    if(Open(x,y+v*unit))y+=v*unit;
                    distance-=unit;
                }
                Face(h,v);
            }
            else while(path.Count>0 && distance>.001f){
                int p=path.Peek();float a=p%W*4,b=p/W*4,d=Distance(a,b);
                if(d<.001f){path.Dequeue();continue;}
                float r=Math.Min(distance,d)/d;
                x+=(a-x)*r;y+=(b-y)*r;distance-=d*r;
                if(r>=1)path.Dequeue();
            }
            walking=x!=px||y!=py;
            if(walking) {step+=Distance(px,py)/7f;if(h==0 && v==0)Face(x-px,y-py);}
        }
    }
}
