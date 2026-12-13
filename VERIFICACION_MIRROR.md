# Verificación del espejo bidireccional GitHub <-> GitLab

Proyecto: Páginas Amarillas de la empresa Capgemini.

- GitHub (principal): `BENDER35/paginas-amarillas-capgemini`
- GitLab (espejo): `BENDER_5000/paginas-amarillas-capgemini`

## Mecanismos configurados

1. **GitHub → GitLab:** workflow `Mirror GitHub -> GitLab` (`.github/workflows/mirror-a-gitlab.yml`) hace `git push --mirror` en cada push/borrado, usando el secreto `GITLAB_MIRROR_TOKEN` (token de proyecto de GitLab, scopes `api` + `write_repository`, creado para este espejo el 13-12-2026, válido hasta el 2027-12-13).
2. **GitLab → GitHub:** job `mirror-a-github` de `.gitlab-ci.yml` (variable de CI `GITHUB_TOKEN`, enmascarada), reforzado por el job programado **«Espejo GitLab -> GitHub (programado)»** cada 15 minutos (`.github/workflows/espejo-gitlab-a-github-programado.yml`), que solo refleja referencias en las que GitLab va por delante (fast-forward) y ante divergencias no toca nada.
3. **Rescate manual:** `scripts/mirror_sync.sh` (solo fast-forward; si hay divergencia avisa y no toca nada).

Empujar referencias no crea commits nuevos, así que ambos sentidos terminan sin bucles: el segundo en llegar encuentra los mismos SHA.

## Pruebas realizadas (13-12-2026)

- **GitHub → GitLab:** se hizo un push normal a GitHub (`b36039f`, «Documentar la prueba del ZIP de release»). El workflow `Mirror GitHub -> GitLab` (run 49092441702) terminó en verde y `git ls-remote` mostró el mismo SHA `b36039f` en GitHub y en GitLab.
- **GitLab → GitHub:** se añadió el comentario HTML del final de este archivo con un commit creado **directamente en GitLab** (`4123d91`, vía API, proyecto `BENDER_5000/paginas-amarillas-capgemini`), sin tocar GitHub. Se lanzó manualmente el workflow programado «Espejo GitLab -> GitHub (programado)» (run 49092508373): detectó «GitLab por delante en refs/heads/main» y reflejó el commit en GitHub (`b36039f..4123d91`). Después, `git ls-remote` mostró el mismo SHA `4123d91` en ambos lados y el comentario aparece en GitHub.
- **CI en GitHub:** workflow `Probar (Java + .NET)` en verde en `main` (runs 49092335776 y 49092441714).
- **CI en GitLab:** los pipelines #1 y #2 fallaron con `ci_quota_exceeded` (cuota de minutos de GitLab CI agotada). No es un fallo del código: los jobs `test-java`, `test-dotnet` y `mirror-a-github` están definidos y funcionarán cuando haya minutos. Mientras tanto, el espejo GitLab → GitHub queda cubierto por el job programado de GitHub Actions y, en local, por `scripts/mirror_sync.sh`.

## Resultado de la verificación (13-12-2026)

- **GitHub → GitLab: ✅ FUNCIONA.** Workflow `Mirror GitHub -> GitLab` en verde y mismo SHA en ambos lados.
- **GitLab → GitHub: ✅ FUNCIONA.** Commit directo en GitLab reflejado en GitHub por el job programado; mismo SHA (`4123d91…`) y contenido idéntico en ambos lados.
- **CI en GitHub: ✅** workflow `Probar (Java + .NET)` en verde.
- **Tokens:** secreto `GITLAB_MIRROR_TOKEN` en GitHub (token de proyecto de GitLab, scopes `api` + `write_repository`, válido hasta el 2027-12-13) y variable `GITHUB_TOKEN` enmascarada en GitLab CI.
- **Incidencia esperada:** cuota de GitLab CI agotada (`ci_quota_exceeded`); cubierta por el job programado y por el script de rescate.

<!-- Prueba GitLab->GitHub: este comentario se añadió con un commit directo en GitLab (13-12-2026). Si aparece en GitHub, el espejo GL->GH funciona. -->
