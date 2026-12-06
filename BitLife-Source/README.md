# BitLife (Apollo 16) — Projet source récupéré

Projet Unity issu de la rétro-ingénierie de l'IPA `com.wtfapps.apollo16-3.28.0`.
Tous les fichiers bruts (IPA, binaire IL2CPP, metadata, assets) sont sauvegardés sur Dropbox dans
`/Retro_Engeneiring/Apollo16/archive/`.

## Qu'est-ce qu'on a récupéré

| Élément | Quantité | Localisation |
|---|---|---|
| **Classes C# du jeu** (`Assembly-CSharp.dll`) | 9 892 types, ~65 000 méthodes | `Assets/Scripts/` |
| **Données du jeu** (TextAssets JSON) | 1 190 fichiers (45 Mo) | `Assets/Resources/GameData/` |
| **Namespaces** | 130 (`Game`, `BitLife.UI`, `Genesis`, `Backend`, `CandyBusiness`, `Tracking`...) | `Assets/Scripts/` |
| **Systèmes du jeu** | GameSystems, Seasons, Ribbon, UI, Backend, Genesis BluePrints, MiniGames... | voir ci-dessous |

## Structure

```
BitLife-Source/
├── Assets/
│   ├── Scripts/                      # 9 892 classes C# (1 fichier = 1 classe)
│   │   ├── Game/                     # Systèmes de jeu, saisons, scénarios
│   │   ├── BitLife.UI/               # Interface utilisateur
│   │   ├── Genesis/                  # Moteur Genesis (BluePrints, Entities, Services)
│   │   ├── Backend/                  # Backend, authentification, code
│   │   ├── CandyBusiness/            # Monétisation, publicités
│   │   ├── Tracking/                 # Analytics
│   │   ├── _global/                  # Types sans namespace (enums, scénarios)
│   │   └── GlobalUsings.cs           # Usings globales
│   ├── Resources/GameData/           # 1 190 JSON de données du jeu
│   └── Assembly-CSharp.asmdef        # Assembly Unity
├── ProjectSettings/                  # Version Unity 6000.3.9f1
├── Packages/manifest.json            # Packages Unity
└── .github/workflows/build.yml       # Build iOS/Android via GitHub Actions
```

## Ce qui est récupéré vs ce qui n'est pas

**Récupéré en intégralité :**
- Tous les noms de classes, namespaces, champs, propriétés, méthodes (signatures), attributs, constantes, énumérations
- Tous les RVA (adresses du code machine dans le binaire)
- Toutes les données du jeu (JSON)

**Non récupéré (limite fondamentale IL2CPP) :**
- Le **corps** des méthodes : dans une build IL2CPP, le C# est compilé en C++ natif (arm64).
  Les outils (Il2CppDumper, Cpp2IL) ne peuvent pas reconvertir le code machine en C# source.
  Les corps des méthodes sont donc vides et marqués `throw new NotImplementedException()`.

## Comment modifier

1. **Ouvrir** le projet dans Unity 6000.3.9f1 (la même version que le jeu).
2. **Ajouter/supprimer une fonction** : éditez les fichiers `.cs` dans `Assets/Scripts/`.
   Chaque classe est dans son propre fichier, organisée par namespace.
3. **Implémenter** une méthode : remplacez `throw new NotImplementedException()` par le code voulu.
4. **Modifier les données** : les JSON sont dans `Assets/Resources/GameData/`.

## Recompilation (GitHub Actions)

Le workflow `.github/workflows/build.yml` builde en **iOS (IL2CPP)** et **Android (IL2CPP)**.
Il faut définbir les secrets `UNITY_EMAIL` et `UNITY_PASSWORD` (licence Unity active).

## Notes techniques

- **Outil** : Il2CppDumper (fork Kyouzo, support Unity 6 / metadata v39) sur le Mach-O `UnityFramework` + `global-metadata.dat`.
- **Version Unity** : 6000.3.9f1
- **Bundle** : `com.wtfapps.apollo16`, nom d'affichage « BitLife », version 3.28.0
