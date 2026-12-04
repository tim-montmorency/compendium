# Cours 14 — Production libre

*[RM]: Réalité mixte
*[OSC]: Open Sound Control
*[MQDH]: Meta Quest Developer Hub

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Montrer son travail XR | 30 min | Théorie |
| Checklist de finition XR | 15 min | Théorie |
| Atelier et gel des fonctionnalités | 150 min | Labo |
| Capsules optionnelles | pendant l'atelier | Labo |
| Répétition générale | 45 min | Labo |
| Hors classe | ≈ 3 h | |

## Montrer son travail XR

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Une expérience XR ne se montre pas comme un jeu à l'écran : il faut voir **ce que voit** la personne et **ce qu'elle fait**
    - Vue interne : enregistrement dans le casque; vue externe : téléphone sur trépied qui filme la personne; synchroniser par un clap; montage côte à côte de 30 à 60 s
    - Capture RM à la troisième personne en mention
    - Page de portfolio : titre, intention, rôle et système porté, outils, trois captures, vidéo, lien vers le répertoire
    - Sert directement la vidéo commentée exigée à la S15

## Checklist de finition XR

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Démarre sur le casque sans PC; nom et icône corrects dans la bibliothèque
    - Recentrage correct; hauteur juste debout et assis
    - Aucune chute sous 72 images par seconde sur Quest 2
    - Aucun son saturé; volumes équilibrés
    - Menu fonctionnel; fin → retour au menu; options de confort sauvegardées
    - Crédits dans l'application et dans le README
    - Aucun objet perdu impossible à récupérer

## Atelier et gel des fonctionnalités

*≈ 150 min · labo*

??? note "Notes enseignant"
    - Gel : étiquette `v0.95-rc`; seules les branches de correction sont acceptées; revue de PR obligatoire
    - APK de validation installé sur un casque de présentation

## Capsules optionnelles

*30 à 45 min chacune, pendant l'atelier*

??? note "Notes enseignant"
    - **RM asymétrique par OSC** : reprendre `582-401-realite-mixte/osc/` (configuration, réception, envoi); application de contrôle sur téléphone; exige le **routeur dédié de la S12**
    - **Numériser l'espace réel** : application de photogrammétrie ou de balayage sur téléphone, export `.glb` ou `.obj`, import (`glTFast` pour le `.glb`), mise à l'échelle avec un objet de référence d'un mètre, décimation pour le Quest 2
    - **SDK Meta** (Building Blocks, MR Utility Kit) : uniquement dans une branche — risque de conflit avec la pile OpenXR + XRI du projet

## Répétition générale

*≈ 45 min · labo, Grand studio*

??? note "Notes enseignant"
    - Chaîne de diffusion : casque → MQDH par USB → projecteur (ne dépend pas d'Internet) — à tester ici, pas à la S15
    - Sortie audio : casque ou haut-parleurs de la salle
    - Minutage de 12 min par équipe; ordre de passage

## Jalon F4 — Bêta / *release candidate*

??? note "Notes enseignant"
    - Contenu complet, APK de validation
    - Revue des *issues* `must` encore ouvertes : ce qui reste à la fin de la rencontre est exactement ce qui sera vérifié à la S15

## Hors classe

*≈ 3 h*

??? note "Notes enseignant"
    - Version finale, README (carte de preuves, tableau des contributions, crédits), vidéo commentée
    - Préparation de la parole individuelle de l'oral
