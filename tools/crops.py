from PIL import Image,ImageDraw
from pathlib import Path
art=Path(__file__).parent.parent/'Assets/Resources/Art'
def start(w=18,h=18):
    global img,d
    img=Image.new('RGBA',(w,h))
    d=ImageDraw.Draw(img)
def rgb(c):return '#'+c
def p(c,*ps,o=None):d.polygon(ps,fill=rgb(c),outline=rgb(o) if o else None)
def l(c,*ps,w=1):d.line(ps,fill=rgb(c),width=w)
def r(c,x,y,u=None,v=None):d.rectangle((x,y,x if u is None else u,y if v is None else v),fill=rgb(c))
def e(c,x,y,u,v,o=None):d.ellipse((x,y,u,v),fill=rgb(c),outline=rgb(o) if o else None)
def outline(c,source=None):
    if source is None:source=img
    alpha=source.getchannel('A')
    out=Image.new('RGBA',source.size)
    for dx,dy in ((-1,0),(1,0),(0,-1),(0,1)):
        mask=Image.new('L',source.size)
        mask.paste(alpha,(dx,dy))
        out.paste(rgb(c),(0,0,*source.size),mask)
    out.alpha_composite(source)
    return out
ink='382539'; plum='582637'; deep='752f45'; rust='b34839'; rose='e34a4e'; coral='ff8657'; melon='ffcd7a'
gold='ffb733'; glow='ffe46b'; gleam='fff5a2'; bronze='bf6436'; ochre='db792f'; cream='fff1cc'; white='fffdf3'
navy='292845'; indigo='354570'; blue='4c80ae'; ltblue='80cbde'; sky='bef4ec'; teal='209d96'; pt='156078'; watery='72e4b7'
red='e23d3c'; ruby='922542'; orange='ff8050'
green='407537'; grass='6eb13b'; leaf='aadb3a'; light='dfef6b'; jungle='214e3c'
spruce='193f44'; ivy='216158'; emerald='22885d'; moss='4bb462'; celadon='91db6a'
sapphire='373079'; berry='5350bb'; lilac='788afa'; sparkle='bbe7ff'
soil='7a3d2e'; dirt='ad592e'; clay='da8040'; sand='f3ad56'; shadow='592e2c'
def mound():
    p(soil,4,22,6,20,10,19,15,19,19,21,20,23,17,24,7,24,4,23)
    p(dirt,4,21,8,19,13,19,17,20,19,22,10,23,6,22)
    l(clay,5,21,9,19,15,19,17,20)
    r(sand,7,20,9,20)
    l(soil,10,21,12,22,14,21)
    r(clay,8,22,9,22)
    r(clay,14,23,15,23)
    r(sand,17,21)
    r(soil,2,23,3,23)
    r(dirt,3,22)
def bud(k):
    mound()
    if k==0:
        l(jungle,12,21,12,18,8,15,w=2)
        p(grass,6,15,10,15,12,17,12,19,8,18)
        l(leaf,6,15,10,15,11,16)
        p(grass,12,18,15,14,17,14,16,17,13,18)
        l(light,13,16,15,14,17,14)
    if k==1:
        p(green,12,21,8,14,12,18,14,12,15,17,17,16,14,20)
        l(leaf,10,17,12,20)
        l(light,14,13,13,18)
    if k==2:
        l(spruce,12,21,12,18,14,15,w=2)
        p(emerald,11,19,8,19,6,16,10,16)
        l(celadon,6,16,9,16,11,18)
        p(moss,12,16,13,13,17,13,16,15)
        l(celadon,12,16,13,14,16,13)
def vine(x,y,dx,dy,shade=False):
    a=x+dx; b=y+dy
    t=1 if dx>0 else -1
    m=(x+a)//2;n=(y+b)//2
    dark,body,lit,hi=(jungle,green,grass,leaf) if shade else (green,grass,leaf,light)
    p(dark,x,y,x+t,y-3,m,y-4,a,b,a-t,y-1,m,y+1,x,y)
    p(body,x,y-1,x+2*t,y-4,a,b,a-2*t,y,m,y)
    p(lit,x+t,y-2,m,y-4,a,b,a-2*t,n)
    l(dark,x,y,m,n)
    r(hi,m,y-4,m+1,y-4)
def potato(k):
    mound()
    if k==1:
        l(jungle,12,21,11,15,12,12,w=2)
        vine(12,14,6,-5)
        vine(11,17,-6,-5)
        r(leaf,11,15)
        return
    l(jungle,12,22,11,13,14,8,w=2)
    l(green,12,20,11,12)
    if k==3:
        vine(12,9,-7,-6)
        vine(11,9,7,-6)
        vine(8,13,-6,-5,True)
        vine(14,13,7,-5,True)
        # partially unearthed tubers
        p(deep,12,22,14,17,18,15,20,15,21,18,19,22,17,23,o=plum)
        p(rose,14,21,16,17,19,16,20,17,19,20,16,21)
        l(coral,15,20,17,17,19,17)
        r(melon,17,17)
        p(deep,4,23,4,20,8,16,13,15,15,17,14,21,11,23,o=plum)
        p(rose,5,22,6,20,9,17,13,16,14,18,12,21,9,22)
        p(coral,6,21,9,17,12,17,10,19,8,20)
        r(melon,8,19,9,19)
        r(rust,11,20,12,20)
        r(coral,8,22,9,22)
        r(clay,6,23,7,23)
        r(sand,14,23)
        vine(11,15,-8,-2)
        vine(12,15,7,-3)
        vine(11,11,5,-4)
        l(jungle,8,15,10,16,13,13)
    else:
        vine(12,11,6,-5)
        vine(12,12,-7,-5)
        vine(11,17,8,-4,True)
        vine(11,17,-7,-4)
        vine(13,16,6,-6)
        r(leaf,11,18,12,19)
        r(coral,9,21,11,21)
def blade(x,y,dx,dy,ripe):
    shade,body,lit,hi=(bronze,'dc9235','eecc36','ffe56c') if ripe else (green,'71a634','a3d639','dcec70')
    t=-1 if dx<0 else 1
    m=x+dx//2;n=y+dy//2
    p(shade,x-1,y,m-t,n,x+dx,y+dy,m+t*2,n,x+2,y)
    l(body,x,y,m+t,n,x+dx,y+dy,w=2)
    l(lit,x+t,y-1,m+t,n,x+dx,y+dy)
    l(hi,m,n-1,x+dx,y+dy)
def grain(x,y,tilt,ripe=True):
    dark,body,lit,hi=(bronze,gold,glow,gleam) if ripe else (green,grass,leaf,light)
    a=x+tilt
    l(dark,x,y+7,a,y-1,w=2)
    r(lit,a,y-1,a,y+1)
    r(hi,a,y-1)
    for j in range(3):
        m=a if j==0 else x
        n=y+2*j
        p(dark,m-2,n,m,n+2,m+2,n,m+2,n+2,m,n+4,m-2,n+2)
        r(body,m-2,n,m-1,n+1)
        r(lit,m+1,n,m+2,n+1)
        r(dark,m-2,n-1)
        r(lit,m-2,n)
        r(hi,m+1,n)
        r(body,m,n+2)
def wheat(k):
    mound()
    if k==1:
        for x,t,d in [(10,-4,-7),(12,5,-6),(10,1,-10),(14,0,-8)]:blade(x,21,t,d,False)
        return
    rip=k==3
    for x,t,d in [(7,-4,-10),(12,6,-12),(11,-1,-13),(16,4,-10),(14,-5,-12)]:blade(x,21,t,d,rip)
    if rip:
        for x,y,t in [(6,6,-1),(12,3,0),(18,5,1),(13,13,0)]:
            l(bronze,12 if t else x,21,x,y+6,w=2)
            l(gold,12 if t else x,21,x,y+6)
            grain(x,y,t)
        for x,t,d in [(7,-5,-6),(16,5,-7)]:blade(x,21,t,d,True)
        l(glow,9,21,8,17,5,14)
        l(bronze,12,22,10,16,10,10)
        l(gleam,15,20,16,17,19,14)
        r(gleam,11,16)
    else:
        grain(8,8,-1,False)
        grain(14,6,0,False)
        for x,t,d in [(7,-4,-5),(15,5,-7),(13,2,-5),(9,-3,-6)]:blade(x,21,t,d,False)
def cluster(x,y):
    p(ivy,x-5,y+2,x-4,y-2,x-2,y-3,x+1,y-3,x+4,y-1,x+5,y+3,x+3,y+4,x-2,y+4)
    p(emerald,x-5,y+2,x-4,y-2,x-2,y-3,x+2,y-3,x+4,y,x+1,y,x+3,y+2,x-2,y)
    p(moss,x-5,y+1,x-4,y-2,x-2,y-3,x+1,y-3,x+3,y-1,x,y-2,x-2,y,x-1,y+1)
    l(celadon,x-4,y-1,x-2,y-3,x,y-3)
    r(moss,x+3,y+1,x+4,y+1)
    r(emerald,x-2,y+2,x-1,y+2)
def fruit(x,y,small=False):
    if small:
        r(sapphire,x,y,x+2,y+2)
        r(lilac,x,y,x+1,y+1)
        r(sparkle,x,y)
        return
    e(navy,x,y,x+5,y+5)
    e(sapphire,x,y,x+4,y+4)
    e(berry,x,y,x+3,y+3)
    r(lilac,x+1,y+1,x+2,y+2)
    r(sparkle,x+1,y+1)
    r(navy,x+3,y+3)
def bush(k):
    mound()
    l(shadow,12,20,11,15,14,11,w=2)
    if k==1:
        cluster(10,14)
        p(emerald,12,17,15,13,18,13,17,16)
        l(celadon,14,15,15,13,18,13)
        r(moss,11,15)
        return
    p(spruce,3,16,5,12,10,8,16,8,20,15,18,21,7,21)
    if k==2:
        for pos in [(12,11),(8,15),(16,14),(12,16)]:cluster(*pos)
        r(cream,11,12,12,13)
        r(cream,7,15)
        r(cream,16,14)
        r(sky,14,18)
        return
    for pos in [(11,7),(15,9),(7,11),(16,14),(8,17),(14,17)]:cluster(*pos)
    for pos in [(8,6),(15,8),(5,12),(10,11),(12,16)]:fruit(*pos)
    fruit(16,14,True)
    fruit(8,18,True)
    fruit(14,6,True)
    l(moss,12,16,12,14,15,13)
    r(celadon,13,14)
    r(celadon,5,12,6,12)
    r(celadon,10,4,11,4)
    l(moss,5,19,4,17,7,18)
def crops():
    board=Image.new('RGBA',(96,78),'#a35532')
    for i,fun in enumerate([potato,wheat,bush]):
        sheet=Image.new('RGBA',(96,26))
        for k in range(4):
            start(24,26)
            if k==0:bud(i)
            else:fun(k)
            crop=outline([shadow,shadow,spruce][i])
            sheet.alpha_composite(crop,(k*24,0))
        sheet.save(art/f'crop{i}.png')
        board.alpha_composite(sheet,(0,i*26))
    board.resize((864,702),Image.Resampling.NEAREST).save(Path(__file__).parent/'crops.png')
crops()

def item0():
    p(deep,1,16,2,12,5,8,10,5,14,6,15,9,13,12,8,14,5,14)
    p(rose,2,14,3,11,7,7,12,6,14,7,14,9,10,12,6,13)
    p(coral,3,13,4,10,8,7,11,7,8,10,6,10)
    r(melon,5,10,6,10)
    r(cream,7,9)
    r(deep,10,10,11,10)
    r(deep,7,12,8,12)
    l(jungle,12,7,12,5,14,4)
    p(green,12,6,9,5,8,1,11,2,12,4)
    l(leaf,8,1,10,2,11,4)
    p(green,13,5,14,3,16,2,16,5,14,6)
    l(leaf,13,5,14,3,16,3)
def item1():
    l(bronze,8,15,3,4,w=2)
    l(bronze,8,14,14,5,w=2)
    l(gold,8,13,8,3)
    for x,y,t in [(4,5,-1),(13,5,1),(8,2,0)]:
        grain(x,y,t)
    l(bronze,9,12,6,16,w=2)
    l(gold,6,16,9,11)
    l(bronze,6,9,5,4)
    l(bronze,11,9,12,4)
    r(gleam,9,4,10,4)
    l(bronze,7,13,11,16,w=2)
    l(glow,9,14,11,16)
    p(ruby,5,12,11,11,12,13,6,14)
    l(coral,6,12,11,11)
    r(orange,7,13)
def bigberry(x,y):
    e(sapphire,x,y,x+8,y+8,o=navy)
    e(berry,x+1,y+1,x+6,y+6)
    e(lilac,x+1,y+1,x+4,y+4)
    r(sparkle,x+2,y+2,x+3,y+2)
    r(white,x+2,y+3)
    r(sapphire,x+5,y+4,x+5,y+6)
    r(sapphire,x+4,y+5,x+6,y+5)
    r(navy,x+5,y+5)
def item2():
    p(ivy,10,7,6,6,3,2,7,2,10,4,12,2,16,1,15,5,11,6)
    l(grass,4,2,7,3,9,5)
    l(celadon,4,2,7,2)
    l(grass,11,5,13,3,15,3)
    l(celadon,12,3,15,1)
    bigberry(8,5)
    bigberry(1,6)
    bigberry(6,8)
def can():
    # back handle
    l(pt,12,6,13,4,15,4,16,6,16,9,14,11,13,11,w=2)
    l(watery,13,5,14,4,15,4,16,6)
    # top 
    l(pt,6,7,6,4,8,2,10,2,12,4,12,7,w=2)
    l(ltblue,6,6,6,4,8,2,10,2)
    # spout
    p(pt,1,8,3,6,8,11,7,14,5,13)
    l(teal,2,7,7,11,w=2)
    l(watery,3,7,6,10)
    l(bronze,1,7,3,5,w=2)
    l(glow,1,6,3,4)
    r(gleam,1,5)
    r(ltblue,2,11)
    r(blue,2,12)
    # can
    p(pt,6,7,13,7,14,9,14,14,13,15,7,15,6,14)
    r(teal,7,8,12,14)
    r(watery,7,8,8,13)
    r(sky,7,9,7,11)
    r(blue,6,7,13,7)
    r(ltblue,6,7,11,7)
    r(cream,7,7,9,7)
    l(sky,11,10,10,12,11,13,12,12,11,10)
def coin():
    e(bronze,2,2,15,15)
    e(ochre,2,2,15,14)
    e(glow,2,2,15,13)
    e(gold,4,3,14,13)
    e(bronze,4,4,13,12)
    e(gold,5,5,13,12)
    p(bronze,9,5,12,9,9,12,6,9)
    p(glow,8,5,11,8,8,11,6,8)
    l(gleam,6,8,8,5,9,7)
    r(ochre,8,8,9,9)
    r(white,5,3,8,3)
    r(white,3,5,4,5)
    r(glow,11,13,12,13)
def book():
    p(deep,2,3,3,2,14,2,15,3,15,15,3,15,2,14)
    r(cream,4,12,14,14)
    r(melon,5,13,12,13)
    r(white,5,14,13,14)
    r(ruby,10,13,11,16)
    p(rust,2,3,3,2,14,2,15,3,15,12,3,12,2,13)
    r(bronze,4,3,14,11)
    r(coral,3,2,13,2)
    r(ochre,4,3,12,10)
    r(deep,5,3,5,11)
    r(melon,3,3,3,10)
    r(gold,13,3,14,4)
    r(gold,13,10,14,11)
    r(cream,7,5,12,8)
    r(bronze,8,6,11,6)
    r(bronze,9,7,10,7)
    r(deep,13,6,15,8)
    r(gold,14,7)
def sun():
    for x,y in [(8,1),(8,15),(1,8),(15,8),(3,3),(3,13),(13,3),(13,13)]:
        r(ochre,x,y,x+1,y+1);r(glow,x,y)
    e(ochre,4,4,13,13)
    e(gold,4,4,12,12)
    e(glow,5,5,10,10)
    r(gleam,6,6,8,7)
    r(white,6,7)
def cloud():
    e(blue,1,6,8,11)
    e(blue,5,3,13,11)
    e(blue,11,6,16,11)
    r(blue,4,8,14,11)
    e(ltblue,1,6,7,10)
    e(ltblue,5,3,12,10)
    e(ltblue,10,6,15,10)
    r(ltblue,4,7,13,10)
    p(sky,2,8,3,6,5,6,7,3,11,3,12,6,9,6,7,9,5,8)
    l(white,3,7,5,7,8,4,10,4)
def rain():
    cloud()
    for x in [4,9,14]:
        l(blue,x,13,x-1,15,w=2)
        l(ltblue,x,13,x-1,14)
def moon():
    p(ochre,8,2,6,4,6,8,9,11,12,12,16,10,15,13,12,15,10,16,6,16,3,14,1,11,1,7,3,4,6,2)
    p(gold,7,2,5,5,5,9,8,12,12,13,15,11,13,14,10,15,6,15,3,13,1,9,2,6,5,3)
    p(glow,6,3,4,6,4,10,7,13,4,12,2,9,3,5)
    l(gleam,3,6,4,4,6,3)
    l(gold,10,5,14,5)
    l(glow,12,3,12,7)
    r(white,12,5)
def bell():
    e(bronze,6,11,11,16)
    r(gold,7,14,9,15)
    e(ochre,7,1,10,5)
    r(gleam,8,1,9,1)
    r(deep,8,2,9,3)
    p(bronze,2,13,4,10,4,7,6,4,11,4,13,7,13,10,15,13)
    p(ochre,3,12,5,10,5,7,6,5,10,4,12,7,12,10,14,12)
    p(gold,4,12,5,9,5,6,7,4,10,4,11,7,11,10,13,12)
    l(glow,5,11,6,6,8,5)
    r(gleam,6,6,7,7)
    l(bronze,4,10,13,10)
    l(glow,4,11,13,11)
    r(glow,3,12,10,12)
    r(gleam,4,12,6,12)
    r(cream,7,6)
def gear():
    rim='596078'; mid='8fa6b6'; face='cdd8d8'
    for x,y in [(7,1),(7,13),(1,7),(13,7),(3,3),(12,3),(3,12),(12,12)]:
        small=int(x in (3,12))
        r(rim,x,y,x+3-small,y+3-small)
        r(mid,x,y,x+3-small,y+2-small)
        r(face,x,y,x+2-small,y)
    e(rim,3,3,14,14)
    e(mid,4,4,13,13)
    l(face,4,8,6,5,10,4,12,5)
    e(rim,5,5,12,12)
    e(face,6,6,12,12)
    d.ellipse((6,6,11,11),fill=(0,0,0,0))
def heart():
    p(ruby,1,6,3,3,6,3,8,5,9,5,11,3,14,3,16,6,16,9,9,15,8,15,1,9)
    p(red,1,6,3,3,6,3,8,5,9,5,11,3,14,3,15,6,15,8,9,13,7,13,2,9)
    p('ff5b50',2,6,4,4,6,4,8,6,10,6,12,4,14,5,13,8,8,12,4,9)
    l('ffaf8a',3,7,4,5,6,5)
    r(white,4,5,5,5)
    r(cream,3,6,3,7)
    r('ffa258',12,5)
def icons():
    board=Image.new('RGBA',(120,40),'#f5d399')
    for i,fun in enumerate([item0,item1,item2,can,coin,book,sun,rain,moon,bell,gear,heart]):
        start();fun()
        tex=outline(ink)
        tex.save(art/f'{fun.__name__}.png')
        board.alpha_composite(tex,((i%6)*20+1,(i//6)*20+1))
    board.resize((1080,360),Image.Resampling.NEAREST).save(Path(__file__).parent/'icons.png')
icons()
