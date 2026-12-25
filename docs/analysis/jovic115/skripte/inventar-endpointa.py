# Inventar endpointa: za svaki kontroler ispisuje rutu, [Authorize]/[AllowAnonymous] na klasi
# i na akciji, HTTP glagol i putanju akcije, i da li akcija čita identitet sa User.GetUserId().
# Pokreće se iz korena repozitorijuma: python docs/analysis/jovic115/skripte/inventar-endpointa.py
# Rezultat je polazna tabela za ručnu proveru vlasništva, ne zamena za nju.
import glob
import re

files = sorted(
    glob.glob('backend/Modules/*/*.Api/*Controller.cs')
    + glob.glob('backend/Modules/Identity/Identity/Api/*Controller.cs')
    + glob.glob('backend/Shared/*/Api/*Controller.cs')
)

for f in files:
    s = open(f, encoding='utf-8').read()
    cls = re.search(r'((?:\s*\[[^\]]*\]\s*)*)public (?:sealed )?class (\w+)', s)
    attrs, name = cls.group(1), cls.group(2)
    route = re.search(r'\[Route\("([^"]*)"\)\]', attrs)
    class_auth = re.findall(r'\[(Authorize[^\]]*|AllowAnonymous)\]', attrs)
    print(f"\n## {name}  route={route.group(1) if route else ''}  class={class_auth}")
    for m in re.finditer(r'((?:\s*\[[^\]]*\]\s*)+)public\s+(?:async\s+)?[\w<>\[\],? ]+\s+(\w+)\(([^)]*)\)', s):
        a = m.group(1)
        http = re.findall(r'\[Http(\w+)(?:\("([^"]*)"\))?', a)
        if not http:
            continue
        action_auth = re.findall(r'\[(Authorize[^\]]*|AllowAnonymous)\]', a)
        reads_user = 'GetUserId' in s[m.end():m.end() + 600]
        params = m.group(3).replace('\n', ' ')
        print(f"  {http[0][0].upper():6} {http[0][1]:45} {m.group(2):28} act={action_auth} uid={reads_user} params=({params[:90]})")
