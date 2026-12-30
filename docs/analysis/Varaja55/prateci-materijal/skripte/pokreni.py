"""Pokreće deo testova za svaku navedenu grešku, najviše 4 odjednom, svaku sa sopstvenom test bazom.

primer: python pokreni.py unit "FullyQualifiedName~Payment.Tests.Unit" 0,1,2,3+23
"""
import subprocess,os,sys,re,concurrent.futures as cf,time
DLL='mut/backend/Modules/Payment/Payment.Tests/bin/Debug/net10.0/Payment.Tests.dll'
def go(m,filt,tag):
    env=dict(os.environ,MUTANT=str(m),EXPLORER_TEST_DATABASE=f'Host=localhost;Port=5432;Database=explorer-mutation-{m.replace('+','-')};Username=postgres;Password=admin')
    t=time.time()
    o=subprocess.run(['dotnet','test',DLL,'--filter',filt],env=env,capture_output=True,text=True,encoding='utf-8',errors='replace').stdout
    open(f'log-{tag}-{m}.txt','w',encoding='utf-8').write(o)
    s=re.search(r'Failed: +(\d+), Passed: +(\d+)',o)
    return m,(int(s[1]),int(s[2])) if s else None,re.findall(r'^\s+Failed (\S+)',o,re.M),round(time.time()-t)
def batch(ms,filt,tag,w=4):
    surv=[]
    with cf.ThreadPoolExecutor(w) as ex:
        for m,c,f,t in ex.map(lambda m:go(m,filt,tag),ms):
            print(tag,m,'ERROR' if c is None else 'killed' if c[0] else 'survived',c,f'{t}s',[x.split('.')[-1] for x in f][:6],flush=True)
            if c and not c[0]: surv.append(m)
    return surv
if __name__=='__main__':
    tag,filt=sys.argv[1:3]; ms=sys.argv[3].split(',')
    print('SURVIVORS',','.join(map(str,batch(ms,filt,tag))))
