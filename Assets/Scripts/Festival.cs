namespace Brinebell
{
    public partial class Tide
    {
        static readonly string[] Lines={
            "还记得第一炉海盐面包吗？今天我把脆饼烤成了小船。喏，这一盘给你，剩下的分给整条街！",
            "从前我站在塔上，总是最后一个看见灯火的人。今晚换个位置，和你们一起，看看自己的家。",
            "风旗在响。你听，像不像一颗颗蓝莓滚进竹篮的声音？这次我把我们四个人的影子，也绣进了海里。",
            "第一盏灯飘向了海面。有人分饼，有人牵住风旗，远处的塔铃轻轻响了一声。明早，岛上又有新的约定。"
        };
        static readonly Walker[] Party={new Walker(432,208),new Walker(462,207),new Walker(494,207),new Walker(527,208)};
        void Advance(){
            if(++sceneLine>=Lines.Length){Close();Toast("潮灯夜 · 明天见，老朋友");}
            else Play(sceneLine==3?"chime":"talk");
        }
        void Lanterns()
        {
            Box(0,0,1152,648,0x231845,.32f);
            float t=gameTime;
            for(int j=0;j<21;j++){
                float h=Loop(t*.031f+j*.347f);
                int x=(62+173*j)%1112+R(20*Sin(t*.69+j*73)),y=465-R(h*470);
                float a=Sin(h*3.14159f);
                Lamp(x,y,a);
                Shape(x-9,y-12,18,24,0xff7842,4,a);
                Shape(x-6,y-9,12,17,0xffd067,2,a);
                Box(x-3,y-5,6,9,light,a);
                Box(x-5,y+10,10,4,0x964353,a);
            }
            for(int j=0;j<4;j++)Person(Party[j],j);
            for(int j=0;j<55;j++){
                float glint=Sin(t*2.9+j*46);
                if(glint>0)Spark(45+97*j%1080,26+(121*j)%400+R(Sin(t+j*8)*5),3,0xffee8a,glint);
            }
            Shape(461,44,230,59,deep,8,.95f);
            Mid("潮  灯  夜",462,43,228,58,29,light);
            Panel(106,451,940,172);
            if(sceneLine<3)Portrait(sceneLine,129,473,127);
            else g.Pic("face0",127,473,128,128);
            T(sceneLine<3?Island.Names[sceneLine]:"潮铃农场",280,470,338,41,23,teal,0,true);
            T(Lines[sceneLine],281,509,570,88,18,ink,0,false,true);
            Mid((sceneLine+1)+" / 4",872,490,136,35,16,dim);
            if(Button(866,541,150,45,sceneLine==3?"回到农场":"继续",true))Advance();
        }
    }
}
