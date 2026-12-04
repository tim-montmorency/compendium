# Cours 2 — Une application qui vit dans le casque

*[XRI]: XR Interaction Toolkit
*[APK]: Application Android installée directement sur le casque
*[ADB]: Android Debug Bridge
*[MQDH]: Meta Quest Developer Hub

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| XR Origin et échelle | 15 min | Théorie |
| Configuration du projet | 20 min | Théorie |
| Une application autonome | 10 min + 30 min | Théorie + labo |
| Dépannage de configuration | 15 min | Théorie |
| Casse-tête d'experts | 115 min | Labo |
| Synthèse | 15 min | Théorie |
| Classement et GitHub | 20 min | Labo |
| Hors classe | ≈ 2 h | |

## XR Origin et échelle

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - *Prefab* `XR Origin (XR Rig)` des Starter Assets : `XR Origin` → `Camera Offset` → `Main Camera` (+ `Tracked Pose Driver (Input System)`), contrôleurs gauche et droit, locomotion
    - *Tracking Origin Mode* : `Floor` (debout, hauteur réelle) · `Device` (assis, hauteur donnée par *Camera Y Offset*) · `Not Specified` (le casque décide)
    - 1 unité = 1 m — annoncer le piège des FBX Maya exportés en cm (facteur 100), traité à la S8
    - Règle d'or : on ne déplace jamais la `Main Camera` par script; on déplace l'`XR Origin`

## Configuration du projet

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - `Edit > Project Settings > XR Plug-in Management` → onglet **Android** : cocher **OpenXR**; groupe de fonctionnalités **Meta Quest** → *Meta Quest Support*, appareils visés : **Quest 2 et Quest 3**
    - Profils d'interaction : *Oculus Touch Controller Profile* (Quest 2 et 3), *Meta Quest Touch Plus* au besoin, *Hand Interaction Profile* pour les mains
    - *Render Mode* : *Single Pass Instanced / Multi-view*
    - *Project Validation* (icône d'avertissement) : corriger ce qui est signalé — backend IL2CPP, ARM64, niveau d'API minimal, espace couleur linéaire, API graphique
    - Unity 6 : `File > Build Profiles` → Android (ou profil Meta Quest via le *Platform Browser* en 6.3); compression de textures **ASTC**

## Une application autonome

*≈ 10 min de théorie + 30 min de labo*

??? note "Notes enseignant"
    - Préalables, faits **avant** la séance : mode développeur sur chaque casque (application mobile Meta Horizon → appareil → mode développeur; compte membre d'une organisation de développeurs)
    - À la première connexion USB : accepter « Autoriser le débogage USB » **dans le casque** (cocher « toujours autoriser » sur les postes du laboratoire)
    - *Build and Run* câble branché → l'APK s'installe et démarre
    - Relancer plus tard : Bibliothèque → filtre **Sources inconnues**; débrancher, couper le Wi-Fi : l'application fonctionne seule
    - Ce qui exigera un réseau dans la session : multijoueur (S12), capsule OSC (S14) — rien d'autre
    - **Identifiant unique par élève** : *Company Name*, *Product Name*, *Package Name* (`com.timmontmorency.prenomnom.cabinet`) — sinon un APK en écrase un autre sur un casque partagé
    - La première compilation est longue (IL2CPP, shaders) : la lancer avant le bloc de dépannage

## Dépannage de configuration

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Le casque n'apparaît pas dans *Run Device* : câble de charge sans données, autorisation USB refusée, pilote ADB manquant sous Windows (pilote ADB Meta Quest), casque en veille
    - `adb devices` (outils de plateforme Android du module Unity) : `unauthorized` = autorisation à accepter dans le casque
    - Installation refusée : même *package name* signé avec une autre clé → désinstaller l'ancienne version
    - Écran noir au lancement : OpenXR non coché pour Android, aucune caméra suivie dans la scène
    - MQDH : installer et désinstaller des APK, lire les journaux, diffuser l'image — utile au laboratoire
    - Savoir essentiel « Solution aux problèmes de compatibilité et de configuration » : ouvrir une **fiche de dépannage partagée**, enrichie toute la session

## Casse-tête d'experts

*≈ 115 min · labo*

??? note "Notes enseignant"
    - Scène : `Assets/Samples/XR Interaction Toolkit/<version>/Starter Assets/DemoScene`
    - Groupes d'origine de 5; cinq groupes d'experts :
        1. **Saisie** — `XRGrabInteractable` (*Movement Type* : Instantaneous, Kinematic, Velocity Tracking; *Attach Transform*; *Throw On Detach*), `XRSocketInteractor`
        2. ***Poke* et interface** — `XRPokeInteractor`, `XRPokeFilter`, Canvas en espace monde
        3. **Téléportation** — `TeleportationArea`, `TeleportationAnchor`, rayon courbe, déclencheur
        4. **Déplacement et rotation** — déplacement continu, rotation par crans ou continue, `TunnelingVignetteController`
        5. **Grimper** — `ClimbInteractable`, `ClimbProvider`
    - Déroulé : 40 min en groupes d'experts (fiche : cinq réglages + un piège), 45 min d'enseignement en groupes d'origine, 20 min de mini-défi (une scène qui combine trois systèmes), 10 min de compilation APK par groupe d'origine
    - Activité de l'ancien cours (S11 H2026) : fiches d'experts possiblement réutilisables

## Synthèse

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Tableau récapitulatif : système → ce qu'il règle → quand le choisir → coût en confort
    - Annonce : la locomotion choisie devra être justifiée au dossier de conception (S7)

## Classement et GitHub

*≈ 20 min · labo*

??? note "Notes enseignant"
    - `Assets/_/` : `scripts`, `prefabs`, `materials`, `models`, `audio`, `scenes`; les imports restent hors de `_`
    - Répertoire individuel (flux connu du 301 : contrôle de source dans Unity Hub, premier *push* par GitHub Desktop), `.gitignore` Unity, README avec capture
    - Vérifier *Visible Meta Files* et *Force Text* (valeurs par défaut d'Unity 6) — prépare l'atelier Git de la S8

## Évaluation 1 — Premier build (5 %)

??? note "Notes enseignant"
    - Vérifiée au début de la S3, grille binaire :
        - projet configuré (OpenXR, XRI, Quest 2 et 3 visés)
        - XR Origin, un objet saisissable, un socle
        - APK lancé sur le casque **sans PC**
        - vidéo de 20 s enregistrée dans le casque (bouton Meta → Appareil photo → Enregistrer la vidéo)
        - répertoire public avec README

## Hors classe

*≈ 2 h*

??? note "Notes enseignant"
    - Finaliser le premier build (évaluation 1)
    - Une expérience du carnet d'essais
