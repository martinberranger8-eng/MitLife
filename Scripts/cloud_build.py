#!/usr/bin/env python3
"""
Pilote un build iOS via l'API Unity Cloud Build.
1. Récupère ou crée le projet Cloud Build
2. Récupère ou crée le build target iOS
3. Déclenche le build
4. Poll le statut jusqu'à completion
5. Télécharge l'IPA dans Build/MitLife.ipa
"""
import json
import os
import sys
import time
import urllib.request
import urllib.error

BASE = "https://build-api.cloud.unity3d.com/api/v1"
API_KEY = os.environ["UNITY_API_KEY"]
ORG_ID = os.environ.get("ORG_ID", "9072489436278")
REPO_URL = os.environ["REPO_URL"]
BRANCH = os.environ.get("BRANCH", "main")
UNITY_VERSION = os.environ.get("UNITY_VERSION", "6000.3.9f1")
BUNDLE_ID = os.environ.get("BUNDLE_ID", "com.martinberranger.mitlife")
POLL_INTERVAL = int(os.environ.get("POLL_INTERVAL", "60"))
MAX_POLLS = int(os.environ.get("MAX_POLLS", "200"))  # ~3h30 max


def log(msg):
    print(f"[cloud_build] {msg}", flush=True)


def api(method, path, body=None):
    url = BASE + path
    headers = {
        "Authorization": f"Basic {API_KEY}",
        "Content-Type": "application/json",
        "Accept": "application/json",
    }
    data = json.dumps(body).encode() if body is not None else None
    req = urllib.request.Request(url, data=data, headers=headers, method=method)
    try:
        with urllib.request.urlopen(req, timeout=60) as resp:
            content = resp.read().decode()
            return json.loads(content) if content else {}
    except urllib.error.HTTPError as e:
        err = e.read().decode()
        log(f"HTTP {e.code} {method} {path}: {err[:800]}")
        raise


def extract_items(resp):
    """Extrait la liste d'items d'une réponse (paginated ou directe)."""
    if isinstance(resp, list):
        return resp
    if isinstance(resp, dict):
        if "items" in resp and isinstance(resp["items"], list):
            return resp["items"]
        if "projects" in resp and isinstance(resp["projects"], list):
            return resp["projects"]
    return []


def find_or_create_project():
    log("Recherche du projet Cloud Build...")
    resp = api("GET", f"/orgs/{ORG_ID}/projects")
    items = extract_items(resp)
    log(f"Projets existants: {len(items)}")
    for p in items:
        name = (p.get("name") or "").lower()
        log(f"  projet: name={p.get('name')} guid={p.get('guid')} id={p.get('id')} projectid={p.get('projectid')}")
        if name == "mitlife":
            return p

    # Si un seul projet existe, l'utiliser (peu importe le nom)
    if len(items) == 1:
        p = items[0]
        log(f"Projet existant unique utilisé: name={p.get('name')}")
        return p

    # Sinon, créer un projet complet
    log("Création du projet MitLife...")
    body = {
        "name": "MitLife",
        "coppa": False,
        "disabled": False,
        "disableNotifications": False,
        "generateShareLinks": True,
        "buildTimeoutMinutes": 120,
        "settings": {
            "remoteCacheStrategy": "library",
            "cacheCompressionLevel": "1",
            "artifactCompressionLevel": "1",
            "scm": {
                "type": "git",
                "url": REPO_URL,
                "shallowclone": True,
            }
        }
    }
    p = api("POST", f"/orgs/{ORG_ID}/projects", body)
    log(f"Projet créé: {json.dumps(p)[:300]}")
    return p


def find_or_create_build_target(project_id):
    log("Recherche du build target iOS...")
    resp = api("GET", f"/orgs/{ORG_ID}/projects/{project_id}/buildtargets")
    items = extract_items(resp)
    log(f"Build targets existants: {len(items)}")
    for bt in items:
        log(f"  target: name={bt.get('name')} platform={bt.get('platform')} id={bt.get('id')} buildtargetid={bt.get('buildtargetid')}")
        if (bt.get("platform") or "").lower() == "ios":
            return bt

    log("Build target iOS introuvable, création...")
    body = {
        "name": "MitLife-iOS",
        "platform": "ios",
        "targetType": "normal",
        "enabled": True,
        "settings": {
            "scm": {
                "repo": REPO_URL,
                "type": "git",
                "branch": BRANCH,
                "client": "GitHub",
                "isUnityCloudDrive": False,
            },
            "unityVersion": UNITY_VERSION,
            "platform": {
                "bundleId": BUNDLE_ID,
            },
            "advanced": {
                "xcode": {
                    "useArchiveAndExport": True,
                }
            },
        },
    }
    bt = api("POST", f"/orgs/{ORG_ID}/projects/{project_id}/buildtargets", body)
    tid = bt.get("id") or bt.get("buildtargetid")
    log(f"Build target créé: id={tid} name={bt.get('name')}")
    return bt


def start_build(project_id, target_id):
    log("Déclenchement du build...")
    body = {"clean": True}
    resp = api("POST", f"/orgs/{ORG_ID}/projects/{project_id}/buildtargets/{target_id}/builds", body)
    # La réponse contient le numéro du build
    number = None
    if isinstance(resp, dict):
        number = resp.get("number") or resp.get("buildnumber")
        if number is None and "builds" in resp and isinstance(resp["builds"], list):
            if resp["builds"]:
                number = resp["builds"][0].get("number")
    log(f"Build déclenché, réponse: {json.dumps(resp)[:300]}")
    if number is None:
        log("Impossible de récupérer le numéro du build — liste des builds récents:")
        resp2 = api("GET", f"/orgs/{ORG_ID}/projects/{project_id}/buildtargets/{target_id}/builds?per_page=5")
        items = extract_items(resp2)
        for b in items:
            log(f"  build #{b.get('number')} status={b.get('status')}")
        if items:
            number = items[0].get("number")
    if number is None:
        raise RuntimeError("Numéro de build introuvable")
    log(f"Build #{number}")
    return number


def poll_build(project_id, target_id, number):
    for i in range(MAX_POLLS):
        resp = api("GET", f"/orgs/{ORG_ID}/projects/{project_id}/buildtargets/{target_id}/builds/{number}")
        status = resp.get("status", "unknown")
        log(f"Poll {i+1}/{MAX_POLLS}: build #{number} status={status}")
        if status in ("succeeded", "success", "complete", "completed"):
            log("Build réussi !")
            return resp
        if status in ("failed", "error", "cancelled", "canceled", "aborted"):
            log("Build échoué. Récupération du log...")
            try:
                log_resp = api("GET", f"/orgs/{ORG_ID}/projects/{project_id}/buildtargets/{target_id}/builds/{number}/log")
                log_text = json.dumps(log_resp) if not isinstance(log_resp, str) else log_resp
                log(f"Log (tronqué): {log_text[-2000:]}")
            except Exception as e:
                log(f"Impossible de récupérer le log: {e}")
            raise RuntimeError(f"Build {number} échoué (status={status})")
        time.sleep(POLL_INTERVAL)
    raise RuntimeError(f"Build {number} n'a pas terminé après {MAX_POLLS} polls")


def list_artifacts(project_id, target_id, number):
    log("Liste des artifacts...")
    resp = api("GET", f"/orgs/{ORG_ID}/projects/{project_id}/buildtargets/{target_id}/builds/{number}/artifacts")
    items = extract_items(resp)
    if not items and isinstance(resp, dict):
        items = resp.get("artifacts", [])
    log(f"Artifacts: {json.dumps(resp)[:500]}")
    return items


def download_artifact(project_id, target_id, number, filename, dest):
    url = f"{BASE}/orgs/{ORG_ID}/projects/{project_id}/buildtargets/{target_id}/builds/{number}/download/{filename}"
    headers = {"Authorization": f"Basic {API_KEY}", "Accept": "application/octet-stream"}
    req = urllib.request.Request(url, headers=headers)
    log(f"Téléchargement de {filename}...")
    try:
        resp = urllib.request.urlopen(req, timeout=120)
        # Peut être un 303 avec body JSON (lien interne)
        if resp.status == 303:
            body = resp.read().decode()
            log(f"Redirect 303, body: {body[:300]}")
            redirect_url = json.loads(body)
            req2 = urllib.request.Request(redirect_url, headers={})
            resp2 = urllib.request.urlopen(req2, timeout=300)
            with open(dest, "wb") as f:
                f.write(resp2.read())
        else:
            with open(dest, "wb") as f:
                f.write(resp.read())
        size = os.path.getsize(dest)
        log(f"IPA téléchargé: {dest} ({size} bytes)")
        return dest
    except urllib.error.HTTPError as e:
        err = e.read().decode()
        log(f"HTTP {e.code} download {filename}: {err[:500]}")
        raise


def main():
    log(f"Org: {ORG_ID} | Repo: {REPO_URL} | Branch: {BRANCH} | Unity: {UNITY_VERSION}")

    os.makedirs("Build", exist_ok=True)

    project = find_or_create_project()
    project_id = project.get("guid") or project.get("id")
    target = find_or_create_build_target(project_id)
    target_id = target.get("id") or target.get("buildtargetid")
    number = start_build(project_id, target_id)
    poll_build(project_id, target_id, number)

    # Télécharger l'IPA
    ipa_name = "MitLife.ipa"
    dest = os.path.join("Build", ipa_name)
    try:
        download_artifact(project_id, target_id, number, ipa_name, dest)
        log(f"SUCCESS: IPA à {dest}")
    except Exception as e:
        log(f"Téléchargement direct échoué: {e}")
        log("Recherche de l'IPA dans les artifacts...")
        items = list_artifacts(project_id, target_id, number)
        for item in items:
            fname = item.get("filename") or item.get("name") or ""
            if fname.endswith(".ipa"):
                log(f"IPA trouvé dans les artifacts: {fname}")
                download_artifact(project_id, target_id, number, fname, dest)
                log(f"SUCCESS: IPA à {dest}")
                return
        raise RuntimeError("Impossible de trouver/télécharger l'IPA")


if __name__ == "__main__":
    try:
        main()
    except Exception as e:
        log(f"ERREUR: {e}")
        sys.exit(1)
