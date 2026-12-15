"""Generate original offline mono PCM game cues; no source recordings or dependencies."""
from pathlib import Path
import math, wave, struct
RATE=24000
TAU=2*math.pi
OUT=Path(__file__).resolve().parents[1]/'Assets/TramIO/Resources/Audio'
OUT.mkdir(parents=True,exist_ok=True)
def tone(f,t): return math.sin(TAU*f*t)
def rolling(t):
    return .24*tone(48,t)+.12*tone(96,t)+.06*tone(144,t)+.045*tone(240,t)*(1+.5*tone(12,t))+.025*tone(480,t)*(1+.5*tone(8,t))
def bell(t):
    return min(1,t/.004)*(.42*tone(980,t)*math.exp(-t*7)+.21*tone(1517,t)*math.exp(-t*10)+.11*tone(2080,t)*math.exp(-t*15))
def capture(t):
    return .35*tone(460,t)*math.exp(-t*6)+(.25*tone(690,t-.075)*math.exp(-(t-.075)*6) if t>=.075 else 0)+(.20*tone(920,t-.15)*math.exp(-(t-.15)*7) if t>=.15 else 0)
def pickup(t): return .40*math.sin(TAU*(480*t+730*t*t))*math.exp(-t*7)+.08*tone(1200,t)*math.exp(-t*9)
def loss(t): return .44*math.sin(TAU*(330*t-190*t*t))*math.exp(-t*4)+.10*tone(109,t)*math.exp(-t*5)
def win(t):
    notes=(523.25,659.25,783.99,1046.5);value=0
    for i,f in enumerate(notes):
        a=t-i*.12
        if a>=0: value+=.22*tone(f,a)*min(1,a/.008)*math.exp(-a*5)
    return value
for name,duration,fn in [('rolling',2,rolling),('bell',.65,bell),('capture',.55,capture),('pickup',.45,pickup),('loss',.75,loss),('win',1.05,win)]:
    count=round(RATE*duration);frames=[]
    for i in range(count):
        t=i/RATE;env=1 if name=='rolling' else min(1,i/(RATE*.008),(count-1-i)/(RATE*.035))
        frames.append(round(max(-.95,min(.95,fn(t)*env))*32767))
    with wave.open(str(OUT/(name+'.wav')),'wb') as w:
        w.setparams((1,2,RATE,count,'NONE','not compressed'));w.writeframes(struct.pack('<'+'h'*count,*frames))
