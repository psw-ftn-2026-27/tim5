"""Ispisuje sve rute kontrolera koje primaju ID, po modulima. Pokrece se iz korena repozitorijuma:

    python docs/analysis/stanoje31/skripte/popis-ruta.py
"""
import glob
import re

ukupno = 0
for modul in sorted(glob.glob('backend/Modules/*')):
    rute = []
    for putanja in sorted(glob.glob(f'{modul}/*.Api/*Controller.cs')):
        kod = open(putanja, encoding='utf-8').read()
        osnova = re.search(r'\[Route\("([^"]*)', kod)
        osnova = osnova[1] if osnova else ''
        uloge = ' '.join(sorted(set(re.findall(r'\[Authorize[^\]]*\]|\[AllowAnonymous\]', kod))))
        for metoda, ruta in re.findall(r'\[Http(\w+)(?:\("([^"]*)"[^\]]*\))?\]', kod):
            puna = ruta if ruta.startswith('/') else f'{osnova}/{ruta}'
            if ':guid}' in puna:
                rute.append(f'  {metoda.upper():6} {puna}  {uloge}')
    if rute:
        ukupno += len(rute)
        print(re.split(r'[\\/]', modul)[-1], len(rute), *rute, sep='\n')
print('Ukupno', ukupno)
