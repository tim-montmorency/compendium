# Cours 5 — Réalité mixte : le monde réel comme donnée

*[RA]: Réalité augmentée
*[RM]: Réalité mixte
*[RV]: Réalité virtuelle

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| RA mobile et RM au casque | 10 min | Théorie |
| Le *passthrough* | 20 min | Théorie |
| Comprendre la pièce | 25 min | Théorie |
| Tester sans tout compiler | 10 min | Théorie |
| Le code de la RM | 20 min | Théorie |
| Passer de la RM à la RV | 5 min | Théorie |
| Kata 3 — Ma table devient un monde | 120 min | Labo |
| Formation des équipes | 30 min | Labo |
| Hors classe | ≈ 2 h | |

## RA mobile et RM au casque

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Retour sur le post-mortem de l'ancien cours : Vuforia sur tablette, effet limité sur les élèves
    - Au casque, le monde réel entoure l'utilisateur au lieu de tenir dans un écran
    - Rappel du vocabulaire de la S1 : *passthrough* vidéo, compréhension de scène

## Le *passthrough*

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Paquet ***Unity OpenXR: Meta*** (tire AR Foundation et OpenXR)
    - Fonctionnalités OpenXR, onglet Android : *Meta Quest: Session*, *Camera (Passthrough)*, *Planes*, *Bounding Boxes*, *Anchors*, *Meshing* (Quest 3)
    - Scène : `AR Session` + `ARCameraManager` sur la *Main Camera*; fond de caméra en couleur unie **avec alpha à 0** (URP : *Background Type* = *Solid Color*, A = 0)
    - Gabarit *Mixed Reality* : tout est déjà monté — partir de là, ou le décortiquer en classe
    - Pièges : skybox active = *passthrough* masqué; post-traitement qui écrase l'alpha (à vérifier avec la version d'URP du laboratoire); Quest 2 en noir et blanc

## Comprendre la pièce

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - **Configuration de l'espace** (Paramètres → Espace physique) : manuelle sur Quest 2, balayage assisté sur Quest 3 — à faire **dans le local, sur chaque casque, avant la séance**
    - Les plans ne sont pas détectés en temps réel : ils proviennent du modèle de scène enregistré lors de la configuration
    - `ARPlaneManager` → `ARPlane` : `classifications` (`Floor`, `Wall`, `Table`, `Ceiling`…), `size`, `center`
    - Boîtes englobantes (meubles); maillage, profondeur et occlusion : **Quest 3 seulement**
    - Autorisation « données spatiales » (`com.oculus.permission.USE_SCENE`) demandée à l'exécution — le gabarit MR la gère déjà
    - Ancres : `ARAnchorManager.TryAddAnchorAsync(pose)` pour fixer un objet au réel; persistance des ancres en mention

## Tester sans tout compiler

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - ***XR Simulation*** d'AR Foundation : `XR Plug-in Management` → onglet PC → *XR Simulation*; environnements simulés (pièce, bureau) avec plans
    - **Une** compilation planifiée sur casque par élève pendant le kata : file d'attente au tableau
    - Avec Horizon Link (si installé) : *passthrough* dans l'éditeur, fonctions développeur activées

## Le code de la RM

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Rayon de la manette : `new Ray(manette.position, manette.forward)`
    - `raycastManager.Raycast(ray, hits, TrackableType.PlaneWithinPolygon)` → `hits[0].pose` → `Instantiate(prefab, pose.position, pose.rotation)`
    - Parcourir les plans : `foreach (var plan in planeManager.trackables)` → filtrer `Table`, garder la plus grande aire (`size.x * size.y`)
    - S'abonner : `planeManager.trackablesChanged.AddListener(…)` (AR Foundation 6, remplace `planesChanged`) — encore un événement, comme à la S3

## Passer de la RM à la RV

*≈ 5 min · théorie*

??? note "Notes enseignant"
    - Fondu : activer un environnement virtuel (sphère ou skybox) et animer son alpha sur environ 1 s; l'inverse pour revenir au réel
    - Le gabarit MR contient un exemple de bascule
    - Procédé narratif : la « porte » entre le réel et le virtuel

## Kata 3 — Ma table devient un monde

*≈ 120 min · labo*

??? note "Notes enseignant"
    - Pointer une surface réelle + gâchette → la curiosité s'y pose et s'y ancre; ou portail RM → RV
    - Élèves sur Quest 2 : noir et blanc accepté; variante RV (action de manette par Input System) pour qui ne peut pas tester en RM
    - → **curiosité 5** du cabinet

## Formation des équipes

*≈ 30 min · labo*

??? note "Notes enseignant"
    - Équipes de 2 ou 3; liste remise en fin de séance; l'enseignant complète
    - Critères suggérés : complémentarité, disponibilités communes, attirance pour la RV ou la RM
    - Les équipes vivent la sortie ensemble à la S6

## Hors classe

*≈ 2 h*

??? note "Notes enseignant"
    - Terminer le kata 3
    - Habiller le cabinet : modèle maison, son spatialisé, particules
    - La relâche n'est pas comptée : aucun travail n'y est prévu
