# Original pixel tiles for Brinebell / nature
from PIL import Image,ImageDraw,ImageFilter,ImageChops
from pathlib import Path
import math,random
art=Path(__file__).resolve().parents[1]/"Assets/Resources/Art"
previews=[]
def start(w,h,seed):
    global im,d
    random.seed(seed)
    im=Image.new("RGBA",(w,h))
    d=ImageDraw.Draw(im)
def end(name,x,y):
    im.save(art/(name+".png"))
    previews.append((im.copy(),x,y))
    p=Image.new("RGB",(208,98),'#abd765')
    bg=ImageDraw.Draw(p)
    bg.rectangle((156,0,208,97),'#4dbac5')
    for img,x,y in previews:
        if x<156:bg.ellipse((x+img.width//4,y+img.height-5,x+img.width*4//5,y+img.height+1),'#79aa57')
        p.paste(img,(x,y),img)
    p.resize((208*6,98*6),Image.Resampling.NEAREST).save('tools/nature.png')
def c(color):
    if not color: return None
    if isinstance(color,str): return '#'+color
    return color
def R(x,y,r,b,color,o=None):
    if r>=x and b>=y:d.rectangle((x,y,r,b),c(color),c(o))
def L(points,color,w=1):
    d.line(points,c(color),width=w)
def P(points,color,o=None):
    d.polygon(points,c(color),c(o))
def E(x,y,r,b,color,o=None):
    d.ellipse((x,y,r,b),c(color),c(o))
def X(x,y,col):
    d.point((x,y),c(col))
def H(x,y,r,col):
    R(x,y,r,y,col)
def V(x,y,b,col):
    R(x,y,x,b,col)
rand=random.randint
pick=random.choice
D='493043';SO='613649';W='854237';M='ad5c38';T='d77b40';J='efab5c';Z='ffd885';K='fff0b0';I='fffae1'
G=['2c584b','407451','539349','86b937','b3d943','e5e95b']
B=['2f3449','384866','426285','5886a0','7ad0cc','cff3d4']
NE=['524253','836360','bb846a','e7ac82','ffc884','ffdd9e','fff2c9']
RO=['772e3d','a4353a','d74437','ef6136','ff8542','ffa75a','ffca74']
AZ=['303e58','2c5e70','278289','38a0a0','54babc','7bdcce','b6f5d6']
PU=['523252','684072','7a518e','9565ac','ac80bc','c19ccd','edcadd']
LE=['273e42','285544','336b43','448542','689f3d','90bb38','bbd73f','deeb5d','f7f78b']
OR=['253e49','235452','266c53','2f8951','4ca749','7cbd40','a9d943','d8ef58','f0f896']
PI=['263b46','254d4d','246156','287865','32956a','5cb563','92cf67','bce074','deea86']
def trunk(x,y,scale=1):
    def pts(*arr):return [(x+round(u*scale),y+round(v*scale)) for u,v in arr]
    P(pts((-14,-24),(-8,-22),(-4,-17),(-6,-28),(5,-28),(5,-17),(12,-23),(13,-20),(5,-12),(5,-7),(7,-4),(11,-2),(10,-1),(5,-1),(4,-2),(4,0),(1,0),(-2,-2),(-6,0),(-9,0),(-8,-3),(-11,-2),(-13,-3),(-8,-6),(-6,-12),(-10,-19),(-14,-21)),SO,D)
    P(pts((-12,-21),(-5,-16),(-3,-13),(-4,-21),(2,-21),(3,-6),(1,-3),(0,-5),(-1,-3),(-4,-4),(-7,-3),(-6,-7),(-5,-13)),W)
    P(pts((-6,-6),(-5,-12),(-3,-10),(-1,-13),(-2,-7),(-3,-5),(-5,-4),(-7,-3)),M)
    L(pts((-9,-4),(-6,-6),(-5,-8),(-5,-11)),T)
    L(pts((-6,-3),(-4,-6),(-3,-8)),T)
    L(pts((0,-8),(1,-4),(3,-2)),M)
    L(pts((3,-12),(4,-6),(7,-3),(9,-2)),W)
    L(pts((-2,-14),(-1,-10),(-2,-6)),SO)
    L(pts((-6,-1),(-4,-3),(-2,-4)),W)
    X(x-5,y-7,J)
def clump(x,y,w,h,top=6,C=LE,sub=0):
    # Each bough has a bright cap, ribbed transition, scalloped lower fringe
    m=Image.new('L',im.size,0)
    md=ImageDraw.Draw(m)
    md.ellipse((x-w+2,y-h+1,x+w-2,y+h-1),255)
    for i in range(13):
        a=(i+random.uniform(-.18,.18))*math.pi*2/13
        ox=round(x+math.cos(a)*(w-3));oy=round(y+math.sin(a)*(h-2))
        rw=rand(2,4);rh=rand(1,3)
        md.ellipse((ox-rw,oy-rh,ox+rw,oy+rh),255)
    # paint in bands
    region=m.getbbox()
    xa=max(0,region[0]-1);xb=min(im.width,region[2]+1)
    ya=max(0,region[1]-1);yb=min(im.height,region[3]+1)
    fringe=m.filter(ImageFilter.MaxFilter(3))
    for j in range(ya,yb):
        for i in range(xa,xb):
            u,v=(i-x)/w,(j-y)/h
            if m.getpixel((i,j)):
                offset=.13*math.cos(i*1.1+y)+.12*math.sin(i*1.6)+.08*math.sin(i*2.+j*.3)
                shadow=v+u*.36+u*u*.62+offset
                shade=(0 if shadow<-.59 else 1 if shadow<-.06 else 2 if shadow<.52 else 3 if shadow<.99 else 4)
                X(i,j,C[max(1,top-shade)])
            elif fringe.getpixel((i,j)):
                if v>=-.05:X(i,j,C[max(0,top-5)])
    # leafy clefts
    for i in range(w*2):
        xx=x+rand(-w,w);yy=y+rand(-h,h)
        u,v=(xx-x)/w,(yy-y)/h
        if not(0<=xx<im.width and 0<=yy<im.height and m.getpixel((xx,yy))):continue
        shadow=v+u*.36+u*u*.62
        index=top-int(0 if shadow<-.59 else 1 if shadow<-.06 else 2 if shadow<.52 else 3 if shadow<.99 else 4)
        dr=pick((1,-1))
        color=C[min(8,max(1,index+pick((-1,1,1))))]
        L([(xx,yy),(xx+dr,yy),(xx+dr*2,yy-1)],color)
        if rand(0,3)==0:X(xx,yy-1,color)
    for _ in range(w//3):
        xx=x+rand(-w+1,w-1);yy=y+round((.89-((xx-x)/w)**2*.38)*h)+rand(-2,1)
        clr=C[max(1,top-3)]
        H(xx-1,yy,xx+1,clr);X(xx,yy+1,clr)
        if rand(0,1):X(xx-1,yy,C[max(1,top-2)])
def trim(col):
    # fill single-pixel gaps in the silhouettes
    for xx in range(1,im.width-1):
        for yy in range(1,im.height-1):
            if im.getpixel((xx,yy))[3]:continue
            if sum(bool(im.getpixel((xx+i,yy+j))[3]) for i,j in [(-1,0),(1,0),(0,1),(0,-1)])>=3:X(xx,yy,col)
    # contiguous external pixel contour
    a=im.getchannel("A")
    fringe=ImageChops.subtract(a.filter(ImageFilter.MaxFilter(3)),a)
    for y in range(im.height):
        for x in range(im.width):
            if not fringe.getpixel((x,y)): continue
            if any(0<=i<im.width and 0<=j<im.height and a.getpixel((i,j)) for i,j in [(x+1,y),(x-1,y),(x,y-1),(x,y+1)]):
                X(x,y,col)
def leaf(x,y,s,c,C):
    i=min(7,c)
    j=max(1,c-1)
    H(x-1,y,x+1,C[j])
    X(x+s,y-1,C[i]);X(x+s*2,y-1,C[i]);X(x+s*2,y-2,C[i])
    X(x+s*3,y-2,C[i]);X(x-s,y-1,C[i]);X(x-s*2,y-1,C[i])
    X(x,y,C[i]);X(x,y+1,C[max(1,j-1)])
    X(x+s,y-2,C[min(8,c+1)])
def summer():
    start(54,66,182)
    trunk(27,65)
    L([(26,59),(26,56),(28,54)],T);V(29,55,59,W)
    V(24,56,58,T);V(23,56,59,J);X(29,60,M)
    L([(31,59),(31,56),(34,53)],W)
    # trunk shadows
    for x,y,w,h,t in [
        (14,41,9,7,4),(24,45,11,7,4),(38,42,10,7,4),
        (44,34,7,10,5),(11,32,8,9,5),(25,31,16,14,5),
        (15,18,8,7,6),(36,19,10,11,5),
        (13,38,10,7,6),(37,36,12,9,6),(26,41,9,7,5),
        (41,25,7,9,5),(10,26,7,7,6),(28,26,13,11,6),(20,31,9,7,6),
        (34,15,9,7,6),(17,18,10,8,7),(27,11,11,8,7)
    ]:clump(x,y,w,h,t)
    for a,b,s,i in [
        (14,13,-1,7),(23,11,1,7),(34,11,1,6),(26,16,-1,6),
        (11,20,-1,6),(17,22,1,6),(29,21,-1,6),(35,24,-1,5),(41,19,1,5),
        (7,27,1,5),(16,30,1,6),(21,26,1,6),(25,33,1,5),(29,28,-1,5),
        (38,32,-1,5),(43,27,1,4),(40,38,1,4),(33,37,1,4),
        (19,42,1,4),(25,40,-1,4),(10,39,-1,5),(8,35,1,6),(31,46,-1,3),
        (13,48,1,3),(44,43,-1,3),(47,35,1,4),(23,50,-1,3),
    ]:leaf(a,b,s,i,LE)
    H(19,3,22,LE[6]);X(20,2,LE[6])
    trim(LE[0])
summer()
end('tree0',1,5)
def orange(x,y):
    E(x-3,y-3,x+3,y+3,SO,LE[0])
    E(x-2,y-2,x+2,y+2,RO[3])
    E(x-2,y-2,x+1,y+1,'ffab2f')
    H(x-1,y-2,x,Z);X(x-1,y-1,I);X(x+1,y+2,'f99a35')
    H(x-1,y-3,x+1,OR[2]);X(x,y-3,OR[4])
    H(x+1,y-4,x+2,OR[6]);X(x+2,y-5,OR[5])
def citrus():
    start(49,60,27)
    trunk(25,59,.86)
    V(22,51,54,T);V(21,52,54,J);V(25,51,55,M);V(28,52,55,SO)
    for x,y,w,h,t in [
        (14,37,9,7,4),(27,39,11,8,4),(38,35,7,7,4),
        (12,24,8,10,5),(34,22,10,11,5),(23,27,15,14,6),
        (12,33,8,7,6),(34,32,9,7,5),(24,35,9,7,6),
        (37,23,7,7,5),(11,22,7,6,6),(25,22,11,8,6),
        (31,13,9,8,6),(17,13,8,7,7),(23,9,9,7,7),
    ]:clump(x,y,w,h,t,OR)
    for a,b,s,i in [(18,10,1,7),(24,17,1,6),(11,19,-1,6),(19,22,-1,6),(34,14,1,5),(28,23,1,5),(11,30,-1,5),(16,36,-1,5),(26,33,1,5),(35,38,1,4),(19,43,-1,3),(31,32,1,4)]:
        leaf(a,b,s,i,OR)
    H(17,2,20,OR[6]);X(18,1,OR[6])
    for x,y in [(13,15),(26,12),(37,20),(31,28),(39,34),(28,42),(21,30),(10,36),(9,24)]:
        orange(x,y)
    trim(OR[0])
citrus()
end('tree1',57,11)

def conebough(x,y,w,h,t):
    # pendulous layers
    C=PI
    def branch(a,b,z,r,k):
        P([(x+a-2,y+b),(x+a+2,y+b),(x+z+3,y+r-2),(x+z,y+r),(x+z-3,y+r-1)],C[max(0,k-2)])
        P([(x+a-2,y+b),(x+a+2,y+b),(x+z+2,y+r-3),(x+z,y+r-1),(x+z-3,y+r-2)],C[k])
        L([(x+a-1,y+b),(x+z-2,y+r-2),(x+z,y+r-2)],C[min(k+1,7)])
    for i in range(-w,w+1):
        height=round(h*(abs(i)/w)**.94)
        b=h+round(2.4*(1-abs(i)/w))
        p=t-(2 if i>=w//3 else 1 if i>=1 else 0)
        V(x+i,y+height,y+b,C[max(0,p-2)])
        V(x+i,y+height,y+b-2,C[max(1,p-1)])
    for sgn in (1,-1):
        k=t if sgn==-1 else t-2
        for a,b,r in [(1,.96,.96),(.66,1.08,.94),(.35,1.23,.86)]:
            branch(round(w*sgn*a*.4),round(h*a*.45),round((w-2)*sgn*a),round((h+1)*b),max(1,k-1))
        branch(sgn*2,h//3,sgn*(w-4),h-2,k)
        branch(sgn,h//4,sgn*round(w*.32),h+1,k)
    branch(0,0,0,h+3,t-1)
    for i in range(w):
        sgn=pick((1,-1));u=rand(1,w-1)
        yy=rand(round(h*u/w),h)
        k=t if sgn<0 else t-2
        xx=x+sgn*u
        L([(xx,y+yy),(xx+sgn,y+yy+1)],C[max(1,min(7,k+pick((-1,1))))])
def pine():
    start(38,56,932)
    trunk(19,54,.67)
    conebough(19,27,16,14,4)
    conebough(19,18,14,13,5)
    conebough(19,10,11,12,5)
    conebough(19,2,7,12,6)
    def pineNeedles(x,y,dx,h,w,idx=5):
        a,b=x+dx,y+h
        P([(x,y),(a+w,b-2),(a,b+1),(a-w,b-1)],PI[max(0,idx-3)])
        P([(x,y),(a+w,b-3),(a,b),(a-w,b-2)],PI[idx-1])
        P([(x,y),(a,b-1),(a-w,b-2)],PI[idx])
        if w>=3:
            L([(x,y+1),(a-2,b-2),(a,b-1)],PI[min(8,idx+1)])
            X(a+1,b-2,PI[idx])
    for yy,ww,hh,k in ((26,15,14,4),(17,13,14,5),(9,10,13,5),(3,7,10,6)):
        for s in (1,-1):
            t=k-2 if s>0 else k
            pineNeedles(19+s*ww//2,yy+hh//2,s*(ww//2-1),hh//2,3,t-1 if t>2 else t)
            pineNeedles(19+s*ww//3,yy+hh//3,s*(ww//3),hh//2+2,3,t)
            pineNeedles(19+s*2,yy+hh//2,s*ww//3,hh//2+2,3,t)
            pineNeedles(19+s*2,yy+hh//3,s*ww//3-1,hh//2,3,t)
        pineNeedles(18,yy+hh//2,-2,hh//2+2,3,k)
        pineNeedles(21,yy+hh//2,2,hh//2+2,3,k-1)
        pineNeedles(19,yy+hh//3,0,hh//2+1,3,k)
    pineNeedles(19,1,0,10,3,6)
    V(19,1,4,PI[7])
    trim(PI[0])
pine()
end('tree2',112,14)
def bush():
    start(24,17,29)
    clump(11,10,8,4,4,LE)
    clump(5,9,4,4,6,LE)
    clump(17,9,4,4,5,LE)
    clump(12,7,6,5,7,LE)
    leaf(13,6,1,7,LE);leaf(9,9,-1,5,LE);leaf(17,11,-1,5,LE)
    trim(LE[0])
bush()
end("bush",16,75)
def rock():
    start(22,14,12)
    C=['514255','72616c','897a7c','aca09e','c8c0ab','f1deb6']
    P([(1,11),(2,6),(6,2),(14,1),(18,4),(20,10),(17,12),(5,13)],C[1],C[0])
    P([(2,10),(3,6),(6,3),(13,2),(17,4),(19,9),(16,11),(6,12)],C[2])
    P([(2,10),(3,6),(6,3),(13,2),(17,4),(13,6),(10,11),(6,12)],C[3])
    P([(3,6),(6,3),(13,2),(16,4),(12,6),(5,7)],C[4])
    L([(3,6),(6,3),(12,2)],C[5])
    L([(5,7),(9,6),(12,6)],C[5])
    L([(19,8),(17,8),(14,10)],C[1])
    L([(2,11),(5,10),(8,11),(9,10)],C[2])
    L([(12,5),(14,4),(14,3)],C[3])
    H(5,8,6,C[4]);X(8,3,C[5])
rock()
end("rock",64,77)
def chick():
    start(14,14,8)
    for i in (5,9):
        V(i,10,12,W);H(i-1,12,i,T);H(i-1,13,i,W)
    P([(1,6),(1,4),(3,2),(6,2),(8,5),(10,5),(13,3),(13,7),(11,10),(9,11),(4,11),(2,9)],NE[3],D)
    E(2,3,7,8,I)
    R(3,5,8,9,I)
    P([(7,6),(10,6),(12,4),(11,7),(9,9),(7,8)],K)
    H(4,10,8,NE[5]);H(4,9,7,'fff2da')
    H(0,6,2,T);H(1,5,2,Z)
    V(4,4,5,D);X(5,6,'ffab83')
    L([(6,7),(8,8),(10,7)],NE[3]); H(7,7,9,I)
    H(3,1,6,RO[1]);H(3,2,6,RO[3]);X(4,0,RO[2]);X(6,0,RO[2])
    X(4,1,RO[4]);X(2,7,RO[2])
chick()
end('chick',120,77)

def boat():
    start(42,55,17)
    # plank hull
    P([(0,41),(6,38),(11,37),(34,37),(40,39),(38,48),(31,53),(10,53),(4,48)],W,D)
    P([(1,41),(9,38),(32,37),(39,39),(36,43),(16,44),(4,43)],J)
    P([(4,41),(10,39),(32,38),(37,40),(35,42),(16,43),(9,42)],M)
    P([(7,41),(12,39),(31,39),(35,40),(31,41),(14,42)],SO)
    for i in (12,29):
        L([(i,38),(i-3,43)],T,3)
        L([(i-1,39),(i-3,43)],J)
    # bow rope and mast
    L([(1,41),(21,7),(39,40)],NE[1])
    R(20,3,22,42,T,D);V(21,4,41,J)
    E(19,1,23,5,T,D);H(20,2,21,Z)
    P([(22,2),(27,1),(32,2),(38,1),(36,4),(39,7),(33,8),(28,7),(23,8)],RO[3],D)
    L([(23,3),(27,2),(32,3),(36,2)],RO[5])
    L([(23,7),(27,6),(33,7),(37,6)],RO[1])
    V(28,3,5,RO[4])
    # lateen and main canvas
    P([(19,10),(19,35),(3,38),(8,25),(14,15)],NE[4],D)
    P([(18,12),(18,33),(5,36),(9,25),(14,16)],K)
    P([(16,15),(13,24),(12,33),(6,35),(9,26),(14,16)],I)
    L([(5,34),(18,31)],RO[3],2)
    L([(6,32),(18,30)],RO[4])
    L([(8,26),(18,23)],NE[5])
    V(17,17,29,NE[6])
    P([(23,9),(31,16),(36,24),(39,33),(24,38),(24,18)],NE[3],D)
    P([(24,12),(30,17),(35,24),(38,32),(25,36),(25,17)],NE[5])
    P([(26,14),(30,17),(35,24),(38,32),(29,34),(28,22)],K)
    P([(30,18),(35,24),(37,31),(33,32),(31,22)],I)
    L([(24,33),(37,29)],RO[3],2);L([(25,31),(36,28)],RO[4])
    L([(25,24),(34,22)],NE[4])
    L([(26,25),(34,23)],NE[6])
    L([(21,39),(40,34)],D,2);L([(22,38),(40,33)],J)
    # hull paint
    P([(1,42),(9,44),(26,44),(39,41),(37,48),(30,52),(11,52),(5,48)],AZ[1],D)
    P([(5,45),(12,46),(26,46),(38,43),(36,47),(29,50),(11,50),(7,48)],AZ[2])
    L([(3,44),(10,46),(26,46),(37,43)],AZ[4])
    L([(6,47),(11,49),(28,49),(36,46)],AZ[3])
    L([(1,41),(9,43),(25,43),(39,40)],Z)
    L([(1,42),(9,44),(25,44),(39,41)],T)
    L([(6,48),(11,51),(30,51),(36,48)],D)
    H(12,52,30,W)
    # rope knots, mooring buoy
    for i in (7,17,29):
        V(i,41,44,D);X(i,41,T)
    E(25,41,33,49,NE[3],D)
    E(26,42,32,48,I)
    for x,y in [(27,43),(31,43),(27,47),(31,47)]:
        E(x-1,y-1,x+1,y+1,RO[3])
    E(28,44,30,46,AZ[1],D)
    for x in (11,18):
        E(x,46,x+2,48,Z,D)
boat()
end('boat',160,16)
