# Verificación del espejo bidireccional GitHub <-> GitLab

Proyecto: Páginas Amarillas de la empresa Capgemini.

- GitHub (principal): `BENDER35/paginas-amarillas-capgemini`
- GitLab (espejo): `BENDER_5000/paginas-amarillas-capgemini`

## Mecanismos configurados

1. **GitHub → GitLab:** workflow `Mirror GitHub -> GitLab` (`.github/workflows/mirror-a-gitlab.yml`) hace `git push --mirror` en cada push/borrado, usando el secreto `GITLAB_MIRROR_TOKEN` (token de proyecto de GitLab, scopes `api` + `write_repository`, creado para este espejo).
2. **GitLab → GitHub:** job `mirror-a-github` de `.gitlab-ci.yml` (variable de CI `GITHUB_TOKEN`), reforzado por el job programado **«Espejo GitLab -> GitHub (programado)»** cada 15 minutos (`.github/workflows/espejo-gitlab-a-github-programado.yml`), que solo refleja referencias en las que GitLab va por delante (fast-forward) y ante divergencias no toca nada.
3. **Rescate manual:** `scripts/mirror_sync.sh` (solo fast-forward; si hay divergencia avisa y no toca nada).

Empujar referencias no crea commits nuevos, así que ambos sentidos terminan sin bucles: el segundo en llegar encuentra los mismos SHA.

## Pruebas realizadas

_(Pendiente de completar tras crear los repositorios y configurar los tokens.)_

## Resultado de la verificación

_(Pendiente.)_

<!-- Prueba GitLab->GitHub: este comentario se añadió con un commit directo en GitLab (13-12-2026). Si aparece en GitHub, el espejo GL->GH funciona. -->
