# Original pixel tiles for Brinebell / buildings
from PIL import Image,ImageDraw
from pathlib import Path
import math,random
art=Path(__file__).resolve().parents[1]/"Assets/Resources/Art"
previews=[]
def start(w,h,seed):
    global im,d
    random.seed(seed)
    im=Image.new("RGBA",(w,h))
    d=ImageDraw.Draw(im)
def end(name):
    im.save(art/(name+".png"))
    previews.append(im.copy())
    n=len(previews)
    pw=224 if n>1 else 112; ph=112 if n<=2 else 224
    pr=Image.new('RGB',(pw,ph),'#adcf64')
    for i,img in enumerate(previews):
        pos=(i%2*112+56-img.width//2,i//2*112+108-img.height)
        ImageDraw.Draw(pr).ellipse((pos[0]+1,pos[1]+img.height-14,pos[0]+img.width,pos[1]+img.height+1),'#79aa57')
        pr.paste(img,pos,img)
    pr.resize((pw*5,ph*5),Image.Resampling.NEAREST).save('tools/buildings.png')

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

def board(x,y,r,b,cols=(SO,W,M,T,J)):
    R(x,y,r,b,cols[2],cols[0])
    H(x+1,y+1,r-2,cols[3])
    V(x+1,y+1,b-2,cols[3])
    V(r-1,y+1,b-1,cols[1])
    H(x+1,b-1,r-2,cols[1])
    X(x+1,y+1,cols[4])
    if r-x>6:
        H(x+3,y+1,min(x+8,r-2),cols[4])
    elif b-y>6:V(x+1,y+4,y+6,cols[4])
def green(x,y,w,h,fl=0):
    # thick grasses, flower clumps
    E(x-w,y-h//2,x+w,y+1,G[1],G[0])
    for i in range(w*2):
        xx=x+rand(-w+1,w-1)
        yy=y-rand(1,h)
        a=pick((-3,-2,-1,1,2))
        L([(xx,y),(xx+a,yy+1)],G[0],3)
        L([(xx,y-1),(xx+a,yy)],pick(G[1:4]),2)
        H(xx+a-1,yy,xx+a,pick(G[3:]))
    if fl:
        colors=[None,('b53547','ff6d57',Z),('91407f','f592c1',K),('966440','ffb744',K),('5f627c','b7cfff',I)][fl]
        for i in range(w//2+1):
            xx=x+rand(-w+1,w-1);yy=y-rand(h//2,h)
            E(xx-1,yy-1,xx+1,yy+1,colors[1])
            X(xx-1,yy-1,colors[2]);X(xx,yy+1,colors[0])
def pot(x,y,f=1):
    E(x-5,y-9,x+5,y,W,D)
    R(x-4,y-8,x+2,y-2,T)
    R(x-4,y-7,x-2,y-4,J)
    X(x-3,y-6,Z)
    board(x-6,y-11,x+6,y-8)
    green(x,y-11,6,6,f)
def keg(x,y,h=15,w=7,open=False):
    for i in range(h):
        ww=w-(1 if i<2 or i>=h-2 else 0)
        H(x-ww,y-i,x+ww,D)
        if i==0: continue
        H(x-ww+1,y-i,x+ww-1,W)
        H(x-ww+1,y-i,x+ww-4,M)
        for j in range(-w+2,w,4):
            X(x+j,y-i,SO if j>=2 else W)
            if j<2:X(x+j+1,y-i,T if j>-4 else J)
    for yy in (y-3,y-h+5):
        R(x-w,yy,x+w,yy+2,B[1],D)
        H(x-w+1,yy+1,x+1,B[3]); H(x-w+3,yy+1,x-2,B[5])
    E(x-w+1,y-h-1,x+w-1,y-h+3,J,SO)
    E(x-w+2,y-h,x+w-2,y-h+2,B[1] if open else T)
def glass(x,y,r,b):
    R(x,y,r,b,B[2],D)
    R(x+1,b-4,r-1,b-1,B[3]);H(x+1,y+1,r-1,B[1])
    for i in range(x+3,r+5,9):
        for j in range(5):
            if x+1<=i-j<=r-2:H(i-j,y+2+j,i-j+1,B[4])
            if x+1<=i-j+3<r:X(i-j+3,y+2+j,B[3])
    H(x+1,b-1,r-1,B[4])
def steps(x,y,w=12):
    for i in (0,1):
        a=y+i*3;v=w+i
        R(x-v,a,x+v,a+3,NE[1],D)
        H(x-v+1,a+1,x+v-1,NE[5]); H(x-v+1,a+2,x+v-2,NE[3])
        for x0 in [x-v+4+i*4,x+4+i*4]: V(x0,a+1,a+2,NE[2])
def door(x,y,C=None):
    if C is None:C=[SO,W,M,T,J]
    for v,z in [(11,D),(10,J),(9,M),(8,D),(7,C[3])]:
        E(x-v,y-v-14,x+v,y+v-14,z)
        R(x-v,y-14,x+v,y-1,z)
    for i in range(-7,8):
        if i%4==0:V(x+i,y-12,y-1,C[1])
        if i%4==1:V(x+i,y-11,y-1,C[4])
    E(x-7,y-21,x+7,y-7,B[2],D)
    R(x-7,y-13,x+7,y-1,C[2])
    H(x-6,y-15,x+6,B[3])
    L([(x-2,y-19),(x-5,y-16)],B[4],2)
    L([(x+3,y-19),(x-1,y-15)],B[3])
    V(x,y-20,y-14,C[3])
    for i in range(-7,8):
        if i%4==0:V(x+i,y-12,y-1,C[1])
        if i%4==1:V(x+i,y-11,y-1,C[3])
    H(x-7,y-14,x+7,D);H(x-7,y-13,x+7,C[4]);H(x-7,y-12,x+7,C[1])
    H(x-7,y-3,x+7,C[1]);H(x-7,y-2,x+7,C[3])
    E(x+3,y-9,x+6,y-6,W,D)
    H(x+4,y-8,x+5,Z);X(x+4,y-8,I)
    for a in (x-10,x+9):
        for b in (y-16,y-7):
            H(a,b,a+1,W);H(a,b+1,a+1,Z)
    steps(x,y)
def pane(x,y,w=20,h=14):
    r=x+w;b=y+h
    board(x-2,y-2,r+2,b+2)
    glass(x,y,r,b)
    for i in range(x+w//3,r-1,w//3):
        V(i,y+1,b-1,SO);V(i+1,y+1,b-1,J)
    H(x,y+5,r,W);H(x+1,y+6,r-1,J)
    board(x-4,b+1,r+4,b+4)
def roof(x,y,r,b,C,hip=7):
    # Scalloped clay shingles
    P([(x+hip,y),(r-hip,y),(r+2,b),(r,b+4),(x,b+4),(x-2,b)],D)
    board(x,b-1,r,b+3)
    H(x+1,b+2,r-1,W)
    for j in range(0,b-y,5):
        yy=b-j
        h=round(j*hip/(b-y))
        k=x+h;end=r-h
        H(k-1,yy,end+1,C[0])
        R(k,yy-6,end,yy-1,C[1])
        i=k
        while i<=end:
            w=min(8,end-i+1)
            if i==k and j%2:w=min(w,4)
            if w<=2:break
            n=pick((2,3,3,3,3,4)) if i<r-10 else pick((1,2,2))
            R(i,yy-5,i+w-2,yy-2,C[n])
            H(i+1,yy-1,i+w-3,C[n])
            H(i+1,yy-2,i+w-3,C[n+1])
            X(i+1,yy-1,C[min(n+2,6)])
            X(i+w-2,yy-1,C[0]);X(i+w-2,yy-2,C[n-1])
            X(i+2,yy-2,C[n+1])
            H(i+1,yy,i+w-3,C[0])
            V(i,yy-5,yy-3,C[min(5,n+1)])
            if rand(0,5)==0: H(i+1,yy-3,i+2,C[n+2])
            i+=w
    board(x+hip-2,y-2,r-hip+2,y+2,(D,C[0],C[3],C[5],C[6]))
    for i in range(x+hip+3,r-hip,8):
        V(i,y,y+1,C[1]);V(i+1,y-1,y,C[5])
def gable(x,y,w,h,C,wall):
    P([(x-w,y+h),(x,y),(x+w,y+h)],wall)
    for side in (-1,1):
        def beam(dy,col,ex=0):
            L([(x,y+dy),(x+side*(w+ex),y+h+dy)],col)
        for z in range(-3,6):beam(z,D)
        if side>0 and C==RO:
            beam(-4,C[0]);beam(-5,C[1]);beam(-6,C[1])
        beam(4,W);beam(3,T);beam(2,Z);beam(1,C[0]);beam(0,C[2]);beam(-1,C[4]);beam(-2,C[5] if side<0 else C[3])
        for k in range(4,w-2,5):
            a=x+k*side;b=y+round(k*h/w)
            V(a,b-2,b,C[1])
            X(a+side,b-2,C[6])
    board(x-2,y-4,x+2,y+1,(D,C[1],C[3],C[5],C[6]))
def chimney(x,y):
    R(x-6,y+3,x+6,y+20,NE[2],D)
    for j in range(5):
        yy=y+5+j*3
        R(x-5,yy,x+3,yy+1,pick((NE[4],NE[3])))
        H(x-5,yy+2,x+2,NE[5])
        V(x-3+j%2*4,yy,yy+1,NE[1])
        V(x+3,yy,yy+1,W)
    H(x-5,y+5,x+5,W)
    R(x-7,y,x+7,y+4,M,D)
    R(x-6,y+1,x+5,y+2,NE[5]);H(x-4,y+1,x+4,D)
def breadsign(x,y):
    # wrought iron and oak hanging plaque
    H(x-9,y,x+10,D);H(x-8,y+1,x+10,W)
    L([(x+3,y+2),(x+9,y+8)],D,2)
    E(x-10,y-2,x-7,y+1,J,D)
    for i in (-5,5):V(x+i,y+2,y+6,D)
    E(x-10,y+4,x+10,y+18,T,D)
    E(x-9,y+5,x+9,y+16,Z)
    E(x-8,y+6,x+8,y+16,SO)
    E(x-7,y+7,x+7,y+15,J,SO)
    R(x-5,y+10,x+5,y+13,J);H(x-4,y+14,x+4,M)
    H(x-3,y+8,x+3,K);H(x-4,y+9,x+4,Z)
    for a in (-3,0,3):
        L([(x+a+1,y+8),(x+a,y+9),(x+a-1,y+11)],W)
        X(x+a+1,y+9,K);X(x+a,y+10,Z)
    X(x-5,y+10,K);X(x-7,y+12,Z);X(x+7,y+12,Z)
    H(x-4,y+13,x+4,T)
def ivy(x,y,w,h):
    for n in range(w//2):
        xx=x+2*n
        yy=y+rand(1,h)
        V(xx,y,yy,G[1])
        for a in range(y,yy+1,3):
            xx0=xx+rand(-1,1)
            E(xx0-2,a-1,xx0+2,a+2,G[2],G[0])
            H(xx0-1,a-1,xx0+1,pick(G[3:]))
            H(xx0-1,a,xx0,pick(G[2:4]))
def bakery():
    start(102,83,9)
    R(10,31,93,76,NE[5],D)
    R(11,37,92,44,NE[3])
    R(11,37,92,40,NE[2])
    R(11,70,92,75,NE[2])
    for j in (0,1):
        for x in range(11+j*3,87,7):
            R(x,70+3*j,x+5,71+3*j,pick([NE[4],NE[3]]))
    for k in range(55):
        x=rand(11,88);y=rand(45,69)
        H(x,y,x+rand(1,3),pick((NE[4],NE[6])))
    for i in (11,48,88):board(i,39,i+4,73)
    roof(5,9,97,39,RO,10)
    chimney(74,3)
    # overlap chimney base
    for i in (66,74):
        R(i,20,i+6,23,RO[3]);H(i+1,23,i+5,RO[4]);H(i,24,i+6,RO[0])
        V(i-1,20,23,RO[1]); H(i,20,i+5,RO[1]); X(i,21,RO[4])
    H(81,11,82,RO[0]); V(81,12,19,RO[1])
    pane(57,50,24,13)
    # striped awning
    for i in range(7):
        x=52+i*5
        a,b,e=(RO[2],RO[3],RO[4]) if i%2==0 else (NE[3],NE[5],K)
        R(x,43,x+4,49,b)
        H(x,43,x+4,SO)
        V(x,44,47,a)
        H(x,48,x+4,e)
        H(x,49,x+4,a);H(x+1,50,x+3,a);H(x+1,51,x+3,W)
        X(x,50,SO);X(x+4,50,SO)
    V(51,43,49,D);V(87,43,49,D)
    # awning seams
    for i in range(7):
        a=52+i*5+4
        V(a,44,47,RO[2] if i%2==0 else NE[3]);X(a,49,SO)
        X(a-2,50,RO[3] if i%2==0 else NE[5])
    H(53,42,86,M);H(53,43,86,NE[3])
    green(69,66,12,4,1)
    board(56,66,82,72)
    for i in (58,69,79):
        V(i,67,71,W);V(i+1,67,70,J)
    # peaked entrance
    R(18,39,50,76,NE[5],SO)
    R(19,40,49,73,NE[5])
    H(19,45,49,NE[4])
    for a in (18,46):
        board(a,39,a+4,76)
        board(a-1,68,a+5,76,(D,NE[1],NE[2],NE[3],NE[5]))
    gable(34,20,23,22,RO,NE[6])
    for a in (-1,1):
        L([(34+a*3,29),(34+a*16,42)],NE[3])
    H(22,44,46,W);H(22,45,46,J)
    # exposed posts and weathered stucco 
    for a in (21,40):
        H(a,47,a+4,NE[3]); H(a+1,48,a+3,NE[4]); H(a+3,50,a+5,NE[4])
    for a in (-1,1):
        for xx in range(8,14,4):
            t=34+a*xx
            V(t,28+xx,43,NE[4]); V(t+1,29+xx,42,NE[5])
        L([(34+a*13,45),(34+a*11,47),(34+a*10,50)],M,2)
    E(28,30,40,42,M,SO);E(29,31,39,41,Z);E(30,32,38,40,B[2],SO)
    H(31,36,37,J);V(34,33,39,J);X(32,34,B[4]);X(36,38,B[4])
    door(34,76)
    breadsign(10,42)
    keg(92,78,16,7)
    pot(12,80,3)
    pot(51,80,1)
    green(5,79,4,6,2)
    green(95,79,6,5,3)
    ivy(86,39,11,11)
    ivy(15,9,8,7)
bakery()
end('bakery')

def rocks(x,y,w=6,h=7):
    C=['514255','72616c','897a7c','aca09e','c8c0ab','f1deb6']
    P([(x-w,y-1),(x-w+1,y-h//2),(x-w//2,y-h),(x+w//2,y-h),(x+w,y-h//2),(x+w,y),(x-w+2,y)],C[1],C[0])
    P([(x-w+1,y-2),(x-1,y-h+1),(x+w//2-1,y-h+1),(x+w-2,y-h//2+1),(x+w-4,y-2)],C[2])
    P([(x-w+1,y-2),(x-w//2+1,y-h+1),(x+w//2-1,y-h+1),(x+1,y-h//2),(x-2,y-2)],C[3])
    L([(x-w+2,y-h//2),(x-w//2+1,y-h+1),(x+w//2-1,y-h+1)],C[5])
def ring(x,y,r):
    E(x-r-1,y-r-1,x+r+1,y+r+1,SO,D)
    E(x-r,y-r,x+r,y+r,NE[3])
    E(x-r,y-r,x+r-1,y+r-1,I)
    for sx in (-1,1):
        for sy in (-1,1):
            P([(x+sx*(r-1),y+2*sy),(x+sx*(r-1),y+3*sy),(x+5*sx,y+5*sy),(x+2*sx,y+sy*(r-1)),(x+sx,y+sy*3),(x+sx*3,y+sy)],RO[3] if sx<0 or sy<0 else RO[2])
            X(x+sx*4,y+sy*4,RO[4])
    E(x-r+4,y-r+4,x+r-4,y+r-4,W,D)
def tower(x):
    # weathered iron, salt white and vermilion bands
    A=['525368','83798a','c39b93','eac2a2','f6dcb1','ffefc4','fff8d8']
    F=['662e46','862d40','af3239','d94a3f','ed5541','ff7c4c','ff9755']
    def band(y,a):
        y=y-int(2.4-2.4*a*a)
        n=max(0,min(4,(y-31)//13))
        return n,y-(31+n*13)
    for yy in range(31,94):
        r=13+(yy-31)//7
        for i in range(-r,r+1):
            if abs(i)==r:
                X(x+i,yy,D);continue
            t=i/r
            n,j=band(yy,t)
            idx= 4 if t<-.86 else 5 if t<-.65 else 6 if t<-.31 else 5 if t<.24 else 4 if t<.5 else 3 if t<.72 else 2 if t<.92 else 1
            if yy<36:idx-=2
            elif yy<38:idx-=1
            if j==0:idx-=1
            if j==1 and idx<5:idx+=1
            X(x+i,yy,(F if n%2==0 else A)[max(0,idx)])
        if yy>39 and rand(1,3)==1:
            i=rand(-r+2,r-5);t=i/r;n,j=band(yy,t)
            if j>1 and j<10:
                H(x+i,yy,x+i+rand(1,3),(F if n%2==0 else A)[2 if t>.35 else 4])
    # recessed narrow arched windows
    for px,py in ((x+10,46),(x+12,73)):
        E(px-3,py,px+3,py+6,NE[2],NE[1])
        R(px-3,py+3,px+3,py+8,NE[2])
        E(px-2,py+1,px+2,py+5,B[1],D)
        R(px-2,py+4,px+2,py+8,B[2],D)
        H(px-1,py+4,px+1,B[1])
        V(px-1,py+3,py+6,B[4]);X(px-1,py+3,K)
        H(px-3,py+8,px+3,NE[6]);H(px-3,py+9,px+3,NE[1])
    # superstructure
    R(x-10,15,x+10,29,NE[1],D)
    R(x-8,16,x+8,28,J)
    R(x-7,17,x+5,27,Z)
    R(x-4,17,x+3,27,K)
    E(x-4,18,x+4,26,I)
    H(x-5,22,x+5,I);V(x,17,26,I)
    for dx in (-9,-5,4,8):
        V(x+dx,16,27,D);V(x+dx+1,17,26,T)
    # copper cupola
    E(x-11,6,x+11,24,AZ[1],D)
    # redraw upper roof only via strips
    for i,w in enumerate((2,5,7,9,10,11,11,12,13)):
        y=6+i
        H(x-w,y,x+w,D)
        H(x-w+1,y,x+w-1,AZ[1])
        H(x-w+1,y,x+w*2//3,AZ[2])
        H(x-w+2,y,x+w//3,AZ[3])
        H(x-w*2//3,y,x-w//5,AZ[4])
        if i<6:H(x-w//2,y,x-1,AZ[5])
    # reveal lamp
    for y in range(15,27):
        H(x-11,y,x+11,(0,0,0,0))
    R(x-10,15,x+10,29,NE[1],D)
    R(x-8,16,x+8,28,T)
    R(x-7,17,x+6,27,Z)
    R(x-4,17,x+3,27,K)
    E(x-4,18,x+4,26,I)
    H(x-5,22,x+5,I);V(x,17,26,I)
    for dx in (-9,-5,4,8):
        V(x+dx,16,27,D);V(x+dx+1,17,26,T)
    for dx in (-8,-1,7):
        L([(x+dx//3,7),(x+dx*3//4,9),(x+dx,12)],AZ[1])
    R(x-14,13,x+14,16,AZ[1],D)
    H(x-13,14,x+12,AZ[4]);H(x-10,14,x-2,AZ[6])
    V(x,1,6,D);E(x-2,4,x+2,7,T,D);X(x-1,5,I)
    P([(x-1,1),(x-6,0),(x-12,2),(x-18,2),(x-14,4),(x-18,6),(x-12,6),(x-7,4),(x-1,5)],RO[3],D)
    L([(x-2,2),(x-6,1),(x-11,3),(x-14,3)],RO[5])
    # raised rail and balcony
    P([(x-17,28),(x+17,28),(x+17,31),(x+13,34),(x+8,35),(x-9,35),(x-13,34),(x-17,31)],AZ[1],D)
    H(x-14,31,x+12,AZ[3]); H(x-11,32,x+11,AZ[2])
    for i in range(-16,17):
        b=round(30-2*(i/16)**2)
        X(x+i,b,D);X(x+i,b+1,AZ[3] if i>5 else AZ[4]);X(x+i,b+2,AZ[1])
        if i%4==0:
            V(x+i,b-5,b,D);X(x+i,b-6,D)
        X(x+i,b-5,B[0]);X(x+i,b-6,NE[3] if i>7 else I)
    for i in (-16,-8,8,16):
        b=round(30-2*(i/16)**2)
        X(x+i,b-6,D);X(x+i,b-7,D)
def beacon():
    start(86,104,11)
    tower(54)
    # footing and grass
    for x in range(39,81,8):
        rocks(x,96,rand(6,8),rand(7,12))
    green(74,94,8,10,3);green(80,96,4,7)
    # small keeper's quarters
    R(8,63,59,96,NE[5],D)
    for i in range(69,95,5):
        H(9,i,58,NE[3]);H(9,i+1,58,NE[6])
    R(9,65,58,72,NE[3]);R(9,92,58,95,NE[2])
    roof(5,45,62,70,AZ,7)
    R(8,61,44,96,NE[5],SO)
    gable(26,41,23,25,AZ,NE[6])
    H(9,67,43,M);H(10,68,42,J)
    for x in (9,40):
        board(x,67,x+3,96,(D,AZ[0],AZ[1],AZ[3],AZ[5]))
        board(x-1,90,x+4,96,(D,NE[1],NE[2],NE[3],NE[5]))
    # clapboard
    for yy in range(71,95,4):
        H(13,yy,39,NE[3]); H(13,yy+1,39,NE[6])
    for yy in range(54,67,4):
        k=yy-50
        H(26-k,yy,26+k,NE[4]); H(26-k,yy+1,26+k,I)
    # anchor
    E(20,53,32,65,J,D);E(21,54,31,64,AZ[1])
    V(26,55,63,K);H(24,58,28,K)
    H(24,62,28,K);V(23,60,61,K);V(29,60,61,K)
    X(25,56,K);X(27,56,K)
    # rectangular tide door
    board(16,69,36,95,(D,AZ[0],AZ[1],AZ[3],AZ[5]))
    board(14,68,38,72,(D,AZ[0],AZ[1],AZ[3],AZ[5]))
    R(18,72,34,95,RO[3],D)
    for i in range(21,34,4):
        V(i,73,94,RO[1]);V(i+1,73,94,RO[4])
    H(19,73,33,RO[1]);H(19,74,33,RO[2])
    E(21,75,31,85,J,D);E(22,76,30,84,Z);E(23,77,29,83,B[2],D)
    L([(24,80),(26,78)],B[5]);L([(25,82),(28,79)],B[4])
    E(29,86,32,89,J,D);X(30,87,K)
    for yy in (77,91):
        H(19,yy,21,D);H(19,yy+1,20,B[1]);X(19,yy,B[4])
    steps(26,96)
    ring(52,80,7)
    keg(65,99,13,6)
    rocks(75,99,7,6)
    green(10,97,5,8,4)
    rocks(5,99,5,6)
    rocks(11,99,3,4)
    green(48,98,8,6,3)
    # lantern and rope
    V(45,69,74,SO)
    R(43,72,47,78,J,D)
    H(43,73,47,D);V(44,74,76,I);V(45,74,76,Z)
    P([(42,73),(45,70),(48,73)],AZ[1],D)
    H(43,72,46,AZ[3])
    L([(9,70),(8,73),(9,77),(11,80),(14,81),(16,80)],M)
    L([(9,71),(8,74),(9,78),(11,81),(14,82),(16,81)],Z)
    for i in (0,1):
        a,b=((8,84),(13,87))[i]
        V(a,77,b,D)
        E(a-2,b-2,a+2,b+4,RO[2],D)
        H(a-1,b,a+1,I);H(a-1,b+1,a+1,I)
        X(a-1,b-1,Z)
beacon()
end("beacon")

def cloth(x,y,w,h,palette,design=0):
    a,b,c,e,f,g,i=palette
    r=x+w-1;boot=y+h
    for j in range(w):
        t=boot-(1 if j<2 or j>w-3 else 0)
        V(x+j,y,t,a)
        if j==0 or j==w-1: continue
        v=1 if (j==1 or j==w-3) else 0
        V(x+j,y+1,t-1,palette[4-v])
        V(x+j,y+h//3,t-1,palette[3-v])
        V(x+j,y+2*h//3,t-1,palette[2-v])
        X(x+j,t-2,palette[5-v]);X(x+j,t-4,palette[4-v])
        X(x+j,y+1,g);X(x+j,y+3,palette[3-v])
    mid=x+w//2;yy=y+h//2
    if design==1: # diamonds
        for dy in (-4,0,4):
            px=mid+dy//2
            H(px-1,yy+dy,px+1,i);V(px,yy+dy-1,yy+dy+1,i)
        X(mid+2,yy-3,g);X(mid-2,yy+3,g)
    if design==2: # tides
        for j in range(2,w-1):
            t=round(math.sin(j*.55)*1.5)
            X(x+j,yy+t,i);X(x+j,yy+t+3,g)
        E(mid-1,yy-5,mid+1,yy-3,i)
    if design==3: # moon 
        E(mid-3,yy-3,mid+3,yy+3,i)
        E(mid-1,yy-4,mid+3,yy+1,e)
        V(mid+2,yy-5,yy-3,i)
        H(mid+1,yy-4,mid+3,i)
def lantern(x,y):
    V(x,y-5,y,D)
    E(x-4,y,x+4,y+11,RO[3],D)
    E(x-3,y+1,x+1,y+9,RO[5])
    for yy in (y+3,y+6,y+9):
        H(x-3,yy,x+3,RO[2])
    V(x-2,y+2,y+7,Z)
    H(x-2,y,x+2,D);H(x-2,y+11,x+2,D)
    V(x,y+12,y+15,RO[1]);V(x-1,y+13,y+15,RO[3])
def silkroll(x,y,pal,s):
    P([(x-3,y),(x+s-3,y-17),(x+s+3,y-17),(x+3,y)],pal[2],pal[0])
    L([(x-1,y),(x+s-1,y-17)],pal[4],2)
    E(x+s-3,y-19,x+s+3,y-15,pal[5],pal[0])
    H(x+s-1,y-17,x+s+1,pal[2])
    H(x-1+s//2,y-9,x+1+s//2,Z)
def dye():
    start(96,77,11)
    sea=['364454','396067','498584','65b5a3','92d0b1','b1debd','def6cb']
    pink=['733357','993566','c74b71','e76785','f78d98','ffafb3','fff5cc']
    blue=['39315e','473d80','4657ab','497cbf','46a5cc','64d0db','ddfcef']
    yellow=['8b3834','bd5a35','e88b3b','ffa941','ffcf5a','ffe481','ffffd8']
    R(8,24,78,70,sea[3],D)
    for yy in range(30,67,4):
        H(9,yy,77,sea[2]);H(9,yy+1,77,sea[4])
    R(9,31,77,37,sea[1]);R(9,38,77,41,sea[2])
    R(9,66,77,69,NE[1])
    for i in (9,17,37,72):
        board(i,33,i+4,69)
        board(i-1,62,i+5,70,(D,NE[1],NE[2],NE[3],NE[5]))
    roof(3,5,84,30,PU,12)
    # eaves curved tips
    for sign,xx in ((1,1),(-1,86)):
        for i in range(8):
            x0=xx+sign*i
            y0=31-max(0,4-round(math.sqrt(i)*1.8))
            V(x0,y0-2,y0+3,D)
            X(x0,y0-1,PU[4]);X(x0,y0,PU[1]);X(x0,y0+1,J);X(x0,y0+2,M)
        E(xx-1,24,xx+1,27,Z,D)
    # ridge tile carved ends 
    for a in (13,74):
        E(a-2,1,a+2,6,PU[4],D)
        H(a-1,2,a+1,PU[6]);X(a,4,PU[1])
    # entry awning
    R(19,42,39,69,D)
    R(21,46,37,68,SO)
    for i in (21,25,29,33,37):
        V(i,49,68,W);V(i+1,49,68,M)
    H(20,65,38,M)
    H(21,66,37,W)
    steps(29,69,13)
    for x0 in (16,39):
        board(x0,37,x0+3,68)
    board(14,36,44,40)
    cloth(19,40,10,16,blue)
    cloth(30,40,10,16,blue)
    E(24,44,34,53,K)
    E(26,43,33,50,blue[3])
    V(29,43,55,D);X(31,47,K);X(26,43,K)
    # curved ornamental crest displaying spinning bobbin
    P([(9,34),(13,28),(22,22),(25,18),(33,18),(36,22),(45,27),(49,34)],PU[0],D)
    P([(13,33),(21,28),(26,23),(33,23),(37,27),(44,33)],sea[1],J)
    for a in (-1,1):
        for dy,col in enumerate((D,PU[5],PU[2],PU[1],D)):
            L([(29,14+dy),(29+a*4,15+dy),(29+a*10,21+dy),(29+a*16,24+dy),(29+a*20,24+dy)],col)
    E(21,20,37,36,M,D)
    E(22,21,36,35,Z);E(23,22,35,34,sea[1],SO)
    # reel of yarn
    E(24,24,34,33,pink[1],D);E(25,25,33,32,pink[3])
    L([(25,27),(31,31),(34,31)],pink[5])
    L([(26,26),(32,30)],pink[5])
    L([(27,26),(32,29)],pink[1])
    L([(28,24),(26,27),(25,30)],pink[6])
    L([(30,26),(33,22)],K)
    L([(31,27),(35,25)],Z)
    L([(28,31),(29,33),(34,33),(35,32)],pink[4])
    # rack
    pane(47,43,20,13)
    for i in (47,87):
        board(i,32,i+3,70)
        for k in (34,36):H(i,k,i+3,Z)
    board(44,34,93,37)
    for i in (47,87):
        for j in (0,1):
            L([(i+j,34),(i+j+2,37)],Z)
    cloth(51,35,12,24,yellow,1)
    cloth(63,35,12,28,pink,3)
    cloth(75,35,12,22,blue,2)
    # dye vat and stirrer
    keg(75,74,11,9,True)
    E(69,63,81,65,PU[3]); H(70,64,74,PU[5]);H(78,64,80,PU[5])
    L([(78,64),(84,54)],D,3);L([(77,64),(83,54)],T,1)
    # silk basket
    silkroll(9,70,yellow,-5);silkroll(11,70,pink,0);silkroll(13,71,AZ,4)
    for i in range(10):
        w=7+i//5
        H(11-w,73-i,11+w,D)
        if i>0:H(12-w,73-i,10+w,T if i%2 else W)
        if i>0:H(12-w,73-i,12, Z if i%2 else M)
    for i in range(5,18,4):
        V(i,65,72,M)
    pot(46,73,4)
    green(90,71,5,9,2)
    lantern(11,36)
    ivy(65,4,8,7)
    ivy(78,28,5,5)
dye()
end('dye')

def awning(x,y,n=9):
    # canvas awning
    gold=[W,'b3552d','e38025','ffa52a','ffbc35','ffd950','ffea81']
    white=[SO,'b5775d','dfab7f','fbd596','ffe8b1','fff6cf','fffde8']
    for i in range(-n//2+1,n//2+1):
        col=gold if i%2==0 else white
        for j in range(16):
            u=y+j
            a=x+round((5+j/7.5)*(i-.5))
            b=x+round((5+j/7.5)*(i+.5))-1
            r=5
            if j<2:r=0
            elif j==2:r=4
            elif j==3:r=6
            elif j<7:r=5
            elif j<12:r=4
            elif j<14:r=5
            elif j==14:r=6
            else:r=2
            H(a,u,b,col[r])
            if j>=2:
                X(a,u,col[max(1,r-1)])
                X(b,u,col[max(1,r-1)] if i>0 else col[r])
            if i==-4:X(a-1,u,D)
            if i==4:X(b+1,u,D)
        a=x+7*i
        E(a-4,y+12,a+3,y+21,col[2],D)
        R(a-3,y+12,a+2,y+18,col[3]); H(a-2,y+19,a+1,col[3])
        H(a-3,y+12,a+2,col[4]);H(a-3,y+13,a+2,col[5]);H(a-3,y+14,a+2,col[5])
        H(a-3,y+15,a+2,col[2]);H(a-3,y+16,a+2,col[4])
        V(a-3,y+17,y+18,col[2]);H(a-1,y+20,a,col[1])
    H(x-21,y+1,x+20,J)
    # top ridge poles 
    for a in (x-23,x+22):
        R(a-1,y-1,a+1,y+2,T,D);X(a,y,J)
def sprout(x,y):
    # seed mark
    E(x-8,y-7,x+8,y+7,J,D)
    E(x-7,y-6,x+7,y+6,K)
    E(x-6,y-5,x+6,y+5,SO)
    P([(x,y+1),(x+1,y-2),(x+4,y-3),(x+3,y),(x+1,y+1)],G[3])
    H(x+2,y-2,x+4,G[5]);X(x+1,y-1,G[4])
    P([(x-1,y+1),(x-4,y+1),(x-5,y-2),(x-2,y-2)],G[3])
    H(x-4,y-2,x-3,G[5])
    V(x,y,y+3,G[4]);H(x-3,y+3,x+3,J)
    X(x-4,y-1,G[5]);X(x+3,y-1,G[4]);X(x,y+2,G[5]);X(x-7,y,Z);X(x+7,y,Z)
def sack(x,y):
    E(x-7,y-13,x+7,y,NE[3],D)
    E(x-6,y-13,x+4,y-2,NE[4]);E(x-5,y-11,x+1,y-2,NE[5])
    E(x-6,y-16,x+6,y-10,NE[4],D)
    E(x-5,y-15,x+5,y-12,NE[1])
    for i in range(12):
        a,b=x+rand(-4,4),y+rand(-16,-13)
        H(a,b,a+1,NE[3]);X(a,b-1,pick((NE[4],NE[5],NE[6])))
    H(x-3,y-11,x+3,NE[6])
    V(x,y-6,y-3,G[1]);H(x-2,y-6,x+1,G[2])
    H(x-2,y-7,x-1,G[3]);H(x+1,y-7,x+2,G[2]);H(x+1,y-8,x+3,G[3])
def stalk(x,y,t):
    L([(x,y),(x+t,y-15)],W,2)
    L([(x-1,y),(x+t-1,y-15)],J)
    for k in range(3):
        a=x+round(t*(10+2*k)/15)
        b=y-10-2*k
        for s in (-1,1):
            H(a-1,b,a+1,T);X(a+s,b-1,Z)
    V(x+t,y-17,y-15,K)
def market():
    start(72,55,2)
    # back of the stall
    R(10,11,60,48,W,D)
    for x in range(11,60,6):
        V(x,17,46,SO);V(x+1,17,46,M)
    R(11,17,59,25,SO)
    for i in range(3):
        H(12+12*i,27+i%2,21+12*i,M)
    H(13,25,56,D)
    board(9,24,61,26)
    for i in (0,1):
        for j in (0,1):
            L([(13+45*i,25+j),(18+35*i,30+j)],M if j==0 else T)
    for i in (8,58):
        board(i,11,i+4,50)
        board(i-1,45,i+5,50)
    # trestle
    for i in range(3):
        board(10,37+i*4,61,41+i*4)
    for i in (10,26,43,57):
        board(i,39,i+4,50)
        X(i+2,41,D);X(i+2,47,D)
    board(7,35,64,39)
    awning(36,1)
    sprout(36,12)
    # produce crates
    for base in (18,35,52):
        R(base-8,32,base+8,40,W,D)
        V(base-7,33,38,J)
    for i in (46,50,53,55,57):
        stalk(i,40,rand(-4,4))
    for j in range(2):
        for i in range(2+j):
            x=16+i*5-j*2;y=30+j*4
            E(x-3,y-3,x+3,y+3,RO[2],RO[0])
            E(x-2,y-2,x+2,y+1,RO[3])
            H(x-1,y-1,x,Z)
            H(x-1,y-3,x+2,G[1]);H(x,y-4,x+2,G[3])
    for j in range(3):
        for i in range(3):
            x=30+i*4+j%2*2;y=29+j*3
            E(x-2,y-2,x+2,y+2,'54559f','3c325e')
            H(x-1,y-1,x,'acbeed')
            X(x+1,y,'6f84dc')
    for base in (18,35,52):
        board(base-8,36,base+8,41);H(base-5,39,base, W)
        R(base-2,37,base+2,41,K,NE[2]);X(base,39,W)
    sack(7,53)
    # herb planter 
    R(59,44,69,50,W,D)
    H(60,45,68,T);H(60,47,68,T);H(60,49,68,T)
    green(65,45,6,8,1)
    green(61,52,5,4,3)
market()
end('market')
