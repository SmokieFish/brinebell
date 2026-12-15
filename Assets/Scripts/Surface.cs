using System;
using System.Collections.Generic;

namespace Brinebell
{
    // Unity 和独立桌面启动器之间共用虚拟画布。坐标均按 1152 × 648，颜色为 RGB。
    public abstract class Surface
    {
        public float mx, my;
        public bool clicked;
        public readonly HashSet<string> held = new HashSet<string>(), pressed = new HashSet<string>();
        public abstract string SaveDirectory { get; }
        public abstract void Fill(float x,float y,float w,float h,uint color,float alpha=1);
        // 素材名不含扩展名，按从左到右、从上到下切帧，0 起。
        public abstract void Pic(string name,float x,float y,float w,float h,int col=0,int row=0,int cols=1,int rows=1,float alpha=1);
        // align 0=左, 1=中, 2=右；垂直居中，wrap 控制自动换行。
        public abstract void Text(string text,float x,float y,float w,float h,int size,uint color,int align=0,bool bold=false,bool wrap=false);
        public abstract string Edit(string id,string value,int x,int y,int w,int h,int maxLength,bool password=false);
        public abstract void Focus(string id);
        public abstract void Sound(string name);
        public abstract void Music(bool on);
        public abstract void Ask(BrainSettings settings,string context,string text,Action<Thought,string> done);
        public abstract void Cancel();
        public abstract void Quit();
        public virtual string Json(object o) => throw new NotImplementedException();
        public virtual T Read<T>(string text) where T:class => throw new NotImplementedException();
    }
}
