from pathlib import Path
import numpy as np, wave
sr=22050;bpm=108;beat=60/bpm;dur=32*beat;n=int(dur*sr);song=np.zeros(n)
rng=np.random.default_rng(1994)
def add(start,length,freq,amp,kind):
 a=int(start*sr);l=min(int(length*sr),n-a)
 if l<=0:return
 t=np.arange(l)/sr;env=np.minimum(1,t/.008)*np.exp(-t/(length*.35))
 if kind=='bass':v=np.sin(2*np.pi*freq*t)+.22*np.sin(4*np.pi*freq*t)
 elif kind=='lead':v=np.sin(2*np.pi*freq*t)+.25*np.sin(6*np.pi*freq*t)
 elif kind=='kick':v=np.sin(2*np.pi*(48*t+6*(1-np.exp(-t*35))))
 else:v=rng.uniform(-1,1,l)
 song[a:a+l]+=v*env*amp
# Original eight-bar A minor / F / C / G instrumental loop, no sampled recordings.
roots=[45,45,41,41,48,48,43,43]
for bar,root in enumerate(roots):
 for b in range(4):
  st=(bar*4+b)*beat
  add(st,.24,0,.36,'kick')
  if b%2:add(st,.13,0,.16,'noise')
  for h in [0,.5]:add(st+h*beat,.055,0,.035,'noise')
  add(st,beat*.85,440*2**((root-69)/12),.20,'bass')
 for j,interval in enumerate([12,19,15,24,19,15,22,19]):
  add((bar*4+j*.5)*beat,beat*.72,440*2**((root+interval-69)/12),.07,'lead')
song=np.tanh(song)*.8
# Tiny edge ramps eliminate boundary clicks.
song[:220]*=np.linspace(0,1,220);song[-220:]*=np.linspace(1,0,220)
p=Path('NeonQuarter/Assets/NeonQuarter/Resources/Audio/afterhours.wav')
with wave.open(str(p),'wb') as f:f.setparams((1,2,sr,0,'NONE','not compressed'));f.writeframes((song*32767).astype('<i2').tobytes())
print('Original music:',round(dur,2),'seconds; peak',float(np.max(np.abs(song))))
