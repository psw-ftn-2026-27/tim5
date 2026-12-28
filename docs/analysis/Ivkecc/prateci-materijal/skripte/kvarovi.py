"""Unosi 15 kvarova, jedan po jedan, i za svaki pokreće sve testove modula Games.

Radi u privremenom direktorijumu, nad klonom commita b2df14b, pa ne menja radni direktorijum.
Traži .NET SDK, psql i lokalni PostgreSQL sa razvojnom lozinkom iz projekta; test baze briše na kraju.
Pokretanje: python3 kvarovi.py [broj paralelnih kopija] [oznake kvarova, npr. 01 08 CONTROL]
"""
import subprocess, sys, os, shutil, tempfile, time, xml.etree.ElementTree as ET
from concurrent.futures import ThreadPoolExecutor
R=subprocess.run(['git','rev-parse','--show-toplevel'],cwd=os.path.dirname(os.path.abspath(__file__)),capture_output=True,text=True,check=True).stdout.strip()
S=os.path.realpath(tempfile.mkdtemp());  # MSBuild ne podnosi simbolički link /var na macOS-u
W=int(sys.argv[1]) if len(sys.argv)>1 else 4
subprocess.run(['git','clone','-q',R,S+'/mut'],check=True); subprocess.run(['git','checkout','-q','b2df14b'],cwd=S+'/mut',check=True)
G='backend/Modules/Games/'
D=G+'Games.Domain/'; HR=D+'HuntRaces/HuntRace.cs'; GO=D+'PlayerProgresses/Goal.cs'
SV=G+'Games.Application/GoalSetting/GoalSettingService.cs'; J='GoalExpiryJobHandler.GoalExpiryKind'
def block(cond,msg): return f'        if ({cond})\n        {{\n            throw new DomainException("{msg}");\n        }}\n'
M=[
('01 RegisterTeam: >= MaxTeams -> >',HR,'_teams.Count >= MaxTeams','_teams.Count > MaxTeams'),
('02 Reschedule: no overlap check',D+'HuntRaces/RaceScheduler.cs','        EnsureNoOverlap(racesOfHunt.Where(other => other.Id != race.Id), schedule);\n',''),
('03 Change: start may be in the past',HR,block('schedule.StartsAt <= now','A race must start in the future.'),''),
('04 Change: maxTeams < Count -> <=',HR,'maxTeams < _teams.Count','maxTeams <= _teams.Count'),
('05 Overlaps: touching races overlap',D+'HuntRaces/RaceSchedule.cs','StartsAt < other.EndsAt && other','StartsAt <= other.EndsAt && other'),
('06 RemoveMember: MinBy -> MaxBy',D+'HuntRaces/RaceTeam.cs','MinBy','MaxBy'),
('07 RaceEntry.Join: solo attempt not interrupted',D+'HuntRaces/RaceEntry.cs','race.JoinTeam(code, userId, now);\n        InterruptStartedAttempt(userAttempts);\n','race.JoinTeam(code, userId, now);\n'),
('08 EarnXp: title threshold <= -> <',D+'PlayerProgresses/PlayerProgress.cs','title.XpThreshold <= totalXpAfter','title.XpThreshold < totalXpAfter'),
('09 Advance: gain exactly at deadline not counted',GO,'earnedAt > Deadline','earnedAt >= Deadline'),
('10 Expire: deadline ignored',GO,'if (Status != GoalStatus.Active || now < Deadline)','if (Status != GoalStatus.Active)'),
('11 Goal.Change: no validation',GO,'EnsureActive();\n        Validate(targetValue, deadline, now);\n','EnsureActive();\n'),
('12 SetGoalAsync: expiry job not scheduled',SV,f'        await _jobScheduler.ScheduleJobAsync({J}, goal.Id, goal.Deadline);\n',''),
('13 ChangeGoalAsync: expiry job not moved',SV,f'            await _jobScheduler.ScheduleJobAsync({J}, goalId, goal.Deadline);\n',''),
('14 RemoveGoalAsync: not saved',SV,f'await _jobScheduler.CancelJobAsync({J}, goalId);\n        await _unitOfWork.SaveChangesAsync();\n',f'await _jobScheduler.CancelJobAsync({J}, goalId);\n'),
('15 GetOpenAsync: every team code visible',G+'Games.Infrastructure/Persistence/HuntRaces/HuntRaceReadRepository.cs','team.Members.Any(member => member.UserId == userId) ? team.Code : null','team.Code'),
('CONTROL after restore',None,None,None)]
if sys.argv[2:]: M=[m for m in M if m[0].split()[0] in sys.argv[2:]]
for n,f,a,b in M:
    if f: assert open(f'{S}/mut/{f}').read().count(a)==1,n
def run(w):
    out=[];c=f'{S}/w{w}'
    if not os.path.exists(c): subprocess.run(['cp','-R',f'{S}/mut',c],check=True)
    env=dict(os.environ,EXPLORER_TEST_DATABASE=f'Host=localhost;Port=5432;Database=mutation-w{w};Username=postgres;Password=admin')
    for i,(n,f,a,b) in enumerate(M):
        if i%W!=w: continue
        t=time.time(); subprocess.run(['git','checkout','-q','.'],cwd=c,check=True)
        if f:
            s=open(f'{c}/{f}').read(); open(f'{c}/{f}','w').write(s.replace(a,b))
        diff=subprocess.run(['git','diff','--stat'],cwd=c,capture_output=True,text=True).stdout.strip().split('\n')[-1]
        trx=f'{S}/r{i}.trx'
        if os.path.exists(trx): os.remove(trx)
        p=subprocess.run(['dotnet','test',f'{c}/{G}Games.Tests/Games.Tests.csproj','--nologo','-v','q','-m:2','--disable-build-servers','--logger',f'trx;LogFileName={trx}'],cwd=c,env=env,capture_output=True,text=True)
        r=f'## {n} [{diff}] {time.time()-t:.0f}s\n'
        if not os.path.exists(trx): r+='BUILD/RUN ERROR\n'+p.stdout[-1500:]
        else:
            ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}; root=ET.parse(trx).getroot()
            k=root.find('.//t:Counters',ns); r+=f"passed {k.get('passed')} failed {k.get('failed')} total {k.get('total')}\n"
            for u in root.iterfind('.//t:UnitTestResult[@outcome="Failed"]',ns):
                r+='  FAIL '+u.get('testName')+'\n       '+' '.join(u.find('.//t:Message',ns).text.split())[:220]+'\n'
        subprocess.run(['git','checkout','-q','.'],cwd=c,check=True); out.append((i,r))
    subprocess.run(['psql','-h','localhost','-U','postgres','-qc',f'DROP DATABASE IF EXISTS "mutation-w{w}-games"'],env=dict(os.environ,PGPASSWORD='admin'))
    return out
with ThreadPoolExecutor(W) as e: res=sorted(sum(e.map(run,range(W)),[]))
print('\n'.join(r for _,r in res))
shutil.rmtree(S)
