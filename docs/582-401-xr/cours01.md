# Cours 1 — L'immersion et le casque

*[RV]: Réalité virtuelle
*[RA]: Réalité augmentée
*[RM]: Réalité mixte
*[XR]: Réalité étendue
*[IPD]: Écart pupillaire (interpupillary distance)
*[XRI]: XR Interaction Toolkit

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Accueil, plan de cours, règles du casque | 30 min | Théorie |
| Le continuum réel-virtuel | 30 min | Théorie |
| Applications et appareils | 20 min | Théorie |
| Le mal des simulateurs | 20 min | Théorie |
| Logiciels et choix du logiciel | 20 min | Théorie |
| Premier contact avec le casque | 60 min | Labo (rotation) |
| Installation | 60 min | Labo |
| Hors classe | ≈ 1 h 30 | |

## Accueil et règles du casque

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Plan de cours : 2-2-2, cinq évaluations, 61 % individuel, jalons F1 à F4; montrer le calendrier provisoire
    - **Préparer la veille** : casques chargés, mis à jour, étiquetés (Q2-01, Q3-01…), limite de jeu tracée **en mode immobile** dans le local
    - Sécurité : zone dégagée, câbles au sol, un observateur par casque pendant la rotation
    - Hygiène : interface faciale lavable ou couvre-visage, lingette sur l'interface seulement; **lentilles : microfibre sèche, aucun liquide**
    - Lentilles jamais exposées au soleil direct (les lentilles concentrent la lumière et brûlent les écrans) : rangement fermé
    - Lunettes : espaceur fourni avec le casque
    - Droit d'arrêter à tout moment, sans justification
    - Prêt de casques : formulaire, durée, recharge au retour — ouvert **dès aujourd'hui** pour le carnet d'essais

## Le continuum réel-virtuel

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Milgram et Kishino (1994) : environnement réel → RA → virtualité augmentée → environnement virtuel; la « réalité mixte » couvre tout l'entre-deux
    - XR : terme parapluie
    - Sens actuel de « RM » chez les fabricants : *passthrough* vidéo + compréhension de la pièce (plans, maillage, ancres) — c'est le sens retenu dans le cours
    - *Passthrough* vidéo (Quest, Vision Pro) vs affichage optique transparent (HoloLens, Magic Leap)
    - 3DoF vs 6DoF; suivi *inside-out* (caméras du casque) vs *outside-in* (bases externes)
    - **Immersion** = propriété technique du système (champ de vision, latence, suivi, son spatial); **présence** = réponse subjective de la personne (Slater et Wilbur, 1997)
    - Slater (2009) : illusion de lieu (*place illusion*) et illusion de plausibilité
        - exemple à préparer pour l'illusion de lieu : la planche au-dessus du vide
        - exemple pour la plausibilité : un personnage qui réagit au regard de l'utilisateur

## Applications et appareils

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Secteurs : jeu, formation et simulation, santé (exposition thérapeutique, réadaptation), patrimoine (lien avec la sortie), art immersif (PHI, festivals), industrie (jumeaux numériques, revue de conception)
    - Panorama des appareils — **à actualiser à la rentrée** : casques autonomes (Meta Quest 3 / 3S, casques Android XR), RM haut de gamme (Apple Vision Pro), PC VR (Steam Frame de Valve), lunettes à affichage
    - Le parc du collège :
        - Quest 2 : XR2 Gen 1, *passthrough* noir et blanc, IPD à trois positions; Horizon OS v2.13 = dernière mise à jour de fonctionnalités (déployée d'ici mars 2027)
        - Quest 3 : XR2 Gen 2, *passthrough* couleur, capteur de profondeur, IPD continu

## Le mal des simulateurs

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Mécanisme : conflit vestibulo-visuel — l'œil voit un mouvement que l'oreille interne ne ressent pas
    - Facteurs liés au système : accélérations et rotations imposées, chute sous 72 images par seconde, latence, mouvement dans la vision périphérique, caméra déplacée par le code
    - Facteurs individuels : habitude, fatigue, sensibilité; ne jamais insister
    - Règles de conception qui en découlent et qui reviendront toute la session : ne jamais bouger la tête à la place de l'utilisateur, vignette, rotation par crans, téléportation, cadence tenue
    - Références : LaViola (2000); Kennedy et coll. (1993) — le questionnaire SSQ revient à la S13

## Logiciels et choix du logiciel

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Unity (OpenXR, XRI, AR Foundation — acquis du 301), Unreal (OpenXR, Blueprints; plus exigeant sur casque autonome), WebXR (navigateur : three.js, A-Frame, Babylon.js), SDK propriétaires (Meta Spatial SDK, visionOS / RealityKit), Godot (OpenXR)
    - Critères de choix : plateforme visée, compétences de l'équipe, licence, performance sur casque autonome, assets disponibles, documentation, communauté
    - Pourquoi OpenXR : un standard, plusieurs casques — le code du cours ne dépend ni du fabricant ni d'un lien PC
    - Savoir essentiel « Choix du logiciel » : le faire formuler par les élèves (mini-tableau comparatif au tableau blanc)

## Premier contact avec le casque

*≈ 60 min · labo, rotation*

??? note "Notes enseignant"
    - Groupes de 3 ou 4 par casque : une personne porte, une observe la diffusion (téléphone ou écran), une note
    - Réglages : courroie, IPD (Quest 2 : trois positions mécaniques; Quest 3 : molette continue), profondeur des lentilles pour les lunettes
    - Séquence par personne (≈ 12 min) : expérience d'accueil préinstallée, courte et immobile → une expérience RV → sur Quest 3, une expérience RM (*First Encounters*, préinstallée)
    - Carnet d'essais : les deux premières fiches sont remplies en classe avec la grille commune (voir le plan de cours)
    - Surveiller : pâleur, sueur, gestes pour retirer le casque; un inconfort documenté est une fiche valide
    - Liste d'expériences : partir de `582-401-realite-mixte/installation/experiences.md` (liens Oculus à actualiser)

## Installation

*≈ 60 min · labo*

??? note "Notes enseignant"
    - Unity Hub → **Unity 6 LTS** en vigueur (6.3 à la rédaction) + module **Android Build Support** (OpenJDK, Android SDK & NDK Tools) — plusieurs Go : vérifier l'espace disque des postes
    - Nouveau projet : gabarit **VR** ou **Mixed Reality** (OpenXR + XRI + AR Foundation préconfigurés); éviter le montage manuel le premier jour
    - Package Manager → XR Interaction Toolkit 3.x → onglet *Samples* : importer **Starter Assets** et **XR Interaction Simulator**
    - Glisser le *prefab* du simulateur dans la scène, *Play* : déplacement et mains au clavier et à la souris (raccourcis dans le panneau d'aide du simulateur)
    - Pièges : chemin de projet avec accents ou espaces sur certains postes; licence Unity non activée; version d'Unity différente d'un poste à l'autre
    - Créer dès maintenant la structure `Assets/_/`

## Hors classe

*≈ 1 h 30*

??? note "Notes enseignant"
    - Terminer l'installation et faire tourner le projet dans le simulateur
    - Une expérience du carnet d'essais, par le prêt de casques ou un laboratoire ouvert
