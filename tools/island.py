from PIL import Image,ImageDraw
from pathlib import Path
from math import *
from random import Random
r=Random(81)
a=Path('Assets/Resources/Art')
W,H=576,324
im=Image.new('RGB',(W,H),'#49bace')
d=ImageDraw.Draw(im,'RGBA')
def dot(x,y,c):d.point((x,y),c)
def box(x,y,w,h,c):d.rectangle((x,y,x+w-1,y+h-1),c)
def oval(x,y,w,h,c):d.ellipse((x-w,y-h,x+w,y+h),c)
def line(p,c,w=1):d.line(p,c,w)
def place(n,x,y):
 p=a/(n+'.png')
 if not p.exists():return
 f=Image.open(p).convert("RGBA");im.paste(f,(x,y),f)
def coast(x,y):
 top=48+sin(x/28)*6+cos(x/12)*2+sin(x/4)*1.3
 edge=468+sin(y/18)*8+cos(y/6)*3-max(0,y-248)*0.63
 return min(y-top,edge-x)-max(0,55-abs(edge-x)-abs(y-top))*.41
grass=['#a8d461','#a1d15d','#acd864','#abd866','#add967']
for y in range(H):
 for x in range(W):
  e=coast(x,y)
  s=sin(x/14+y/14)+cos(x/7-y/23)+cos(x/16-y/6)+.5*sin(y/2.6+x/3)+.4*cos(y/4.5-x/8)
  c=grass[4 if s>2 else 1 if s<-2.4 else 0 if s<-1.5 else 2 if s>0 else 3]
  if e<0:
   fo=e+1.6*sin(x/6+y/4)+.5*sin(x/2+y/1.5)
   c='#719f50' if e>-2 else '#bd8051' if e>-4 else '#e4a95c' if e>-6 else '#ffe39b' if e>-10 else '#f7cd80' if e>-13 else '#fff8d2' if fo>-15 else '#b5efde' if fo>-18 else '#7ae1d2' if fo>-22 else '#5fd4cf' if fo>-28 else '#55c8d1' if fo>-34 else '#45b9cb' if fo>-49 else '#37a8c6'
  dot(x,y,c)
for _ in range(6000):
 x=r.randrange(W);y=r.randrange(H);e=coast(x,y)
 if e<-20:
  c=r.choice(['#99fffa55','#e0ffff77','#1577ba30'])
  box(x,y,r.randrange(2,10),1,c)
  if r.random()<.2:box(x+6,y-1,4,1,c)
 elif -12<e<-6:box(x,y,r.randrange(1,4),1,r.choice(['#dba869','#fff3b7']))
 elif e>=0:
  if r.random()<.2:
   c=r.choice(['#73b154','#87c14f','#e3ef7d','#cce76b'])
   line([x-2,y-2,x,y,x+2,y-3],c);line([x,y-2,x,y],c)
  else:box(x,y,r.randrange(1,4),1,r.choice(['#99cd52','#c9e76c','#bde26d']))
# worn footpaths
paths=[[(93,99),(93,127),(168,128),(269,123),(387,128),(408,125),(399,107)],[(270,80),(270,124)],[(165,123),(159,183),(160,253),(237,254),(287,258),(391,255),(403,206),(398,123)],[(90,218),(88,256),(162,253)],[(395,205),(471,204)],[(269,261),(269,324)],[(270,20),(270,76)]]
def dist(x,y):
 best=10000
 for p in paths:
  for (x1,y1),(x2,y2) in zip(p,p[1:]):
   if x<min(x1,x2)-18 or x>max(x1,x2)+18 or y<min(y1,y2)-18 or y>max(y1,y2)+18:continue
   u=x2-x1;v=y2-y1;t=max(0,min(1,((x-x1)*u+(y-y1)*v)/(u*u+v*v)))
   best=min(best,(x-x1-u*t)**2+(y-y1-v*t)**2)
 return sqrt(best)
for x in range(67,470):
 for y in range(77,H):
  L=dist(x,y)
  if L>18 or (x>=452 and y<190):continue
  L+=1.2*sin(x/7+y/6)+sin(x/3-y/3)*.65+r.uniform(-.6,.6)
  if L<11:
   c='#f8cf82' if L<6 else '#f3c77a' if L<8.7 else '#ebbd6e' if L<9.5 else '#d3b86a' if L<10.4 else '#bfcd68'
   dot(x,y,c)
  elif L<14 and r.random()<.06:box(x,y,2,1,'#e7c86d')
for _ in range(1900):
 x=r.randrange(75,455);y=r.randrange(86,H)
 if dist(x,y)<9:
  box(x,y,r.randrange(1,5),1,r.choice(['#eab368','#ffe19a','#fff2ae']))
  if r.random()<.13:
   oval(x,y,2,1,'#d39259');box(x-1,y-1,3,1,'#ffe091')
# farm soil and rim
def board(x,y,w,h):
 box(x,y,w,h,'#663f39');box(x+1,y+1,w-2,h-2,'#b7663e');box(x+1,y+1,w-2,2,'#ffcb71');box(x+1,y+3,w-2,max(1,h-5),'#d98a50')
def post(x,y):
 oval(x+2,y,6,2,'#507d4f66');board(x-3,y-13,7,15);box(x-2,y-10,2,8,'#efab65');box(x-3,y-12,7,1,'#ffde87');dot(x,y-8,'#784639')
def fence(x,y,n):
 for i in range(n):
  board(x+i*18,y-9,19,6)
 for i in range(n+1):post(x+i*18,y)
def field():
 x,y=184,151
 d.rounded_rectangle((x-5,y-5,x+196,y+88),6,'#82a04c')
 d.rounded_rectangle((x-4,y-4,x+195,y+87),5,'#e9b86a','#a4613d',1)
 d.rounded_rectangle((x-2,y-2,x+193,y+85),4,'#88442e')
 for j in range(4):
  for i in range(8):
   X=x+24*i;Y=y+21*j
   d.rounded_rectangle((X,Y,X+23,Y+20),3,'#9b5031')
   d.rounded_rectangle((X,Y,X+22,Y+18),3,'#c47243')
   d.rounded_rectangle((X+1,Y+1,X+22,Y+17),3,r.choice(['#da8650','#db8952','#dc8a52']))
   box(X+3,Y,17,1,'#f9ad61')
   for k in range(15):
    u=X+r.randrange(2,20);v=Y+r.randrange(2,17)
    box(u,v,r.randrange(1,4),1,r.choice(['#bd693d','#e59956','#f3ab60']))
    if r.random()<.15:box(u,v-1,2,1,'#964e31')
field()
# dock
oval(497,219,57,9,'#16718f77')
board(444,199,103,23)
for i in range(12):
 x=442+i*9;y=190+r.randint(-1,1)
 board(x,y,10,29)
 for j in [3,24]:dot(x+4,y+j,'#864a34')
 box(x+3,y+7,1,13,'#ecaa63');box(x+7,y+13,1,8,'#b86340')
for x in [447,472,510,546]:
 for y in [193,220]:
  post(x,y+3);box(x-3,y-5,7,2,'#ffe69c');box(x-3,y-3,7,1,'#a06748')
def daisies(x,y,n):
 for _ in range(n):
  u=x+r.randrange(-13,14);v=y+r.randrange(-6,7)
  c=r.choice(['#fff9c0','#ffae4d','#ff8a64','#fffdee','#fffdee','#f7cb39'])
  line([u-2,v-2,u,v,u+2,v-3],'#589849');line([u,v,u,v-5],'#62a450')
  box(u-1,v-5,3,1,c);box(u,v-6,1,3,c);dot(u,v-5,'#f2973b')
def tree(x,y,t):
 w,h=[(54,66),(49,60),(38,56)][t]
 oval(x+3,y-2,w//2-2,7,'#38774c6a');oval(x,y-2,w//3,4,'#31584c65')
 place('tree'+str(t),x-w//2,y-h)
def bush(x,y):
 oval(x+1,y-1,12,3,'#377b484f');place('bush',x-12,y-17)
def house(n,x,y,w,h):
 oval(x+w//2+2,y+h-3,w//2+4,8,'#4e733f66');oval(x+w//2,y+h-3,w//2,5,'#5d55344a')
 place(n,x,y)
for x in range(-4,445,18):
 if x<242 or x>292:tree(x,r.randint(45,69),r.choice([2,0,2]))
for x,y,t in [(32,90,0),(63,81,1),(181,82,0),(212,78,2),(324,80,0),(346,72,1),(13,134,1),(27,174,0),(51,187,1),(8,217,2),(27,248,0),(14,289,1),(63,302,0),(124,301,1),(145,319,2),(412,301,0),(437,260,1),(449,164,1)]:
 tree(x,y,t)
for x,y in [(47,114),(36,127),(160,98),(179,109),(201,93),(220,90),(314,84),(350,105),(363,103),(451,117),(34,192),(54,162),(126,174),(138,189),(24,246),(39,251),(59,260),(123,274),(421,164),(435,171),(437,239),(393,287),(407,278),(382,297),(106,283),(145,288),(219,306)]:
 bush(x,y)
for x,y,n in [(46,132,11),(153,111,12),(228,97,8),(360,110,15),(468,131,5),(132,170,9),(92,156,15),(27,262,9),(115,275,14),(337,282,11),(417,177,9),(431,247,11),(164,283,8),(46,170,6),(211,282,11),(303,90,6),(183,93,13),(207,114,6),(457,179,6),(384,302,11)]:
 daisies(x,y,n)
for x,y in [(28,150),(189,91),(341,101),(463,161),(193,295),(373,94),(416,240),(413,172),(58,269),(32,245),(359,295)]:
 place('rock',x-11,y-14)
fence(164,78,4);fence(314,79,3);fence(38,161,5);fence(170,278,4);fence(303,277,5)
fence(182,148,3);fence(322,148,3);fence(181,242,3);fence(322,242,3)
house('bakery',59,32,102,83);house('market',237,38,72,55);house('beacon',371,13,86,104);house('dye',50,165,96,77)
def lantern(x,y):
 oval(x+2,y,7,2,'#485c4466')
 board(x-2,y-24,5,25);box(x-3,y-5,7,6,'#68453d');box(x-2,y-4,5,4,'#996247')
 box(x-5,y-31,11,11,'#543b3d');box(x-4,y-30,9,8,'#ff9b37');box(x-3,y-30,7,7,'#ffe265')
 box(x-2,y-30,4,6,'#fff6b8');line([x,y-30,x,y-22],'#ad693e')
 d.polygon([(x-7,y-31),(x-2,y-36),(x+2,y-36),(x+7,y-31)],'#414353');box(x-4,y-33,6,1,'#55958a');box(x-1,y-38,3,3,'#664449')
for p in [(177,115),(380,117),(144,246),(431,192),(288,282)]:lantern(*p)
# village pennants
for a0,b0 in [(176,239),(305,366)]:
 for x in [a0,b0]:board(x-1,56,4,29)
 def cord(x):return int(57+sin(pi*(x-a0)/(b0-a0))*9)
 for x in range(a0,b0):dot(x,cord(x),'#694839')
 for i,x in enumerate(range(a0+5,b0-3,10)):
  y=cord(x)
  d.polygon([(x-3,cord(x-3)),(x+3,cord(x+3)),(x,y+7)],['#ff7146','#fff2b0','#50c4b8','#ffa737'][i%4])
for i in range(14):tree(i*31-3,337+r.randint(-10,22),r.choice([0,2,1]))
im.save(a/'island.png')
preview=im.copy()
for i,(x,y) in enumerate([(277,140),(126,130),(413,145),(132,229)]):
 if (a/f'actor{i}.png').exists():
  f=Image.open(a/f'actor{i}.png').crop((0,0,24,32));preview.paste(f,(x-12,y-32),f)
preview.resize((1152,648),Image.Resampling.NEAREST).save('tools/island.png')

