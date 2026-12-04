# Cours 8 — Travailler à plusieurs : Git en équipe et pipeline Synty

*[LFS]: Large File Storage
*[PR]: Pull request
*[UV]: Coordonnées de texture

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Mise en place du répertoire d'équipe | 15 min | Labo |
| Comprendre un conflit | 20 min | Théorie |
| Exercice en trois temps | 55 min | Labo |
| Branches et *pull requests* | 15 min | Théorie |
| Règles d'équipe | 10 min | Théorie |
| Synty et modèles maison | 30 min | Théorie |
| Budgets du casque autonome | 15 min | Théorie |
| Atelier et validation des dossiers | 80 min | Labo |
| Hors classe | ≈ 2 h | |

## Mise en place du répertoire d'équipe

*≈ 15 min · labo*

??? note "Notes enseignant"
    - Préparer un **répertoire gabarit** « bac à conflits » dans l'organisation du cours (*Template repository*) : petit projet Unity 6 avec une scène `SceneIntro`, un script `ZoneEvenement.cs`, un *prefab*
    - Chaque équipe : *Use this template* → répertoire d'équipe; coéquipiers invités; clonage par GitHub Desktop
    - **Même version d'Unity** pour tous (vérifier `ProjectSettings/ProjectVersion.txt`)
    - `.gitignore` Unity; `.gitattributes` :
        - `*.unity merge=unityyamlmerge eol=lf`, idem pour `*.prefab` et `*.asset`
        - Git LFS pour `*.fbx`, `*.png`, `*.psd`, `*.wav`, `*.mp4`…
    - `git lfs install` une fois par poste (GitHub Desktop gère LFS ensuite)

## Comprendre un conflit

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Un conflit = deux modifications de la même zone depuis un ancêtre commun; Git ne peut pas choisir
    - Les scènes et *prefabs* Unity sont du YAML texte (*Force Text*) : déplacer un objet modifie des dizaines de lignes, d'où les conflits fréquents et illisibles
    - Les `.meta` portent les GUID : un `.meta` oublié = références brisées (script manquant, matériau rose)
    - **Piège** : `merge=unityyamlmerge` dans `.gitattributes` n'a **aucun effet** tant que le pilote n'est pas déclaré dans la configuration Git de chaque clone (`[merge "unityyamlmerge"]` + `driver = …`). D'où les scripts `fix-conflict.sh` / `.ps1` de l'ancien cours, qui appellent UnityYAMLMerge directement. **Choisir une seule approche** et l'uniformiser
    - Chemins de UnityYAMLMerge :
        - Windows : `C:\Program Files\Unity\Hub\Editor\<version>\Editor\Data\Tools\UnityYAMLMerge.exe`
        - macOS : `/Applications/Unity/Hub/Editor/<version>/Unity.app/Contents/Tools/UnityYAMLMerge`

## Exercice en trois temps

*≈ 55 min · labo*

??? note "Notes enseignant"
    - **1. Conflit dans un script** (15 min) : les deux membres partent du même commit et modifient la même ligne de `ZoneEvenement.cs` (une valeur de délai) → le second *push* est refusé → *pull* → conflit → résolution dans l'éditeur de fusion (VS Code : accepter l'actuel, l'entrant ou les deux) → commit de fusion
    - **2. Conflit dans une scène** (25 min) — exercice de l'ancien cours : A ajoute un cube à `SceneIntro`, B une sphère → conflit → résolution par UnityYAMLMerge (script `fix-conflict`); ensuite, démontrer ce qui arrive en choisissant simplement « ma version » : l'objet de l'autre disparaît
    - **3. Le conflit évité** (15 min) : même exercice, mais chacun travaille dans son *prefab*, placé dans la scène une seule fois → aucun conflit
    - Équipe de 3 : le troisième membre observe le premier temps, puis entre en jeu au deuxième

## Branches et *pull requests*

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Une branche par fonctionnalité (`systeme/locomotion`, `fix/fondu`); *pull request* vers `main`; revue par un coéquipier; fusion
    - Protection de `main` : `Settings > Rules > Rulesets` (ou règle de branche) → exiger une PR et une approbation; sur un répertoire privé, cela exige le plan Team de l'organisation (GitHub Education)
    - Message de commit lié à une *issue* : `closes #12` (acquis du 301)

## Règles d'équipe

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Affiche à remettre :
        - *pull* avant de commencer; commits petits et fréquents; *push* en fin de séance
        - ne jamais committer `Library/`, `Temp/`, `Builds/`; toujours committer les `.meta`
        - une scène = un propriétaire; scènes additives par système; prévenir avant d'ouvrir la scène d'un autre
        - même version d'Unity, toujours
    - GitHub avertit au-delà de 50 Mo et refuse tout fichier de plus de 100 Mo : attention aux FBX, aux textures et aux vidéos; vérifier le quota LFS de l'organisation

## Synty et modèles maison

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Synty POLYGON : un matériau principal et une **texture-palette** partagée par la plupart des objets (nom selon le pack, du type `Polygon<Pack>_Texture_01_A`) → peu de matériaux, peu d'appels de rendu, idéal sur Quest 2
    - Conversion des matériaux vers URP : acquis du 301 (paquet URP de Synty ou outil de conversion)
    - Décision d'équipe : Synty **committé avec LFS** (simple, mais lourd) ou **importé par chaque membre** depuis son compte, même version (les GUID restent identiques d'un import à l'autre)
    - **Modèles Maya dans le style Synty** :
        - unités : Maya en cm par défaut → réglage *Scale Factor* / *Convert Units* à l'import, ou unités de travail en mètres
        - *Freeze Transformations*, pivot à la base, *Delete History*, axe Y vers le haut
        - UV : importer la texture-palette Synty dans l'éditeur d'UV de Maya, réduire chaque îlot d'UV à un point dans la case de couleur voulue → le modèle partage le matériau Synty
        - export FBX sans médias intégrés; normales adoucies ou durcies selon le style
    - Animations : FBX importés, personnages Synty, Mixamo (*Humanoid*, acquis du 301)

## Budgets du casque autonome

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Mesurer **sur Quest 2** : fenêtre *Statistics* (Batches, SetPass, Tris), *Frame Debugger*
    - Ordres de grandeur publiés par Meta pour le Quest 2 (triangles, appels de rendu) : **consulter la documentation à jour** avant la séance
    - Textures ASTC, 2048 au maximum; SRP Batcher actif; GPU Instancing pour les objets répétés

## Atelier et validation des dossiers

*≈ 80 min · labo*

??? note "Notes enseignant"
    - Rotation : 10 min par équipe; le dossier est ensuite **verrouillé**
    - Pendant ce temps : vrai répertoire d'équipe créé, greybox à l'échelle réelle testée sur le casque, backlog MoSCoW dans GitHub Projects avec *issues* assignées à un membre précis
    - Fin de rotation de la défense de code si elle a débordé

## Hors classe

*≈ 2 h*

??? note "Notes enseignant"
    - Chaque membre amène son système au stade « fonctionne, mais laid » pour le jalon F1 (S9)
    - Entrée de *devlog* individuelle
