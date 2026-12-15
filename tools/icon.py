from PIL import Image,ImageDraw
from pathlib import Path
src=Path('Assets')
p=Image.new('RGBA',(64,64))
d=ImageDraw.Draw(p)
for k,c in enumerate(['#462e35','#e9a155','#ffdd8e','#235456','#47b9ad']):
 b=1+k*2
 d.rounded_rectangle((b,b,63-b,63-b),radius=15-k*2,fill=c)
for y in range(35,55):
 d.line((10,y,53,y),fill=('#7bd0be' if y<40 else '#a9e3be' if y<46 else '#fff2bc'))
def star(x,y):d.line((x-2,y,x+2,y),'#ffed91');d.line((x,y-2,x,y+2),'#ffed91')
star(17,18);star(47,24)
bell=Image.open(src/'Resources/Art/bell.png').convert('RGBA').resize((42,42),Image.Resampling.NEAREST)
p.alpha_composite(bell,(11,11))
p.resize((512,512),Image.Resampling.NEAREST).save(src/'BrinebellIcon.png')

