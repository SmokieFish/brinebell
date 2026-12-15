using System;
using System.Collections.Generic;
using System.Reflection;

namespace Brinebell
{
    // 输入通过 Surface 和 Tide.Tick 进入游戏。用界面的实际文本定位按钮，
    // 不假定屏幕分辨率、对话框位置或角色行走耗时。测试不读写玩家存档。
    public static class PlayChecks
    {
        public static string Run()
        {
            var suite = new Suite();
            suite.Boundaries();
            suite.HarvestAndVisit();
            suite.Courier();
            suite.Settings();
            return "潮铃农场 · " + suite.count + " 项交互检查全部通过";
        }

        sealed class Suite
        {
            public int count;

            void Check(bool success, string message)
            {
                if (!success) throw new Exception("交互测试失败 · " + message);
                count++;
            }

            public void Boundaries()
            {
                // 这些合法足点直接舍入到 4 像素网格时，起点会落在障碍物内。
                float[,] starts = { {57,245}, {185,90}, {390,271}, {542,215} };
                for (int i = 0; i < starts.GetLength(0); i++)
                {
                    var screen = new Screen();
                    var me = screen.Player;
                    me.x = starts[i,0];
                    me.y = starts[i,1];
                    string point = "(" + me.x + ", " + me.y + ")";
                    Check(Walker.Open(me.x, me.y), "边界点可站立 " + point);
                    int k = Array.FindIndex(screen.State.beds, b => b.Ready);
                    screen.Field(k);
                    screen.Tick();
                    Check(screen.State.harvested == 0, "尚未到达不能远程收割 " + point);
                    screen.Until(() => screen.State.harvested > 0, "边界点寻路 " + point);
                    Check(me.Distance(Screen.BedX(k), Screen.BedY(k)) < 12 && screen.State.harvested == 1,
                        "从边界走到田里，只收割一次 " + point);
                    screen.Shutdown();
                }

                var f = new Screen();
                var player = f.Player;
                player.x = 196;
                player.y = 141.9f;
                f.held.Add("s");
                f.game.Tick(.08f);
                f.held.Clear();
                Check(player.y <= 142 && Walker.Open(player.x, player.y), "低帧率下移动也不能穿过围栏");

                int index = Array.FindIndex(f.State.beds, b => b.Ready && b.crop == 2);
                f.Field(index);
                player.path.Clear(); // 模拟寻路失败，不能把空路径当作已抵达。
                f.Tick();
                Check(f.State.harvested == 0 && f.Inspect<int>("target") < 0, "没有可行路径时取消远程操作");
                f.Field(index);
                f.held.Add("d");
                f.Tick();
                f.held.Clear();
                for (int j = 0; j < 80; j++) f.Tick();
                Check(f.State.harvested == 0 && player.path.Count == 0, "方向键打断自动行走与收割");
                f.Shutdown();
            }

            public void HarvestAndVisit()
            {
                var f = new Screen();
                var s = f.State;
                var baker = s.folk[0];
                int k = Array.FindIndex(s.beds, b => b.Ready && b.crop == Island.Likes[0]);
                Check(k >= 0 && s.IsValid(), "新农场有可收获金麦");
                int wheat = s.stock[1];
                f.Field(k);
                f.Until(() => s.beds[k].crop < 0, "收获金麦");
                Check(s.harvested == 1 && s.stock[1] == wheat + 1, "收获计入背包");
                Check(baker.harvestDay == s.day && baker.notes.Count > 0, "附近的麦冬目击收成");

                f.Key("1");
                int seeds = s.seeds[0];
                f.Field(k);
                f.Until(() => s.beds[k].crop == 0, "点击空地播种");
                Check(s.seeds[0] == seeds - 1 && s.sown == 1 && !s.beds[k].wet, "播种只消耗一袋");
                f.Field(k);
                f.Until(() => s.beds[k].wet, "再次点击浇水");
                Check(baker.waterDay == s.day && s.beds[k].age == 0, "浇水有目击记录，尚未生长");
                Check(f.observations == 1 && baker.reactedDay == s.day && !f.Inspect<bool>("observing"),
                    "同一居民每天最多主动回应一次，服务离线后仍能继续互动");
                int affection = baker.affinity;
                f.Field(k);
                f.Tick();
                Check(baker.affinity == affection && s.sown == 1 && s.seeds[0] == seeds - 1, "重复浇水不能刷好感或消耗种子");

                f.Meet(0);
                Check(f.Player.Distance(f.People[0].x, f.People[0].y) < 24, "走近后才打开对话");
                int time = s.hourMinute;
                for (int i = 0; i < 30; i++) f.Tick();
                Check(s.hourMinute == time, "谈话时暂停游戏时间");
                f.Button("金麦 ×" + s.stock[1]);
                Check(baker.giftDay == s.day && baker.affinity == affection + 4 && s.stock[1] == wheat, "偏爱的礼物提高好感");
                f.Button("金麦 ×" + s.stock[1]);
                Check(baker.affinity == affection + 4 && s.stock[1] == wheat, "同一天不能重复赠礼");

                // 延迟返回的请求即使在取消后完成，也不应生成任务或记忆。
                f.delay = true;
                f.EditValue("talk", "风吹过麦田。");
                f.Key("return");
                Check(f.Inspect<bool>("pending") && f.late != null, "回车发起异步对话");
                f.Button("取消等待");
                f.late(Order(), null);
                Check(!f.Inspect<bool>("pending") && baker.job == null && baker.chat.Count == 0, "取消后迟到的回应失效");
                Check(f.Inspect<string>("draftLine") == "风吹过麦田。", "取消后保留未发送的文本");

                f.delay = false;
                var refused = Order();
                refused.warmth = -1;
                refused.reply = "给我带来金麦吧。";
                f.next = refused;
                f.EditValue("talk", "你看起来不太高兴。");
                f.Button("发送");
                Check(baker.job == null && f.Inspect<string>("response") != refused.reply, "未通过校验的订单不能留下假请求");
                int prior = baker.affinity;
                f.next = Order();
                f.EditValue("talk", "听说你最近有了新点子。");
                f.Button("发送");
                var job = baker.job;
                Check(f.context.Contains("收获金麦") && f.context.Contains("照料蜜薯"),
                    "模型上下文包含真实目击记录");
                Check(job != null && job.generated && job.title == "晨雾麦卷" && job.recipient == 0,
                    "没有指定话题词时也能接到模型委托");
                Check(baker.affinity == prior + 2 && baker.recollection.Contains("新点子"), "应用模型好感与记忆");
                Check(!job.accepted && s.stock[1] == wheat, "发起委托不扣货");
                f.Button("接下委托");
                Check(job.accepted && !job.delivered && s.stock[1] == wheat, "接单和交付分开");
                int money = s.coins;
                prior = baker.affinity;
                f.Button("交付  +" + job.Price + " 金");
                Check(job.delivered && job.due == s.day + 2 && s.tasks == 1, "交付后两天回访");
                Check(s.stock[1] == wheat - 1 && s.coins == money + job.Price && baker.affinity == prior + 6, "交付结算货物、金钱与好感");
                Check(!f.Has("收下回礼") && !f.Has("交付  +" + job.Price + " 金"), "不能重复交付或提前领取");
                f.Button("告别");
                float oldX = f.People[0].x, oldY = f.People[0].y;
                f.Tick();
                Check(f.People[0].Distance(oldX,oldY) > 0, "模型的去向在告别后转化为实际移动");

                f.Sleep();
                Check(s.day == 2 && s.beds[k].age == 1 && !s.beds[k].wet, "浇水后过夜生长一次");
                f.Meet(0);
                Check(baker.job == job && !f.Has("收下回礼"), "第二天仍需等待回礼");
                f.Key("escape");
                f.Sleep();
                Check(s.day == 3 && s.beds[k].age == 1 && s.rain && s.beds[k].wet, "前一天缺水停长，雨天自动浇水");
                f.Key("j");
                f.Button("去找麦冬");
                f.Until(() => f.Page == "Talk", "从手账去找麦冬");
                int before = s.seeds[1];
                f.Button("收下回礼");
                Check(baker.job == null && baker.completed == 1 && s.seeds[1] == before + 3, "回访收到信物和种子");
                Check(!f.Has("收下回礼") && !s.CanOffer(0), "回礼只能领取一次，当天不能继续接单");
                f.Key("escape");
                f.Sleep();
                Check(s.seeds[1] == before + 4 && s.beds[k].Ready, "永久收益与雨天生长均生效");
                Check(s.IsValid(), "完成全流程后数据仍可存档");
                f.Shutdown();
            }

            static Thought Order()
            {
                return new Thought {
                    reply = "第一炉想试着卷进一点海盐。", questTitle = "晨雾麦卷", crop = 1, amount = 1,
                    warmth = 2, memory = "农夫说听过我的新点子", intent = "farm"
                };
            }

            public void Courier()
            {
                var f = new Screen();
                var s = f.State;
                f.Key("m");
                f.Button("离线");
                f.Button("应用设置");
                f.Meet(1);
                f.Button("蜜薯 ×" + s.stock[0]);
                f.Button("问问" + s.Topic(1));
                var job = s.folk[1].job;
                Check(job != null && !job.generated && job.recipient == 2, "离线话题引出跨居民跑腿委托");
                f.Button("接下委托");
                f.Button("告别");
                f.Meet(2);
                Check(!f.Has("交付  +" + job.Price + " 金"), "货物不足不可交付");
                f.Key("escape");
                int k = Array.FindIndex(s.beds, b => b.crop == job.crop && b.Ready);
                f.Field(k);
                f.Until(() => s.stock[job.crop] >= job.amount, "补齐跑腿货物");
                f.Meet(2);
                int prior = s.folk[2].affinity;
                f.Button("交付  +" + job.Price + " 金");
                Check(job.delivered && s.folk[2].affinity == prior + 2 && s.folk[1].job == job, "收件人好感上升，回礼仍找委托人");
                f.Button("告别");
                f.Boat();
                Check(f.Page == "Book", "未收齐信物时，帆船只能查看手账");
                f.Key("escape");

                // 再替面包师和染布匠备料，完全通过游戏输入收齐信物。
                foreach (int i in new[] {0, 2})
                {
                    int c = Island.Likes[i];
                    k = Array.FindIndex(s.beds, b => b.crop == c && b.Ready);
                    int oldStock = s.stock[c];
                    f.Field(k);
                    f.Until(() => s.stock[c] > oldStock, "收获" + Island.Food[c]);
                    f.Meet(i);
                    f.Button(Island.Food[c] + " ×" + s.stock[c]);
                    f.Button("问问" + s.Topic(i));
                    f.Button("接下委托");
                    var local = s.folk[i].job;
                    f.Button("交付  +" + local.Price + " 金");
                    Check(local.delivered && local.recipient == i, Island.Names[i] + "亲手接收委托物品");
                    f.Button("告别");
                }
                f.Sleep();
                f.Sleep();
                for (int i = 0; i < 3; i++)
                {
                    f.Meet(i);
                    f.Button("收下回礼");
                    Check(s.folk[i].completed == 1, "收下" + Island.Keepsakes[i]);
                    f.Button("告别");
                }
                Check(s.tasks == 3 && s.BuyCost(0) == Island.Cost[0]-2 && s.SellPrice(0) == Island.Price[0]+4,
                    "完成三份委托后购买和出售加成同时生效");
                f.Boat();
                f.Until(() => f.Page == "Festival", "前往码头参加潮灯夜");
                Check(f.Player.x >= 442, "走到码头再进入潮灯夜");
                f.Button("继续");
                f.Key("space");
                f.Key("return");
                f.Button("回到农场");
                Check(f.Page == "Shore" && s.day == 3 && s.tasks == 3, "结束潮灯夜可以继续经营农场");
                Check(f.calls == 0 && f.observations == 0 && s.IsValid(), "离线通关不请求模型");
                f.Shutdown();
            }

            public void Settings()
            {
                var f = new Screen();
                var s = f.State;
                f.Key("m");
                f.Button("兼容 API");
                Check(!f.Inspect<BrainSettings>("draft").ambient, "远程服务默认不发送目击事件");
                f.EditValue("model", "test-model");
                f.EditValue("address", "http://example.invalid/v1");
                f.Button("测试连接");
                Check(f.calls == 0 && f.Page == "Options", "非本机明文地址不发请求");
                f.EditValue("address", "https://example.invalid/v1");
                f.EditValue("secret", "TEST_ONLY");
                f.EditValue("address", "https://other.invalid/v1");
                Check(f.Inspect<BrainSettings>("draft").key == "", "切换服务地址清除旧密钥");
                f.EditValue("secret", "TEST_ONLY");
                f.next = new Thought { reply = "早上好！", intent = "idle" };
                f.Button("测试连接");
                Check(f.calls == 1 && f.Inspect<string>("configMessage").Contains("成功"), "兼容服务完成模拟连接测试");
                f.Button("音乐  开");
                f.Button("音效  开");
                f.Button("应用设置");
                var options = f.Inspect<BrainSettings>("brain");
                Check(f.Page == "Shore" && options.mode == 2 && options.model == "test-model" && options.key == "TEST_ONLY", "应用模型配置");
                Check(!s.music && !s.sound && !f.music, "应用声音开关");
                f.Button("去集市");
                f.Until(() => f.Page == "Store", "走到集市");
                int gold = s.coins, seeds = s.seeds[1], wheat = s.stock[1];
                f.Button("买种子   " + s.BuyCost(1) + " 金");
                Check(s.seeds[1] == seeds + 1 && s.selected == 1 && s.coins == gold - s.BuyCost(1), "购买种子并切换选中项");
                f.Button("卖收成   " + s.SellPrice(1) + " 金");
                Check(s.stock[1] == wheat - 1 && s.coins == gold - s.BuyCost(1) + s.SellPrice(1), "出售收成到账");
                f.Button("回到农场");
                f.Meet(0);
                f.EditValue("talk", "今天辛苦了。");
                f.Key("return");
                Check(f.calls == 2 && s.folk[0].chat.Count == 2 && !f.Inspect<bool>("pending"), "服务不可用时自动离线回答");
                f.Shutdown();
            }
        }

        sealed class Screen : Surface
        {
            struct Label
            {
                public string text;
                public float x, y;
            }
            readonly List<Label> labels = new List<Label>();
            readonly Dictionary<string,string> edits = new Dictionary<string,string>();
            public readonly Tide game;
            public Action<Thought,string> late;
            public bool delay, music;
            public Thought next;
            public int calls, observations;
            float boatX, boatY;
            public string context = "";
            bool touchedDisk;
            const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance;

            public Screen() { game = new Tide(this, true); }
            public T Inspect<T>(string field) => (T)typeof(Tide).GetField(field, Hidden).GetValue(game);
            public Island State => Inspect<Island>("s");
            public Walker Player => Inspect<Walker>("me");
            public Walker[] People => Inspect<Walker[]>("npc");
            public string Page => Inspect<object>("page").ToString();

            static int Coordinate(string name, int index) => (int)typeof(Tide)
                .GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { index });
            public static int BedX(int index) => Coordinate("BX", index);
            public static int BedY(int index) => Coordinate("BY", index);
            public void Field(int k)
            {
                if (k < 0 || k >= State.beds.Length) throw new Exception("测试情景缺少所需作物");
                Click(BedX(k)*2, BedY(k)*2);
            }
            public void Boat()
            {
                Draw();
                Click(boatX, boatY);
            }
            public void Tick() => game.Tick(.05f);
            public void Key(string key)
            {
                pressed.Add(key);
                Tick();
                pressed.Clear();
            }
            public void Until(Func<bool> done, string description)
            {
                for (int step = 0; step < 240; step++)
                {
                    if (done()) return;
                    Tick();
                }
                throw new Exception("交互测试超时 · " + description + "，当前页面 " + Page);
            }

            void Draw()
            {
                labels.Clear();
                game.Paint();
            }
            void Click(float x, float y)
            {
                mx = x;
                my = y;
                clicked = true;
                Draw();
                clicked = false;
                mx = my = -100;
            }
            public bool Has(string text)
            {
                Draw();
                return labels.Exists(label => label.text == text);
            }
            public void Button(string text)
            {
                Draw();
                // 覆盖面板在地图之后绘制，优先使用最后一个匹配的文本。
                int i = labels.FindLastIndex(l => l.text == text);
                if (i < 0) throw new Exception("交互测试未找到控件 · " + text + "，当前页面 " + Page);
                Click(labels[i].x, labels[i].y);
            }
            public void EditValue(string id, string value)
            {
                edits.Add(id, value);
                Draw();
                if (edits.ContainsKey(id)) throw new Exception("交互测试未找到输入框 · " + id);
            }
            public void Meet(int i)
            {
                Button(Island.Names[i]);
                Until(() => Page == "Talk" && Inspect<int>("who") == i, "接近" + Island.Names[i]);
            }
            public void Sleep()
            {
                Button("休息");
                Button("睡到第 " + (State.day+1) + " 天");
            }
            public void Shutdown()
            {
                game.Shutdown();
                if (touchedDisk) throw new Exception("交互测试不应读写玩家存档");
            }

            public override string SaveDirectory
            {
                get { touchedDisk = true; throw new InvalidOperationException("测试禁用存档"); }
            }
            public override void Text(string text, float x, float y, float w, float h, int size, uint color,
                int align=0, bool bold=false, bool wrap=false)
            {
                labels.Add(new Label { text=text, x=x+w/2, y=y+h/2 });
            }
            public override string Edit(string id, string value, int x, int y, int w, int h, int maxLength, bool password=false)
            {
                if (!edits.TryGetValue(id, out string replacement)) return value;
                edits.Remove(id);
                return replacement;
            }
            public override void Ask(BrainSettings settings, string info, string player, Action<Thought,string> done)
            {
                if (string.IsNullOrEmpty(player)) { observations++; done(null, "offline"); return; }
                calls++;
                context = info;
                if (delay) { late = done; return; }
                var answer = next;
                next = null;
                done(answer, answer == null ? "offline" : null);
            }
            public override void Fill(float x,float y,float w,float h,uint color,float alpha=1) { }
            public override void Pic(string name,float x,float y,float w,float h,int col=0,int row=0,int cols=1,int rows=1,float alpha=1)
            {
                if (name == "boat") { boatX = x+w/2; boatY = y+h/2; }
            }
            public override void Music(bool on) { music=on; }
            public override void Sound(string name) { }
            public override void Focus(string id) { }
            public override void Cancel() { }
            public override void Quit() { throw new Exception("测试不应退出游戏"); }
        }
    }
}

