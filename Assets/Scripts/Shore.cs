using System;
using static Brinebell.Island;

namespace Brinebell
{
    public partial class Tide
    {
        static int R(float n)=>(int)Math.Round(n);
        static float Sin(double n)=>(float)Math.Sin(n);
        static float Loop(float n)=>n-(int)n;
        void Spark(int x,int y,int n,uint c,float a)
        {
            Box(x-n,y,n*2+2,2,c,a);
            Box(x,y-n,2,n*2+2,c,a);
        }
        void Shadows(int x,int y,int w)
        {
            Shape(x-w/2,y-8,w,11,0x38273a,4,.27f);
            Shape(x-w/2+5,y-5,w-10,7,0x362033,3,.18f);
        }
        void Person(Walker a,int i)
        {
            int x=R(a.x)*2,y=R(a.y)*2,frame=a.walking?(int)a.step%4:0;
            Shadows(x,y,42);
            int bob=a.walking?0:Sin(gameTime*2.7+i)>0.84f?2:0;
            g.Pic("actor"+i,x-24,y-64+bob,48,64-bob,frame,a.face,4,4);
        }
        void Placard(int i)
        {
            var a=npc[i];int x=R(a.x)*2,y=R(a.y)*2;
            var q=s.folk[i].job;
            bool special=s.ToDeliver(i)!=null || (q!=null && (!q.accepted||q.delivered&&q.due<=s.day));
            int w=special?76:56;
            Shape(x-w/2,y-92,w,25,deep,4,.93f);
            Mid(Names[i],x-w/2,y-93,56,25,15,light);
            if(special)Mid("!",x+13,y-96+R(Sin(6*gameTime)*2),18,27,21,0xffd24f);
        }
        void DrawIsland()
        {
            float t=gameTime;
            g.Pic("island",0,0,1152,648);
            for(int j=0;j<45;j++){
                int x=956+j*431%210,y=j*283%649;
                if(x<1004&&y<482)x+=56;
                float v=Sin(t*2.8+j*4.21);
                if(v<0)continue;
                int a=R(x+Sin(t+j)*8);
                Box(a-7,y,16,2,light,.7f*v);Box(a+4,y-2,7,2,light,v*.42f);
                if(v>.90f && j%2==0)Spark(a,y,4,light,v);
            }
            int boatX=1025+R(Sin(t*.45f)*8),boatY=182+R(Sin(t*1.6f)*4);
            Shape(boatX+4,boatY+95,82,17,0x217785,7,.55f);
            g.Pic("boat",boatX,boatY,84,110);
            for(int j=0;j<2;j++){
                int x=335+j*366+R(Sin(.65*t+j*4)*33),y=210+R(Sin(.8*t+j)*9);
                Shadows(x,y,29);int m=Sin(t*5+j)>.6?4:0;
                g.Pic("chick",x-14,y-28+m,28,28-m);
            }
            for(int i=0;i<5;i++){
                float f=Loop(t*.36f+i*.20f);
                int x=265+R(28*f+Sin(t+3*f)*4),y=68-R(f*69),sz=6+R(12*f);
                Shape(x,y,sz+4,sz,0xfff9d9,3,(1-f)*.86f);
            }
            for(int k=0;k<32;k++){
                var b=s.beds[k];
                if(b.crop<0)continue;
                int x=BX(k)*2,y=BY(k)*2;
                if(b.wet&&!b.Ready){
                    Shape(x-23,y-20,46,39,0x522840,6,.49f);
                    Box(x-15,y+9,9,2,0xf5c1a8,.68f);
                    Box(x+8,y+5,6,2,0xffd6c1,.68f);
                }
                int frame=b.Ready?3:b.age==0?0:b.age==1?1:2;
                g.Pic("crop"+b.crop,x-24,y-40,48,52,frame,0,4,1);
                if(b.Ready){
                    float q=Sin(4.5*t+k*0.68);
                    if(q>0)Spark(x+10,y-35,2+R(4*q),0xfffcca,q);
                }
            }
            if(target>=0 && target<32 && me.path.Count>0){
                int x=BX(target)*2,y=BY(target)*2;
                Shape(x-8,y-5,16,10,light,4,.85f);
            }
            if(page!=Page.Festival){
                for(int i=0;i<3;i++)if(npc[i].y<me.y)Person(npc[i],i+1);
                Person(me,0);
                for(int i=0;i<3;i++)if(npc[i].y>=me.y)Person(npc[i],i+1);
            }
            if(pulse>0)
            {
                float f=pulse/.65f;
                for(int j=0;j<8;j++){
                    int x=R(2*dustX+Sin(8*j)*36*(1-f)),y=R(2*dustY-Sin(f*3.14)*42+Sin(j)*15);
                    Spark(x,y,3,burst=="water"?0x9fe5ffu:0xffef99u,f);
                }
                if(burst=="water")Icon("can",2*dustX+20,2*dustY-36,36);
            }
            float evening=Math.Max(0,Math.Min(1,(s.hourMinute-990)/175f));
            if(page==Page.Festival)evening=1;
            if(s.rain && page!=Page.Festival)Box(0,0,1152,648,0x26416b,.18f);
            if(evening>0){
                Box(0,0,1152,648,0xf9692f,Sin(evening*3.14)*.23f);
                Box(0,0,1152,648,0x241e58,.54f*evening);
                Lamp(354,178,evening);Lamp(760,182,evening);Lamp(288,440,evening);Lamp(862,332,evening);Lamp(576,512,evening);
                Lamp(850,70,evening);Lamp(850,70,evening);
            }
            if(s.rain&&page!=Page.Festival){
                for(int k=0;k<144;k++){
                    int x=(1650+k*307-(int)(t*82)%1160)%1160;
                    int y=(k*191+(int)(t*540))%668-15;
                    Box(x,y,2,9,0xc1faff,.55f);Box(x-2,y+9,2,6,0xc1faff,.55f);
                }
            }
            if(page==Page.Shore)for(int i=0;i<3;i++)Placard(i);
            if(page==Page.Shore && speaking>=0 && bubble>0 && !string.IsNullOrEmpty(remark)){
                var a=npc[speaking];
                int w=Math.Min(421,remark.Length*16+20);
                int x=Math.Max(6,Math.Min(1145-w,R(2*a.x)-w/2)),y=Math.Max(71,R(2*a.y)-133);
                Shape(x-2,y-2,w+4,38,ink);
                Shape(x,y,w,34,light);
                Mid(remark,x,y,w,34,16,ink,false);
            }
        }
        void Lamp(int x,int y,float dimmer)
        {
            for(int j=6;j>=1;j--)Shape(x-7*j,y-7*j,j*14,j*14,0xffbc47,j*3,dimmer*.083f);
            Shape(x-6,y-7,13,16,0xffef9c,3,dimmer*.88f);
        }
    }
}
