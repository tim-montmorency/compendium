# Cours 10 — Son spatial, interface et rétroaction

*[UI]: Interface utilisateur
*[HRTF]: Fonction de transfert relative à la tête
*[XRI]: XR Interaction Toolkit

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Le son spatial | 30 min | Théorie |
| L'interface virtuelle | 30 min | Théorie |
| Les transitions entre scènes | 25 min | Théorie |
| La persistance | 10 min | Théorie |
| La rétroaction multimodale | 15 min | Théorie |
| Code de la séance | 10 min | Théorie |
| Atelier | 120 min | Labo |
| Hors classe | ≈ 2 h 30 | |

## Le son spatial

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - `AudioSource` : *Spatial Blend* = 1 (3D), *Volume Rolloff* logarithmique, distances min et max; *Doppler Level* à 0 dans la plupart des cas; clips mono
    - Case *Spatialize* : n'a d'effet qu'avec un **plugin de spatialisation** choisi dans `Project Settings > Audio > Spatializer Plugin` (Meta XR Audio, Steam Audio…); sans plugin : panoramique stéréo et atténuation seulement, pas de HRTF — **tester le plugin sur Android** avant la séance
    - Réverbération par zone : `Audio Reverb Zone` ou envoi vers un groupe du mixeur
    - Le son comme guide d'attention (lien avec la S11)
    - *Snapshots* par zone : réutiliser `ZoneEvenement` (kata 1) → `snapshot.TransitionTo(…)` — l'outil écrit en S3 sert enfin à quelque chose
    - Ambiances ambisoniques en mention

## L'interface virtuelle

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Canvas en **World Space**, échelle 0,001 (1 px = 1 mm) : 1000 × 600 px = 1 × 0,6 m
    - Distance de lecture d'environ 1 à 2 m; taille de texte à valider **dans le casque**, jamais à l'écran
    - `EventSystem` avec **XR UI Input Module** (retirer le *Standalone Input Module*); Canvas avec **Tracked Device Graphic Raycaster**
    - *Poke* sur les boutons (*XR Poke Interactor*, interaction UI activée); rayon via le *Near-Far Interactor*
    - Menu au poignet : composant *Hand Menu* (échantillon *Hands Interaction Demo*); panneau qui suit le regard en douceur : `LazyFollow`
    - Jamais d'interface collée au visage
    - UI Toolkit en espace monde (XRI 3.2+) en mention

## Les transitions entre scènes

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - Fondu : quad ou sphère enfant de la caméra avec matériau transparent non éclairé (ou *Full Screen Pass* URP); **le suivi de la tête reste actif** pendant le fondu
    - `SceneManager.LoadSceneAsync(nom, LoadSceneMode.Additive)`; `allowSceneActivation` pour attendre la fin du fondu
    - Scène d'amorce persistante qui contient XR Origin, `EventSystem` et gestionnaires; les scènes de contenu se chargent en additif
    - Piège : deux XR Origin, deux `EventSystem` ou deux `AudioListener` après un chargement
    - Les scènes doivent figurer dans la liste du *Build Profile*

## La persistance

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - `DontDestroyOnLoad`, classe statique, *ScriptableObject* (les changements faits pendant l'exécution ne sont pas sauvegardés dans un build)
    - `PlayerPrefs` (acquis du 301) pour les options de confort

## La rétroaction multimodale

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Main (haptique) + oreille (son) + œil (particules, lumière) sur le même événement — l'équivalent XR du *juice* du 301
    - XRI 3 : `HapticImpulsePlayer` sur chaque contrôleur du rig → `SendHapticImpulse(0.5f, 0.1f)` (amplitude de 0 à 1, durée en secondes)
    - Sans code : composant `SimpleHapticFeedback` (survol, sélection)
    - Brancher le tout sur un même `UnityEvent`

## Code de la séance

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Squelette de `ScreenFader` : `[SerializeField] Renderer voile; float duree;` → coroutine `FonduSortant()` → `LoadSceneAsync` → `FonduEntrant()`
    - `MenuManager` : un `UnityEvent` par bouton, aucune logique dans les boutons eux-mêmes
    - Haptique branchée sur `selectEntered`

## Atelier

*≈ 120 min · labo*

??? note "Notes enseignant"
    - Objectif de l'équipe : avancer la tranche verticale du jalon F2 (S11)
    - Rotation libre sur les blocages; vérifier les *pull requests* qui attendent une revue

## Hors classe

*≈ 2 h 30*

??? note "Notes enseignant"
    - Sa part de la tranche verticale (F2)
    - Entrée de *devlog*
