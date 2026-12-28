#!/usr/bin/env bash
# Proba kvarom: privremeno kvari dva pravila u proizvodnom kodu, pokreće testove i vraća kod.
# Dobar test mora da padne na kvar koji štiti. Pokreće se iz korena repozitorijuma, nad čistim
# radnim stablom, na grani na kojoj su novi testovi (platforma/stabilnost-testova).
#   1. JobExecutionService: SaveChangesAsync se pomera pre poziva rukovaoca posla.
#   2. DatabaseHealthCheck: kada baza nije dostupna, vraća Healthy umesto Unhealthy.
set -u
cd backend || exit 1
f1=Shared/Shared.Jobs/Core/JobExecution/JobExecutionService.cs
f2=Host.Api/DatabaseHealthCheck.cs
python - "$f1" "$f2" <<'PY'
import sys
p = sys.argv[1]; s = open(p, encoding='utf-8').read()
a = "        await _jobHandlers.Single(handler => handler.Kind == kind).ExecuteAsync(subjectId);\n        await _unitOfWork.SaveChangesAsync();\n    }"
b = "        await _unitOfWork.SaveChangesAsync();\n        await _jobHandlers.Single(handler => handler.Kind == kind).ExecuteAsync(subjectId);\n    }"
assert a in s; open(p, 'w', encoding='utf-8', newline='').write(s.replace(a, b, 1))
p = sys.argv[2]; s = open(p, encoding='utf-8').read()
a = "            return HealthCheckResult.Unhealthy();"
assert a in s; open(p, 'w', encoding='utf-8', newline='').write(s.replace(a, "            return HealthCheckResult.Healthy();", 1))
PY
dotnet build -v q --nologo | tail -1
dotnet test --no-build --nologo Shared/Shared.Jobs.Tests | grep -E "Passed!|Failed!|^\s+Failed "
dotnet test --no-build --nologo Host.Tests | grep -E "Passed!|Failed!|^\s+Failed "
git checkout -- "$f1" "$f2"
git status --porcelain
