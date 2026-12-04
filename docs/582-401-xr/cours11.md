# Cours 11 — Raconter dans l'espace

*[RV]: Réalité virtuelle

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Guider l'attention | 25 min | Théorie |
| Timeline | 20 min | Théorie |
| L'Animator piloté par le récit | 10 min | Théorie |
| La vidéo | 15 min | Théorie |
| L'accueil | 10 min | Théorie |
| Accessibilité et confort | 10 min | Théorie |
| Atelier et jalon F2 | 150 min | Labo |
| Hors classe | ≈ 2 h | |

## Guider l'attention

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - Application concrète de la théorie de la S7 : indice sonore spatialisé **avant** l'événement, projecteur et contraste, mouvement en vision périphérique, regard et gestes des personnages
    - Déclencheurs de la S4 au service du récit : le moment clé attend que l'utilisateur regarde (produit scalaire) ou s'approche (distance)
    - Analyse d'un exemple vécu au carnet d'essais ou à la sortie

## Timeline

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - `PlayableDirector`; pistes *Activation*, *Animation*, *Audio*, *Signal*
    - *Signal Emitter* + *Signal Receiver* → `UnityEvent` (encore la S3)
    - Lancer par code : `director.Play()`; fin : événement `director.stopped`
    - **Ne jamais animer l'XR Origin ni la caméra** : on anime le monde, pas l'utilisateur

## L'Animator piloté par le récit

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Personnages Synty + Mixamo (acquis du 301)
    - `animator.SetTrigger("Salue")` depuis une zone, un regard ou un signal de Timeline

## La vidéo

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - `VideoPlayer` en mode *Render Texture* → matériau d'une surface (écran, tableau, fenêtre)
    - Android : MP4 H.264; résolution raisonnable, **à valider sur Quest 2**; sortie audio vers une `AudioSource` pour un son spatialisé
    - Vidéo 360 : skybox *Panoramic* alimentée par une *Render Texture*, *Mapping* latitude-longitude, 360°; option 3D (dessus-dessous) pour la vidéo stéréoscopique; caméra 360 du département si disponible
    - Fichiers lourds : Git LFS, ou `StreamingAssets` + URL

## L'accueil

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Un contrôle à la fois, enseigné par une action dans la fiction (prendre une clé pour ouvrir une porte)
    - Indices visuels sur le modèle de manette (bouton en surbrillance) plutôt qu'un mur de texte
    - Sortie de secours : un objet tombé hors de portée réapparaît (*respawn*)

## Accessibilité et confort

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Mode assis : *Tracking Origin Mode* `Device` + décalage de hauteur
    - Une seule main : toute action possible des deux mains
    - Sous-titres dans l'espace, près de la source sonore ou en `LazyFollow`
    - Options de confort exposées dans le menu (rotation par crans ou continue, intensité de la vignette), sauvegardées par `PlayerPrefs`
    - Indices qui ne reposent pas seulement sur la couleur

## Atelier et jalon F2 — Tranche verticale

*≈ 150 min · labo, rotation*

??? note "Notes enseignant"
    - Attendu : un segment court mais **fini** — habillé, éclairé, sonorisé, animé, à 72 images par seconde sur Quest 2 (capture OVR Metrics à l'appui)
    - **Rétroaction sur l'objectif 1** : avis écrit, *issues* `f2`
    - **Première co-évaluation** (formative) : formulaire individuel, résultats discutés en rencontre d'équipe
    - Seul moment où un build PC peut être accepté pour le projet final, sur raison technique documentée

## Hors classe

*≈ 2 h*

??? note "Notes enseignant"
    - *Issues* de F2
    - Lecture préparatoire sur le multijoueur (30 min, à fournir) : hôte et client, propriété, `NetworkVariable`, RPC
