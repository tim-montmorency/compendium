# Cours 13 — Tests utilisateurs et alpha

*[SSQ]: Simulator Sickness Questionnaire
*[MQDH]: Meta Quest Developer Hub

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Remise de l'alpha | 10 min | Labo |
| Pourquoi tester | 25 min | Théorie |
| Le protocole | 20 min | Théorie |
| Compatibilité et débogage sur le casque | 15 min | Théorie |
| Tests croisés | 90 min | Labo |
| Dépouillement | 30 min | Labo |
| Atelier et jalon F3 | 50 min | Labo |
| Hors classe | ≈ 2 h | |

## Remise de l'alpha

*≈ 10 min · labo*

??? note "Notes enseignant"
    - APK + étiquette `v0.9-alpha` dans le répertoire
    - APK installés d'avance sur les casques de test (MQDH, par lots) — prévoir les deux modèles

## Pourquoi tester

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - Ce que l'équipe ne voit plus : elle sait où regarder et quoi faire
    - Heuristiques du 301 (`582-301-interactivite-ludique/extra/heuristiques.md`) adaptées au casque : confort, affordances spatiales, rétroaction multimodale, récupération d'erreur (objet tombé hors de portée → réapparition), recentrage, lisibilité du texte

## Le protocole

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Appariement des équipes en chaîne (A teste B, B teste C…)
    - Rôles : animateur (consigne minimale, lue mot pour mot), observateur (image diffusée par MQDH ou l'application mobile), preneur de notes (grille commune), testeur qui n'a jamais vu l'expérience
    - Réflexion à voix haute; **ne jamais aider**, sauf pour la sécurité
    - 8 à 10 min par test, 2 ou 3 testeurs par expérience
    - Confort : questionnaire court inspiré du SSQ, avant et après (nausée, inconfort général, fatigue visuelle, vertige, mal de tête; échelle de 0 à 3) — un outil de comparaison, pas un diagnostic

## Compatibilité et débogage sur le casque

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Installer l'APK sur **l'autre modèle du parc** (Quest 2 ↔ Quest 3)
    - Installation neuve : désinstaller d'abord — les demandes d'autorisation réapparaissent
    - RM : configuration de l'espace absente → message d'accueil prévu, pas de plantage
    - Débogage : *Development Build* + *Script Debugging*; paquet **Android Logcat** (`Window > Analysis > Android Logcat`, filtre sur le nom du paquet); journaux dans MQDH; Profiler à distance
    - Causes fréquentes de plantage en build seulement : autorisation manquante, scène absente de la liste du *Build Profile*, shader retiré du build (objet rose → *Always Included Shaders*), référence assignée seulement en *Play*

## Tests croisés

*≈ 90 min · labo*

??? note "Notes enseignant"
    - Pendant les tests : rotation de l'enseignant pour le jalon F3
    - Grilles remplies dans un document partagé par équipe testée

## Dépouillement

*≈ 30 min · labo*

??? note "Notes enseignant"
    - Trier chaque observation : bogue, friction ou préférence
    - Transformer en *issues* étiquetées `f3`, `must` / `should`, assignées; re-prioriser; enrichir la colonne `Won't`

## Atelier et jalon F3 — Alpha

*≈ 50 min · labo, rotation*

??? note "Notes enseignant"
    - Attendu : tous les systèmes branchés, expérience complète, APK; plus aucune fonctionnalité ajoutée après ce point
    - **Rétroaction sur l'objectif 2**, système par système, avec chaque porteur — appuyée sur les observations des testeurs du jour

## Hors classe

*≈ 2 h*

??? note "Notes enseignant"
    - *Issues* de F3 et observations des tests
    - Entrée de *devlog*
