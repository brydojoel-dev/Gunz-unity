# Build routes — how to get a real APK without a PC

Re-verified 2026-12-05. Local build in this VM is **not viable** (7.7 GB RAM total,
215 MB free, no GPU, no Unity installed; Editor needs 8 GB minimum / 16 GB recommended).

## Route A — Unity Build Automation (RECOMMENDED)

- Managed cloud builds by Unity, triggered from a GitHub repo.
- Free tier (Mar 2026 DevOps change, per Unity pricing pages checked Dec 2026):
  2 concurrent build units, 200 Windows (Micro) + 100 Linux (Micro) + 100 Mac
  (Standard) build minutes/month, 25 GB storage/org/month, 100 GB egress/month.
  Overages are pay-as-you-go (Micro $0.02/min, Standard Linux $0.06/min, etc.).
- Needs: Unity ID (user creates it, free Personal), project pushed to GitHub,
  Build Automation enabled in the Unity Cloud dashboard, Android target configured.
- No password of the user's is needed by me beyond what he enters himself in the
  Unity dashboard. No credit card required for Personal.
- Pros: lowest setup, native multi-platform, no licence file juggling.
- Cons: free minutes are finite — an Android IL2CPP build can take 20–40 min,
  so ~3–5 builds/month on the free tier. Plan builds, don't spam them.

## Route B — GameCI + GitHub Actions (BACKUP)

- Open-source GameCI actions build Unity in Docker on GitHub-hosted runners.
- Free: GitHub Actions free tier (2,000 min/month on public repos; private repos
  have a smaller free allowance). GameCI itself is free.
- Needs:
  1. Repo `brydojoel-dev/Gunz-unity` (user's GitHub, already connected as
     `brydojoel-dev`). Workflows are scaffolded in `.github/workflows/` here.
  2. Unity licence activation (one-time, user does it):
     - Run `activation.yml` → download the `.alf` file.
     - Upload it at https://license.unity3d.com/manual while signed in with the
       Unity ID → download the `.ulf` licence file.
     - Add GitHub Secrets: `UNITY_LICENSE` (contents of the `.ulf`),
       `UNITY_EMAIL`, `UNITY_PASSWORD` (his Unity account — **he must add these
       himself in GitHub Settings → Secrets; I must not ask for or store his
       Unity password**).
  3. Push → `android-build.yml` runs `game-ci/unity-builder@v4` with
     `unityVersion: 6000.3.30f1`, `targetPlatform: Android`, builds APK/AAB,
     uploads it as a GitHub Actions artifact.
- Caveats: GitHub-hosted runners have ~14 GB free disk; GameCI Unity Docker images
  are very large, so the workflow frees space first. Personal licences are
  rate-limited by Unity — don't run many parallel builds. Build target API 36
  for Play (API 35 OK for sideload APK).
- Pros: no Unity cloud minutes, full control, artifact download link.
- Cons: more setup, licence file dance, Docker image pull is slow on first run.

## Route C — Bigger cloud VM / PC (FALLBACK)

- A PC with 16 GB RAM, or a cloud VM with 16 GB RAM + Unity ID, following
  `UNITY_INSTALL.md`. Normal Unity workflow; fastest iteration once set up.
- Not set up. The user has no PC (stated 2026-12-05). Do not buy/rent anything
  without his explicit approval.

## What the user needs to do next (in order)

1. Create a Unity ID (free) at unity.com — he does this, I can't.
2. Pick Route A or B (recommend A).
3. Route A: enable Build Automation in the Unity Cloud dashboard and point it at
   the GitHub repo once I push this scaffold.
   Route B: run the activation workflow, upload the `.alf`, add the 3 GitHub secrets
   himself.
4. Decide on the $19.99 Quaternius Source pack (Regular tall/slim base) — see
   `CHARACTER_BASE.md`. Not bought, do not buy without his approval.
5. Nothing else is needed from him until M1 is ready to test on his S24 Ultra.

## What I can do without him

- Push this scaffold to a new GitHub repo `brydojoel-dev/Gunz-unity` (GitHub is
  connected; repo creation by the connector failed before with 403, so he may
  need to create the repo in the browser — same as the Godot repo).
- Keep the scaffold building in CI once the licence is in place.
- I cannot create the Unity ID, cannot add his Unity password as a secret, and
  cannot activate a Personal licence on his behalf.
