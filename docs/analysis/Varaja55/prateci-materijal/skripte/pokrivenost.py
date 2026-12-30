"""Sabira pokrivenost linija za datoteke kupovine iz cov/*/coverage.cobertura.xml."""
import xml.etree.ElementTree as E,glob,collections
r=E.parse(glob.glob('cov/*/coverage.cobertura.xml')[0]).getroot()
d=collections.defaultdict(dict)
for c in r.iter('class'):
    f=c.get('filename').replace('\\','/')
    for l in c.findall('lines/line'):
        n=int(l.get('number')); d[f][n]=max(d[f].get(n,0),int(l.get('hits')))
want=['ShoppingService.cs','ShoppingQueries.cs','ShoppingCart.cs','BenefitCalculator.cs','EarningsSplitter.cs','EarningEntry.cs','/Coupon.cs','/GiftCard.cs','/Wallet.cs','OrderItem.cs']
T=C=0
for f,l in sorted(d.items()):
    if 'Payment' in f and any(f.endswith(w) for w in want):
        c=sum(h>0 for h in l.values());T+=len(l);C+=c
        print(f.split('/')[-1],f'{c}/{len(l)}',[n for n,h in l.items() if h==0])
print('area',C,T,round(100*C/T,1))
