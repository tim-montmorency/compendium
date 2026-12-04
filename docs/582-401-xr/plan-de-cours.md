# Plan de cours — version détaillée

*[CES]: Collider Event System
*[XRI]: XR Interaction Toolkit
*[RM]: réalité mixte
*[RV]: réalité virtuelle
*[APK]: application Android installée directement sur le casque

!!! info "Document de travail — refonte H2027 (version 3)"
    Version pédagogique complète : intentions, séquence des 15 séances, évaluations et justifications. La version destinée aux élèves (calendrier et évaluations seulement) en sera tirée une fois réglés les points de la section [À valider avant la session](#a-valider-avant-la-session) — surtout **le calendrier officiel** et **la sortie**.

| Spécification | Valeur |
|---------------|--------|
| Code | 582-401-MO |
| Titre | Réalité mixte |
| Session | Hiver 2027 — fin janvier à fin mai |
| Pondération | 2-2-2 — 60 h, 15 séances de 4 h |
| Unités | 2 |
| Session du programme | 4 |
| Compétences | **015W** Effectuer le montage des médias (él. 5, 6, 7) · **015P** Programmer des produits multimédias (él. 1, 2, 3, 5, 6) |
| Préalables absolus | 582-301-MO Interactivité ludique · 582-314-MO Modélisation 3D |
| Attitudes professionnelles | Créativité · Sens esthétique · Esprit d'équipe |
| Objectif intégrateur | Réaliser une expérience de réalité mixte |
| Matériel | Meta Quest 2 et Meta Quest 3 · assets Synty Studios (POLYGON) |

---

## Ce qui change

L'élève qui arrive au 401 a fait le 301 : il sait créer et ranger un projet Unity (`Assets/_/`), monter un monde Synty, utiliser la physique, les *triggers* et le CES, brancher un script, monter un Animator, un NavMesh, un Audio Mixer, éclairer en URP, publier un build, et tenir un répertoire GitHub avec un tableau Projects — **seul**. Les sept séances que l'ancien cours consacrait à apprendre Unity (2D, RA par Vuforia, 3D) deviennent disponibles.

| | Ancien 582-401 | Nouveau 582-401 (XR) |
|---|---|---|
| Point de départ | Unity enseigné depuis le début (S1 à S7) | Unity acquis : le cours part du casque |
| Premier contact avec le casque | Séance 8 | Séance 1, avec un carnet d'essais guidé |
| Cible technique | Build PC relié au casque | **Application autonome** qui tourne sur le casque, sans PC, sans fil, sans Wi-Fi |
| Réalité augmentée | Sur tablette, par détection d'image (Vuforia) | Dans le casque : *passthrough* et compréhension de la pièce |
| Programmation | Bases en S3–S4, puis code surtout fourni en tutoriel | Fil rouge explicite : trois séances dédiées, puis un bloc « code de la séance » jusqu'à la S13 |
| Travail d'équipe | Équipes sur le projet final | Équipes de 2 ou 3, **atelier de conflits Git** avant la production, volets individuels notés |
| Multijoueur | — | Une séance guidée au Grand studio (S12) |

### Réponses au post-mortem de l'ancien cours

| Constat ou idée du post-mortem | Réponse dans ce plan |
|---|---|
| Plus de scénarisation, moins de logiciel | Le logiciel est acquis; une séance complète de conception (S7) et une séance de narration appliquée (S11) |
| La RA sur tablette impressionne peu | Remplacée par la RM dans le casque (S5) |
| Réalité mixte dans les casques | S5, puis option RM pour le projet d'équipe |
| Multijoueur? | S12 : expérience colocalisée au Grand studio |
| Recréer un espace réel en 3D | Capsule « numériser l'espace réel » (S14) |
| RA qui influence la personne dans le casque | Capsule « RM asymétrique par OSC » (S14), qui réutilise les notes OSC existantes |
| Semaines 1 à 5 de 3D + sortie, scénarisation, puis gros projet | Même ossature : phase individuelle S1–S5, sortie S6, conception S7, production S8–S15 |

---

## Approche pédagogique

Deux temps dans la session.

**D'abord individuellement (S1–S7).** Chaque élève essaie des expériences commerciales et les analyse dans un **carnet d'essais**, puis construit son **cabinet de curiosités XR** : une pièce virtuelle, ou un coin de la pièce réelle en RM, où chaque objet démontre une interaction programmée. Chaque séance de programmation y ajoute une curiosité. C'est l'évaluation individuelle des deux objectifs.

**Ensuite en équipe (S8–S15)**, de 2 ou 3 élèves, on conçoit et produit **une expérience immersive, narrative et interactive** de 5 à 8 minutes, compilée en application autonome et présentée oralement à la S15.

!!! note "Pourquoi individuel d'abord"
    Trois raisons. La PIEA (art. 5.5) exige que chaque objectif d'apprentissage comporte une part d'évaluation individuelle : le cabinet la fournit avant même que les équipes existent. Ensuite, une équipe se spécialise vite — il y a toujours un membre qui « ne touche pas au code »; la phase individuelle garantit que tout le monde a codé en XR avant la répartition des rôles. Enfin, les équipes se forment à la S5, quand chacun a vu ce que les autres savent faire.

### Le premier contact et le carnet d'essais

Beaucoup d'élèves n'ont jamais porté de casque. L'ancien devoir d'essais et d'analyse est conservé, et placé au tout début : on n'apprend pas à concevoir pour un médium qu'on n'a jamais vécu.

* **S1** : premier contact encadré — une expérience d'accueil courte, assise ou immobile, puis une expérience RV; droit d'arrêter à tout moment
* **S1 à S4** : essais en classe et par prêt de casques, consignés dans le **carnet d'essais** avec la [grille commune d'analyse](#la-grille-commune-danalyse)
* **S7** : les carnets reviennent sur la table pour la conception

La liste d'expériences de l'ancien cours (`installation/experiences.md`) sert de point de départ; certains liens pointent encore vers l'ancien magasin Oculus et sont à mettre à jour.

### La grille commune d'analyse

Une seule grille sert quatre fois : au carnet d'essais (S1–S4), à la sortie (S6), à la séance multijoueur (S12) et aux tests utilisateurs (S13). Le vocabulaire s'installe par la répétition, et l'élève finit par appliquer à son propre projet les questions qu'il posait aux autres.

| Axe | Questions |
|-----|-----------|
| **Accueil** | Comment l'expérience enseigne-t-elle ses contrôles? Dans la fiction ou par un tutoriel? |
| **Déplacement** | Lequel? Quel confort? Assis, debout, à l'échelle de la pièce? |
| **Interactions** | Que peut-on prendre, toucher, activer? Qu'a-t-on essayé de faire qui n'a pas fonctionné? |
| **Présence** | À quel moment « y était-on »? À quel moment l'illusion s'est-elle brisée? |
| **Confort** | Inconfort ressenti? À quel moment, et pourquoi? |
| **Son** | Guide-t-il l'attention? Se localise-t-il dans l'espace? |
| **Récit et rôle** | Quel rôle est donné à l'utilisateur : témoin, acteur, personnage? |
| **Espace réel** | Le corps et la pièce réelle sont-ils utilisés? |
| **Social** | Seul, ensemble, asymétrique? Comment les autres sont-ils représentés? |

Un inconfort documenté est une observation valide : l'élève qui ressent le mal des simulateurs remplit sa fiche avec ce qu'il a vécu.

### Le fil rouge programmation

L'objectif 2 vaut 50 % du devis, et ses savoirs essentiels sont formulés *par programmation* : déclenchement d'événements selon des conditions, contrôle de l'ambiance sonore, contrôle dynamique des particules, interface, transitions. Au 301, le CES a volontairement permis de tout faire sans écrire de code. Au 401, le code devient la matière.

| Séance | Notions | Ce que l'élève écrit |
|--------|---------|----------------------|
| *301 (acquis)* | *Script fourni, C# de survie, CES* | — |
| **S3** | Événements, références, collisions | Un mini-CES (`ZoneEvenement`), un objet qui réagit à sa saisie |
| **S4** | Temps, distance, regard, états, Input System | Une minuterie, un déclencheur par regard, une machine à états qui pilote son et particules |
| **S5** | *Raycast*, listes, ancres | Un objet posé sur une surface réelle |
| S8 | Lire et fusionner le code des autres | La résolution d'un conflit dans un script |
| S9 | Coût du code, pool d'objets | Un émetteur recyclé |
| S10 | Chargement asynchrone, persistance, haptique | Un fondu de transition, un gestionnaire de menu, une rétroaction main-son-lumière |
| S11 | Animator, Timeline et VideoPlayer pilotés par code | Une séquence déclenchée |
| **S12** | Réseau : état partagé, propriété, RPC | Un objet partagé par toute la salle |
| S13 | Débogage sur le casque | Lecture des journaux Android |

Environ 15 des 60 heures sont consacrées explicitement au code, sans compter la production.

**Trois règles du code dans ce cours**

1. **Le CES reste permis pour le décor, jamais pour une exigence de programmation.** Une porte qui s'ouvre au passage peut rester au CES; une exigence de l'objectif 2 doit être écrite.
2. **Ce qui ne s'explique pas ne compte pas.** L'IA sert à comprendre une erreur ou une notion, pas à produire le code remis. Tout script remis doit pouvoir être expliqué ligne par ligne par son auteur : c'est l'objet de la **défense de code** (S7) et de la part individuelle de l'oral (S15).
3. **Chaque élève construit sa boîte à outils.** Chaque kata produit un script réutilisable, rangé dans `Assets/_/scripts/`, qui suivra l'élève dans le projet d'équipe. Le kit fourni du 301 devient un kit écrit.

!!! note "Pourquoi recoder le CES"
    Le CES, c'est essentiellement `OnTriggerEnter`, quelques conditions et un `UnityEvent`. Le réécrire en une quarantaine de lignes à la S3 fait deux choses : il ouvre la boîte noire, et il montre à l'élève qu'il connaît déjà la logique — il ne lui manquait que la syntaxe. C'est le pont le plus court entre les deux cours.

### Le casque : l'application autonome d'abord

La cible du cours est une **application qui tourne directement sur le casque** — sans PC, sans câble, sans Wi-Fi. Dès la S2, l'élève compile un APK, l'installe une fois par câble USB, puis le lance depuis la bibliothèque du casque, n'importe où.

| Chemin | Rôle dans le cours | Ce qu'il permet | Limites |
|--------|--------------------|-----------------|---------|
| **Application autonome** (APK) | **La cible** : jalons, cabinet, projet, présentation | Seule mesure réelle de la performance; aucune dépendance au PC ni au réseau le jour de la présentation | Plusieurs minutes par compilation; un câble USB pour l'installation |
| **Simulateur** — *XR Interaction Simulator*; *XR Simulation* d'AR Foundation pour la RM | Outil quotidien | Tester interactions et logique au clavier et à la souris; personne n'attend après un casque | Ne dit rien du confort ni de la performance |
| **Lien PC** — Meta Horizon Link ou Steam Link | Confort optionnel | Voir le résultat dans le casque sans compiler | Logiciel tiers à installer; mesure la performance du PC, pas celle du casque |

!!! tip "Conséquence : la question du lien devient secondaire"
    Avec le simulateur pour itérer et l'APK pour valider, **le cours peut se donner sans aucun lien PC**. Si un lien est installé, il accélère l'itération; s'il ne l'est pas, rien dans la séquence ni dans les évaluations ne change. Le projet utilise **OpenXR + XRI + AR Foundation** (paquet *Unity OpenXR: Meta*), indépendants du fabricant et du lien.

Si un lien est retenu malgré tout :

| | Meta Horizon Link | Steam Link |
|---|---|---|
| Connexion | Câble USB-C ou Air Link (Wi-Fi) | Wi-Fi 5 GHz avec le PC en Ethernet; câble USB-C en **bêta publique** depuis septembre 2026 |
| *Passthrough* dans l'éditeur | Oui — fonctions développeur, compte développeur requis | Non |
| Risques en laboratoire | Installation et mises à jour du logiciel Meta; réglages développeur qui se déplacent d'une version à l'autre | Réseau Wi-Fi du collège; statut bêta du mode câblé |

### Le parc : Quest 2 et Quest 3

Le parc mélange deux modèles. Le cours en fait une contrainte de conception plutôt qu'un problème :

| | Quest 2 | Quest 3 |
|---|---|---|
| Performance | **Référence du cours** : ce qui tient sur Quest 2 tient sur Quest 3 | Marge supplémentaire |
| *Passthrough* | Noir et blanc | Couleur |
| Plans et boîtes (configuration de l'espace) | Oui, configuration manuelle | Oui, assistée par balayage |
| Maillage de la pièce, profondeur, occlusion | Non | Oui |
| Suivi des mains, multijoueur | Oui | Oui |

* Chaque APK cible **les deux modèles** (OpenXR, appareils visés : Quest 2 et Quest 3).
* La cible de performance se mesure **sur Quest 2**.
* Une équipe qui choisit la RM et exploite le maillage ou l'occlusion présente sur Quest 3, sur entente au dossier.

!!! warning "Fin des nouvelles fonctionnalités pour le Quest 2"
    Meta a annoncé qu'Horizon OS v2.13 est la dernière mise à jour de fonctionnalités du Quest 2, déployée d'ici mars 2027 — donc pendant la session — avec des correctifs de sécurité jusqu'à la fin de 2027. Aucun impact sur le cours : les casques restent fonctionnels, et OpenXR n'a besoin d'aucune API récente. C'est toutefois un signal pour les prochains achats d'équipement.

### Les assets : Synty

La bibliothèque de base reste **Synty Studios (POLYGON)**, déjà maîtrisée au 301 (import, conversion des matériaux vers URP). Elle convient particulièrement au casque autonome : géométrie légère et une texture-palette partagée par la plupart des objets, donc peu de matériaux et peu d'appels de rendu — ce qui compte sur Quest 2.

Les modèles faits par les élèves (582-314) s'intègrent au style Synty : même échelle, pivots propres, et **UV posés sur la palette Synty** pour partager son matériau. Le modèle maison se fond visuellement dans le décor (sens esthétique) et ne coûte presque rien en performance.

### Les équipes

* **Taille : 2 ou 3.** Formées par les élèves à la fin de la S5, complétées par l'enseignant au besoin. Une équipe de 1 est une exception autorisée par l'enseignant.
* **Le cahier des charges suit la taille de l'équipe** : le nombre de systèmes programmés égale le nombre de membres. Une équipe de 3 ne fait pas une expérience « plus grosse » : elle porte un système de plus.
* **Chaque membre porte un système**, nommé au dossier de conception :
    * Interactions et objets — saisie, socles, mécanismes
    * Déplacement et confort — locomotion, options de confort, recentrage
    * Flux de l'expérience — accueil, menu, transitions, sauvegarde
    * Ambiance programmée — son, lumière et particules réactives
    * Réalité mixte — plans, ancres, passage RM ↔ RV
    * Narration — Timeline, personnages, déclencheurs scénarisés

    Porter un système ne veut pas dire le faire seul : son porteur en répond, l'écrit, et l'explique à l'oral.
* **Git à plusieurs, c'est nouveau.** Au 301, chaque élève avait son propre répertoire : personne n'a encore vécu de conflit. Un atelier pratique (S8) les provoque volontairement, avant que la production ne commence — voir le [détail de la S8](#s8-travailler-a-plusieurs-git-en-equipe-et-pipeline-synty).
* **Traces** : *issues* assignées nominativement, *pull requests* revues par un coéquipier. La revue de code est la forme concrète de l'esprit d'équipe, et une façon d'apprendre à lire le code des autres.
* **Co-évaluation** à F2 (formative) et à la S15, qui informe le critère *Esprit d'équipe*; la note reste attribuée par l'enseignant à partir des traces.

### La sortie (S6) — une étude de terrain

La sortie est conservée et devient le pivot entre la phase individuelle et la conception. Les équipes, formées la semaine précédente, la vivent ensemble et la documentent avec la [grille commune](#la-grille-commune-danalyse). Fenêtre visée : **semaine du 8 mars 2027** (voir le [calendrier provisoire](#calendrier-provisoire)).

**Vérification des dates (décembre 2026)** :

* **Expériences temporaires du Vieux-Port** (Expériences Infinity, 2, rue de la Commune Ouest — le lieu de la sortie précédente; Panorama Expérience au Grand Quai) : les expériences actuelles se terminent le **17 janvier 2027**, et **aucune programmation n'est annoncée** pour février et mars. *L'expérience Black Mirror* n'y est plus présentée.
* **Centre PHI** : programmation RV de l'hiver 2027 non annoncée.
* **Zero Latency Montréal** (910, rue Jean-Talon Est) — RV multijoueur à déplacement libre, **ouvert à l'année**, groupes jusqu'à 60 personnes. Accès direct par la ligne orange, du métro Montmorency à Jean-Talon. Prix public d'environ 86 $ par personne; tarif de groupe à demander.
* **Escaparium Laval** (5545, boul. des Rossignols) — jeux d'évasion, dont des **jeux d'évasion en RV**, ouvert à l'année. Offre RV précise (nombre de joueurs, durée) à vérifier.

**Recommandation** : réserver dès maintenant une option ouverte à l'année — **Zero Latency** en premier choix — puis basculer vers une exposition si le Vieux-Port ou PHI annoncent une programmation en janvier. Zero Latency est une arène de jeu plutôt qu'une exposition : l'angle narratif et culturel est plus faible, mais c'est exactement ce que la S12 reproduira à petite échelle — plusieurs personnes, un même espace réel, un même monde virtuel. L'analyse porte alors sur la colocalisation, la sécurité, les avatars et la coopération.

### Rituels hérités du 301

* **GitHub** dès la S2 (répertoire individuel), puis répertoire d'équipe à la S8; *devlog* dans le README, tableau **GitHub Projects** priorisé MoSCoW, commit de fin de séance.
* **Fin de séance — « passer le casque »** : 10 minutes, un élève d'une autre équipe essaie, l'image du casque est diffusée à l'écran (*casting*). En XR, celui qui construit ne voit jamais ce que voit le nouveau venu.
* **Jalons formatifs** : matière en première partie, rotation de l'enseignant ensuite; avis écrit et *issues* `must` / `should` **assignées à un membre précis**.
* **Hygiène et sécurité** : zone dégagée, limite de jeu, lingettes, droit d'arrêter à tout moment sans justification.
* **Travail hors classe en production : individuel, sur son système.** Coordonner une équipe hors des heures de cours est difficile; le travail d'équipe se fait donc en classe, et chaque membre avance seul, à la maison, les *issues* du système qu'il porte (environ 2 h par semaine), puis ajoute une entrée au *devlog*. Commits et *issues* fermées en font la trace; elle n'est pas notée à part, mais elle est regardée à chaque jalon. Voir [Charge de travail](#charge-de-travail-2-2-2).

### Limites volontaires

| Sujet | Ce qu'on fait | Ce qu'on ne fait pas | Séance |
|-------|---------------|----------------------|--------|
| **Multijoueur** | Une séance guidée : concepts réseau, un objet partagé codé par équipe, expérience colocalisée au Grand studio | Exigence du projet d'équipe; matchmaking en ligne; ancres spatiales partagées | S12 |
| **SDK Meta** (Building Blocks, Interaction SDK, MR Utility Kit, colocalisation) | Présentation; permis à une équipe qui le justifie au dossier | Enseignement — le cours reste sur OpenXR + XRI, portable entre casques | S5, S12 |
| **Mains** | Poke, pincement, saisie par XRI et XR Hands | Reconnaissance de gestes sur mesure | S2, S10 |
| **Shaders** | Une recette (dissolution ou portail) copiable | Théorie des nœuds | S9 |
| **Autres moteurs et plateformes** (Unreal, WebXR, Android XR, visionOS) | Panorama et critères de choix | Développement | S1 |

---

## Déroulement des 15 séances

### Phase 1 — Entrer dans le casque (S1–S2)

| # | Séance | Cœur de la séance | Jalon |
|---|--------|-------------------|-------|
| 1 | [L'immersion et le casque](./cours01.md) | Continuum réel-virtuel, présence, confort, **premier contact**, lancement du carnet, installation | |
| 2 | [Une application qui vit dans le casque](./cours02.md) | XR Origin, **premier APK autonome**, Quest 2 et 3, casse-tête d'experts sur les Starter Assets | :material-check-decagram: **Premier build (5 %)** — vérifié au début de la S3 |

### Phase 2 — Programmer l'interaction (S3–S5) · individuel

| # | Séance | Cœur de la séance | Jalon |
|---|--------|-------------------|-------|
| 3 | [Événements : du CES au C#](./cours03.md) | Modèle événementiel, événements XRI, références, collisions, débogueur | Kata 1 |
| 4 | [Temps, conditions et états](./cours04.md) | Minuteries, distance et regard, machine à états, Input System, son et particules par code | Kata 2 |
| 5 | [Réalité mixte : le monde réel comme donnée](./cours05.md) | *Passthrough*, plans, ancres, *raycast*, passage RM ↔ RV · **formation des équipes** | Kata 3 · :material-check-decagram: **Carnet d'essais (5 %)** — remis la veille de la S5 |

### Phase 3 — Voir, puis concevoir (S6–S7)

| # | Séance | Cœur de la séance | Jalon |
|---|--------|-------------------|-------|
| 6 | [Sortie : étude de terrain](./cours06.md) | Sortie en équipe, grille commune | |
| 7 | [Concevoir l'expérience en équipe](./cours07.md) | Retour carnets et sortie, narration spatiale, storyboard spatial, *bodystorming*, charte d'équipe · **défense de code (rotation)** | :material-check-decagram: **Cabinet de curiosités (25 %)** — remis la veille de la S7 |

### Phase 4 — Produire couche par couche (S8–S12) · équipe

| # | Séance | Cœur de la séance | Jalon |
|---|--------|-------------------|-------|
| 8 | [Travailler à plusieurs : Git en équipe et pipeline Synty](./cours08.md) | **Atelier de conflits Git**, branches et *pull requests*, Synty et modèles maison, budgets Quest 2 · validation des dossiers | :material-check-decagram: **Dossier de conception (5 %)** — remis avant la S8 |
| 9 | [Lumière, ambiance et performance](./cours09.md) | URP sur casque autonome, éclairage cuit, effets plein écran en RV, particules, profilage sur Quest 2 | :material-comment-check: **F1 — Prototype jouable** |
| 10 | [Son spatial, interface et rétroaction](./cours10.md) | Spatialisation, mixeur par code, UI dans le monde, menus, fondus, chargement asynchrone, haptique | |
| 11 | [Raconter dans l'espace](./cours11.md) | Guider l'attention, Timeline et Animator par code, vidéo, accueil, accessibilité | :material-comment-check: **F2 — Tranche verticale** + rétroaction objectif 1 |
| 12 | [Ensemble dans le même espace](./cours12.md) | **Multijoueur colocalisé** : état partagé, propriété, RPC, un objet par équipe, expérience au Grand studio | |

### Phase 5 — Finir et présenter (S13–S15)

| # | Séance | Cœur de la séance | Jalon |
|---|--------|-------------------|-------|
| 13 | [Tests utilisateurs et alpha](./cours13.md) | Tests croisés, confort, compatibilité Quest 2 ↔ Quest 3, débogage sur le casque, puis atelier | :material-comment-check: **F3 — Alpha** + rétroaction objectif 2 |
| 14 | [Production libre](./cours14.md) | Atelier, gel des fonctionnalités, *release candidate*, capsules optionnelles, répétition | :material-comment-check: **F4 — Bêta / RC** |
| 15 | [Présentations orales](./cours15.md) | Démonstrations au Grand studio | :material-check-decagram: **Projet final (60 %)** |

:material-check-decagram: évaluation sommative &nbsp;·&nbsp; :material-comment-check: jalon formatif avec rencontre d'équipe

!!! note "Le prix du multijoueur : une séance libre"
    La S12 multijoueur fait passer les séances entièrement libres de deux à une (S14); la S13 reste en bonne partie consacrée au projet, puisque les tests portent sur l'alpha de chaque équipe. Pour retrouver deux séances libres, il suffit de retirer la S12 et de ramener les tests utilisateurs à la S12 — le reste de la séquence ne bouge pas.

---

## Calendrier provisoire

Le calendrier officiel H2027 de Montmorency n'a pas été trouvé en ligne. Les dates ci-dessous supposent un **début le lundi 25 janvier 2027** et une **relâche du 1er au 5 mars** (les dates retenues par plusieurs cégeps pour l'hiver 2027). Elles indiquent la semaine, pas le jour.

| Séance | Semaine du | Jalon ou repère |
|--------|------------|-----------------|
| S1 | 25 janvier | Premier contact, lancement du carnet |
| S2 | 1er février | Premier build |
| S3 | 8 février | Kata 1 |
| S4 | 15 février | Kata 2 |
| S5 | 22 février | Kata 3, carnet remis, formation des équipes |
| — | 1er mars | **Relâche** (à confirmer) — aucun travail prévu |
| S6 | 8 mars | **Sortie** |
| S7 | 15 mars | Cabinet remis, défense de code |
| S8 | 22 mars | Dossier remis, atelier Git — *Vendredi saint le 26 mars* |
| S9 | 29 mars | F1 — *Lundi de Pâques le 29 mars* |
| S10 | 5 avril | |
| S11 | 12 avril | F2 |
| S12 | 19 avril | Multijoueur au Grand studio |
| S13 | 26 avril | F3 — alpha |
| S14 | 3 mai | F4 — gel |
| S15 | 10 mai | Oral au Grand studio |

Les semaines du 17 et du 24 mai absorbent les reprises de jours fériés (Pâques, Journée nationale des patriotes le 24 mai) et les jours d'évaluation, jusqu'à la fin de mai.

---

## Charge de travail (2-2-2)

La pondération 2-2-2 donne, sur 15 semaines, environ **30 h de théorie, 30 h de laboratoire et 30 h de travail hors classe**. La règle se respecte sur l'ensemble de la session, pas semaine par semaine : une semaine légère peut être compensée par une plus chargée plus tard. Les heures ci-dessous sont des estimations.

| Séance | Théorie | Labo | Hors classe, avant la séance suivante | h |
|--------|:-------:|:----:|----------------------------------------|:---:|
| S1 | 2 | 2 | Terminer l'installation et le projet dans le simulateur; une expérience du carnet | 1,5 |
| S2 | 1,25 | 2,75 | Finaliser le premier build (évaluation 1); une expérience du carnet | 2 |
| S3 | 2 | 2 | Terminer le kata 1; une expérience du carnet | 2 |
| S4 | 2 | 2 | Terminer le kata 2; fiches et synthèse du carnet (remise) | 2,5 |
| S5 | 1,5 | 2,5 | Terminer le kata 3; habiller le cabinet (modèle maison, son, particules) | 2 |
| *Relâche* | — | — | *Aucun travail prévu* | 0 |
| S6 | 1,5 | 2,5 | Finaliser le cabinet, compiler l'APK, préparer la défense de code | 3 |
| S7 | 1,75 | 2,25 | Dossier de conception — chaque membre rédige la partie de son système | 2,5 |
| S8 | 1,5 | 2,5 | Son système au stade « fonctionne, mais laid » pour F1 | 2 |
| S9 | 2 | 2 | *Issues* de F1; passe lumière et performance sur sa partie | 2 |
| S10 | 2 | 2 | Sa part de la tranche verticale (F2) | 2,5 |
| S11 | 1,5 | 2,5 | *Issues* de F2; lecture préparatoire sur le multijoueur (30 min) | 2 |
| S12 | 1,25 | 2,75 | Son système branché pour l'alpha (F3) | 3 |
| S13 | 1 | 3 | *Issues* de F3 et observations des tests | 2 |
| S14 | 0,75 | 3,25 | Version finale, README, carte de preuves, vidéo commentée, préparation de l'oral | 3 |
| S15 | *Évaluation* | *Évaluation* | — | — |
| **Total** | **≈ 22** | **≈ 34** | | **≈ 32** |

**Hors classe : la cible est atteinte** (environ 32 h pour 30 visées). La charge est régulière, avec trois pointes assumées avant une remise : le cabinet (S6 → S7), l'alpha (S12 → S13) et la remise finale (S14 → S15). Le carnet d'essais et la production supposent un accès aux casques hors des heures de cours — par le prêt ou un laboratoire ouvert.

**En classe : le laboratoire déborde sur la théorie** (environ 22 h contre 34, plus les 4 h de l'oral). L'écart vient presque entièrement des séances de production libre demandées (S13–S14), de la sortie et de la séance multijoueur, qui sont par nature des séances de pratique. Les phases d'enseignement (S1–S11) restent proches du 2-2.

!!! note "Pour se rapprocher de 30-30 en classe"
    Il suffirait de transformer la S14 en séance de matière (capsules obligatoires plutôt qu'optionnelles) : environ 25 h de théorie contre 31 h de laboratoire. Le prix : la dernière séance libre disparaît. L'écart actuel est donc le coût direct de la séance libre — un choix à faire, pas un défaut à corriger.

---

## Détail des séances

### S1 — L'immersion et le casque

* Accueil, plan de cours, **règles du casque** : sécurité, hygiène, prêt de casques
* **Le continuum réel-virtuel** (Milgram et Kishino) : RA, virtualité augmentée, RV; XR comme terme parapluie; ce que « réalité mixte » veut dire aujourd'hui (*passthrough* et compréhension de la pièce)
* **Immersion et présence** : l'immersion est une propriété du système, la présence est la réponse de la personne (Slater) — illusion de lieu et illusion de plausibilité
* **Applications** : jeu, formation et simulation, santé, patrimoine et culture, art immersif, industrie
* **Panorama des appareils** : casques autonomes, reliés au PC, lunettes; *passthrough*, suivi des mains — à actualiser à la rentrée
* **Logiciels et choix du logiciel** : Unity, Unreal, WebXR, SDK propriétaires; critères (plateforme visée, compétences, licence, écosystème); pourquoi Unity ici
* **Le mal des simulateurs** : conflit vestibulo-visuel, facteurs aggravants (accélérations imposées, chute d'images par seconde, latence), et pourquoi le confort est une contrainte de conception, pas un détail
* **Premier contact (rotation)** : pour une bonne partie du groupe, c'est une première. Réglages (courroie, écart pupillaire, limite de jeu), puis une expérience d'accueil courte et immobile, puis une expérience RV; sur Quest 3, une expérience RM. Les deux premières fiches du **carnet d'essais** sont remplies en classe avec la grille commune.
* **Installation** : Unity Hub, Unity 6 LTS en vigueur et module Android; projet à partir du gabarit VR ou *Mixed Reality*; Starter Assets XRI 3.x; premier test dans le simulateur

**Hors classe (≈ 1 h 30)** : terminer l'installation et le projet dans le simulateur; une expérience du carnet d'essais (prêt de casques).

### S2 — Une application qui vit dans le casque

* **XR Origin** : caméra suivie, origine du suivi (plancher ou appareil), hauteur, **échelle réelle** — 1 unité = 1 mètre, un rappel qui sert aussi pour l'export depuis Maya
* **Configuration** : XR Plug-in Management, OpenXR, profils d'interaction, *Project Validation*, profil de build Android / Meta Quest, appareils visés **Quest 2 et Quest 3**
* **Une application autonome** :
    * compilation de l'APK et installation par câble USB (*Build and Run*) — une seule fois
    * l'application apparaît dans la bibliothèque du casque (sources inconnues) et se lance **sans PC, sans câble, sans Wi-Fi**
    * ce qui exige un réseau (multijoueur, ancres partagées) et ce qui n'en exige pas
* **Dépannage de configuration** (savoir essentiel) : mode développeur, autorisation USB, câble de données, pilotes, APK qui refuse de s'installer
* **Itérer sans attendre un casque** : le simulateur au quotidien; le lien PC, s'il est installé
* **Casse-tête d'experts** *(activité reprise de l'ancien cours)* sur la scène de démonstration des Starter Assets. Chaque groupe d'experts maîtrise un système, puis l'enseigne à son groupe d'origine :
    * saisie, types de mouvement, *attach transform*, socles
    * *poke* et interface
    * téléportation (zones et ancres)
    * déplacement continu, rotation par crans ou continue, **vignette de confort**
    * grimper
* **Synthèse de l'enseignant** (15 min) : ce que chaque système règle, et quand le choisir
* **Classement** : convention `Assets/_/` du 301; répertoire GitHub individuel

!!! note "Pourquoi un casse-tête d'experts"
    Les Starter Assets livrent déjà presque tout : le travail n'est pas de construire ces systèmes, mais de comprendre leurs réglages et de choisir. Le casse-tête couvre cinq systèmes en une séance et oblige chacun à en expliquer un — une bonne mise en bouche pour la défense de code.

**Hors classe (≈ 2 h)** : finaliser le premier build (évaluation 1); une expérience du carnet.

### S3 — Événements : du CES au C#

* **Le modèle événementiel** : qui émet, qui écoute; `UnityEvent` dans l'Inspector
* **Événements XRI** : *Hover*, *Select*, *Activate* → une méthode écrite par l'élève; lire les arguments (`SelectEnterEventArgs`)
* **Références** : `[SerializeField]` plutôt que `public`, `GetComponent` et `TryGetComponent`, références nulles, `RequireComponent`
* **Collisions par code** : `OnTriggerEnter` / `OnTriggerExit`, `OnCollisionEnter` et la vitesse relative (un son d'impact proportionnel à la force — la physique est immédiatement perceptible en XR), tags et calques
* **Déboguer** : `Debug.Log` avec contexte, puis le **débogueur** et ses points d'arrêt
* **Kata 1 — Le mini-CES** : `ZoneEvenement.cs` qui expose `onEnter` / `onExit` filtrés par tag; un objet qui réagit à sa saisie et à son lâcher. → curiosités 1 et 2

**Hors classe (≈ 2 h)** : terminer le kata 1; une expérience du carnet.

### S4 — Temps, conditions et états

* **Le temps** : `Time.deltaTime`, minuterie accumulée, coroutines; `Awaitable` en mention
* **L'espace comme condition** : `Vector3.Distance`; produit scalaire entre la direction du regard et un objet → déclencher *quand l'utilisateur regarde*
* **États** : `enum` + `switch`, une machine à états simple — la même logique que l'Animator du 301, maintenant écrite
* **Contrôle par code** : `AudioSource` (lecture, hauteur, volume), paramètre exposé du mixeur et *snapshots* (`TransitionTo`); `ParticleSystem` (lecture, débit d'émission, couleur)
* **Input System** : `InputActionReference` sur un bouton de manette, événements `performed` et `canceled`; pourquoi ne jamais coder une touche de clavier en dur dans un projet XR
* **Kata 2 — L'objet qui s'éveille** : regardé pendant deux secondes, il passe d'un état à l'autre, et chaque état change son son et ses particules. → curiosités 3 et 4

**Hors classe (≈ 2 h 30)** : terminer le kata 2; compléter les fiches et la synthèse du carnet (remise la veille de la S5).

### S5 — Réalité mixte : le monde réel comme donnée

* **RA mobile et RM au casque** : ce qui change quand le monde réel entoure l'utilisateur au lieu de tenir dans un écran
* **Passthrough** : activation par AR Foundation et *Unity OpenXR: Meta*; noir et blanc sur Quest 2, couleur sur Quest 3
* **Comprendre la pièce** : configuration de l'espace sur le casque (manuelle sur Quest 2, assistée sur Quest 3), plans et leur classification (sol, mur, table), boîtes englobantes, **ancres**; maillage et occlusion sur Quest 3 seulement; autorisation des données spatiales
* **Tester** : *XR Simulation* dans l'éditeur, puis une compilation planifiée sur le casque
* **Code** : *raycast* de la manette vers les plans détectés, instanciation sur une surface réelle; parcourir une liste de plans pour trouver la plus grande table; s'abonner aux changements de plans
* **Passer de la RM à la RV** : fondu entre *passthrough* et environnement virtuel — la « porte » entre les deux est un procédé de récit en soi
* **Kata 3 — Ma table devient un monde** : poser une curiosité sur une surface réelle, ou ouvrir un passage RM → RV. → curiosité 5 (ou action de manette pour qui reste en RV)
* **Formation des équipes** en fin de séance

**Hors classe (≈ 2 h)** : terminer le kata 3; habiller le cabinet (modèle maison, son, particules). La relâche n'est pas comptée : aucun travail n'y est prévu.

### S6 — Sortie : étude de terrain

* Sortie en groupe, par équipe — voir [La sortie](#la-sortie-s6-une-etude-de-terrain)
* **Grille commune** remplie sur place, complétée en équipe; à Zero Latency, l'accent porte sur l'axe *Social* : avatars, coopération, gestion de l'espace partagé, sécurité
* **Logistique** : tenue confortable, chaussures fermées, aucun sac à dos, titres de transport, arrivée 15 minutes à l'avance

**Hors classe (≈ 3 h)** : finaliser le cabinet de curiosités, compiler l'APK, préparer la défense de code (remise la veille de la S7).

### S7 — Concevoir l'expérience en équipe

* **Retour sur les carnets et la sortie** : ce qui a créé la présence, ce qui l'a brisée, ce que chaque équipe veut reprendre et éviter
* **Narrer dans l'espace** :
    * l'utilisateur tient la caméra — pas de cadrage, pas de coupe : l'attention se guide par le son, la lumière, le mouvement, le regard des personnages
    * le rôle donné à l'utilisateur : témoin, acteur, personnage
    * le spectre récit dirigé ↔ exploration libre, et l'agentivité
    * apprendre les contrôles dans la fiction plutôt que par un tutoriel
    * interface diégétique ou spatiale
* **Méthodes de conception XR** : **storyboard spatial** (plan vue de dessus + séquence + zone d'attention), **bodystorming** (jouer physiquement l'expérience dans le local avec des objets), durée cible et colonne `Won't`
* **Charte d'équipe** : systèmes et porteurs, canal de communication, règle de décision, définition de « terminé », marche à suivre si un membre décroche (*issue* → rencontre d'équipe → enseignant)
* **Rotation — défense de code** (5 min par élève) pendant l'atelier de conception

**Hors classe (≈ 2 h 30)** : dossier de conception, remis avant la S8 — chaque membre rédige la partie qui décrit son système.

!!! warning "Une séance chargée"
    La défense de code demande environ 2 h 30 pour un groupe de 30. La partie magistrale est donc limitée à une heure; l'atelier de conception est conçu pour tourner sans l'enseignant. Si la rotation déborde, elle se termine pendant la première heure de la S8.

### S8 — Travailler à plusieurs : Git en équipe et pipeline Synty

**Bloc 1 — Atelier de conflits Git (environ 90 min)**

Au 301, chaque élève avait son répertoire; ici, pour la première fois, plusieurs personnes modifient le même projet. L'atelier provoque les conflits volontairement, sur un projet jetable, avant que le vrai projet ne soit en jeu.

* **Mise en place** : répertoire d'équipe dans l'organisation GitHub du cours; un seul membre crée le projet Unity; **même version d'Unity pour tous**; `.gitignore` Unity; `.gitattributes` qui active *Smart Merge* (UnityYAMLMerge) pour les scènes et *prefabs*, et Git LFS pour les fichiers lourds; invitation des coéquipiers
* **Comprendre** : un conflit, c'est deux modifications de la même ligne depuis un ancêtre commun; pourquoi les scènes Unity en produisent autant (format YAML — déplacer un objet modifie des dizaines de lignes)
* **Exercice en trois temps** (reprend et prolonge l'exercice de l'ancien cours) :
    1. **Conflit dans un script** : deux membres modifient la même ligne → résolution ligne par ligne dans l'éditeur de fusion. Le cas le plus lisible : on voit ce qu'est un conflit.
    2. **Conflit dans une scène** : un membre ajoute un cube, l'autre une sphère, dans la même scène → résolution par UnityYAMLMerge avec les scripts `fix-conflict` de l'ancien cours; puis démonstration de ce qui arrive si on choisit simplement « ma version » : le travail de l'autre disparaît.
    3. **Le conflit évité** : même exercice, mais chacun travaille dans son *prefab* → aucun conflit. La prévention bat la résolution.
* **Branches et pull requests** : une branche par fonctionnalité, *pull request*, revue par un coéquipier, fusion; branche `main` protégée (revue obligatoire)
* **Règles d'équipe affichées** : *pull* avant de commencer; commits petits et fréquents; *push* en fin de séance; ne jamais committer `Library/`; toujours committer les `.meta`; une scène = un propriétaire; scènes additives par système; prévenir avant d'ouvrir la scène d'un autre
* **Fichiers lourds** : GitHub refuse tout fichier de plus de 100 Mo — attention aux FBX, aux textures et aux vidéos

**Bloc 2 — Synty et modèles maison**

* Synty comme bibliothèque de base (acquis du 301 : import, conversion URP); pourquoi il convient au Quest 2 : géométrie légère, texture-palette partagée
* **Intégrer ses modèles Maya** au style Synty : unités et facteur d'échelle, pivot, axe vertical, normales; **UV sur la palette Synty** pour partager son matériau
* **Animations** : FBX importés, personnages Synty, Mixamo (acquis)
* **Budgets du casque autonome**, mesurés sur Quest 2 : triangles, matériaux, appels de rendu, compression des textures pour Android

**Atelier** : validation des dossiers (10 min par équipe, puis verrouillage); greybox à l'échelle réelle testée sur le casque; backlog MoSCoW avec *issues* assignées.

**Hors classe (≈ 2 h)** : amener son système au stade « fonctionne, mais laid » pour F1.

### S9 — Lumière, ambiance et performance

* **URP sur casque autonome** : rendu stéréo, anticrénelage, éclairage cuit ou temps réel, *Light Probes*, *Reflection Probes*, ombres et leur coût, skybox, brouillard
* **En RM** : faire tenir un objet virtuel dans la lumière réelle; ombre portée sur le plancher réel
* **Effets plein écran en RV** : ce qui fonctionne (*tonemapping*, ajustements de couleur, *bloom* modéré, vignette) et ce qui rend malade ou coûte trop cher (*motion blur*, profondeur de champ, aberration chromatique forte) — l'œil fait sa propre mise au point
* **Particules** : budget, surdessin des transparences, collisions
* **Mesurer sur Quest 2** : au moins 72 images par seconde tenues; Profiler connecté au casque, *Frame Debugger*, superposition de mesures sur le casque
* **Optimiser le son** : compression, mode de chargement, nombre de voix simultanées
* **Shader** : une recette copiable (dissolution ou portail)
* **Code de la séance** : `ObjectPool<T>`; jamais de `Find` ni de `GetComponent` dans `Update`; mesurer avant d'optimiser

!!! abstract "Jalon formatif F1 — Prototype jouable"
    Greybox complète sur le casque, parcourable du début à la fin; chaque membre montre son système au stade « fonctionne, mais laid »; APK installé. Premier contrôle de *scope* : une expérience trop grosse se voit ici.

**Hors classe (≈ 2 h)** : *issues* de F1; passe lumière et performance sur sa partie.

### S10 — Son spatial, interface et rétroaction

* **Son spatial** : *spatial blend*, atténuation, spatialisation binaurale, réverbération par zone; le son comme guide d'attention; *snapshots* par zone déclenchés par code
* **Interface virtuelle** : Canvas en espace monde, distance et taille de lecture confortables, *poke* sur les boutons, menu au poignet, panneau qui suit le regard sans s'y coller
* **Transitions entre scènes** : fondu au noir qui ne retire jamais le contrôle de la tête, `SceneManager.LoadSceneAsync`, scène persistante et scènes additives
* **Persistance** : `DontDestroyOnLoad`, classe statique, *ScriptableObject*, `PlayerPrefs` (acquis)
* **Rétroaction multimodale** : main (haptique), oreille, œil sur un même événement — l'équivalent XR du *juice* du 301
* **Code de la séance** : un `ScreenFader` (coroutine + chargement asynchrone), un gestionnaire de menu à événements, `HapticImpulsePlayer.SendHapticImpulse()` relié à un événement d'interaction

**Hors classe (≈ 2 h 30)** : sa part de la tranche verticale (F2).

### S11 — Raconter dans l'espace

* **Guider l'attention** : son spatial, lumière, mouvement, personnages; déclencheurs par regard et par position (S4) mis au service du récit
* **Timeline** et *signals* pour les moments scénarisés — sans jamais prendre le contrôle de la caméra
* **Animator piloté par le récit** : paramètres déclenchés par des événements
* **Médias visuels** : vidéo sur une surface (*Render Texture*), vidéo 360 en fond (caméra 360 du département si disponible)
* **Accueil** : apprendre les contrôles sans quitter la fiction
* **Accessibilité et confort** : mode assis, une seule main, sous-titres, options de confort exposées dans le menu
* **Code de la séance** : `Animator.SetTrigger`, `PlayableDirector.Play()`, `VideoPlayer` piloté par un événement

!!! abstract "Jalon formatif F2 — Tranche verticale"
    Un segment court mais **fini** : habillé, éclairé, sonorisé, animé, à 72 images par seconde sur Quest 2. **Rétroaction sur l'objectif 1.** Première co-évaluation (formative).

**Hors classe (≈ 2 h)** : *issues* de F2; lecture préparatoire sur le multijoueur (30 min, fournie).

### S12 — Ensemble dans le même espace

Une séance pour vivre et programmer le multijoueur **colocalisé** : plusieurs personnes dans la même pièce réelle, dans le même monde virtuel.

**Bloc 1 — Concepts (45 min)**

* Ce que le multijoueur change : il n'y a plus *un* état du monde, mais un état **partagé** qu'il faut synchroniser
* Hôte et clients; **autorité** et **propriété** d'un objet (qui a le droit de le déplacer?)
* `NetworkObject`, `NetworkTransform`, `NetworkVariable`; **RPC** — un événement qui traverse le réseau, dans la continuité directe de la S3
* Latence, et pourquoi un objet saisi change de propriétaire
* **Aligner les mondes** : tout le monde doit partager la même origine. Méthode du cours : un repère au sol et un recentrage, simple et hors ligne. Méthode de l'industrie : les ancres spatiales partagées du SDK Meta, qui demandent Bluetooth, un accès Internet et un compte développeur vérifié — présentées, pas utilisées.
* **Sécurité** : en RV, personne ne voit les autres → avatars (tête et mains) obligatoires, nombre limité de joueurs par zone. En RM, le *passthrough* — même en noir et blanc sur Quest 2 — laisse voir les autres : c'est le mode le plus sûr pour la colocalisation.

**Bloc 2 — Code (60 min)**

* Projet de base fourni par l'enseignant : gabarit Unity *VR Multiplayer* en mode réseau local, sans services en ligne
* Chaque équipe programme **un objet partagé** : saisissable par n'importe qui, propriété transférée à la saisie, et un RPC qui déclenche son et particules chez tous les joueurs
* Test **sans casque** avec *Multiplayer Play Mode* : plusieurs joueurs simulés dans l'éditeur

**Bloc 3 — Grand studio (90 min)**

* Réseau Wi-Fi **dédié, sans Internet** (routeur du département) — la seule séance du cours qui exige un réseau
* APK de classe qui réunit les objets des équipes; sessions par vagues de 6 à 8 joueurs
* Observation avec l'axe *Social* de la grille commune; comparaison avec la sortie

!!! note "Pourquoi une séance, et pas une exigence du projet"
    Le multijoueur double la complexité de tout ce qu'il touche, exige au moins deux casques pour chaque test, et un réseau — le contraire de l'application autonome visée. Une séance donne le vocabulaire, l'expérience vécue et un premier code réseau, sans mettre en jeu les projets. Une équipe qui veut aller plus loin peut le proposer au dossier; c'est accepté seulement si le prototype F1 le démontre déjà fonctionnel, sans encadrement avant la S12.

!!! tip "Prolongement possible — la salle commune"
    Chaque équipe soumet son objet partagé par *pull request* à un répertoire de classe; une équipe d'intégration fusionne et compile l'APK de classe. C'est l'atelier de conflits de la S8 appliqué à l'échelle du groupe. À réserver à un groupe à l'aise : la séance tient sans ce prolongement.

**Hors classe (≈ 3 h)** : brancher son système pour l'alpha (F3).

### S13 — Tests utilisateurs et alpha

* **Remise de l'alpha** en début de séance : APK complet
* **Pourquoi tester** : ce que l'équipe ne peut plus voir dans sa propre expérience; heuristiques d'utilisabilité appliquées à la XR (reprises du 301 et adaptées au casque)
* **Protocole** : un testeur qui n'a jamais vu l'expérience, image du casque diffusée à l'écran, réflexion à voix haute, ne jamais aider; observation avec la grille commune
* **Confort** : questionnaire court inspiré du *Simulator Sickness Questionnaire*, administré avant et après
* **Compatibilité et configuration** (savoir essentiel) : installer l'APK sur **l'autre modèle du parc** (Quest 2 ↔ Quest 3), installation neuve, autorisations, configuration d'espace manquante → message d'accueil prévu
* **Débogage sur le casque** : build de développement, journaux Android, Profiler à distance
* **Dépouillement** : bogue, friction ou préférence → *issues*, re-priorisation, colonne `Won't`
* **Atelier** pour le reste de la séance

!!! abstract "Jalon formatif F3 — Alpha"
    Tous les systèmes branchés, expérience complète du début à la fin, APK. Plus aucune fonctionnalité ajoutée après ce point. **Rétroaction sur l'objectif 2**, système par système, avec chaque porteur — et avec les observations des testeurs du jour.

**Hors classe (≈ 2 h)** : *issues* de F3 et observations des tests.

### S14 — Production libre

* **Montrer son travail XR** (30 min) : une expérience XR ne se montre pas comme un jeu à l'écran. Enregistrer dans le casque, filmer la personne qui joue, monter les deux vues côte à côte; ce que doit contenir une page de portfolio. Sert directement la vidéo commentée exigée à la S15.
* Atelier encadré, **gel des fonctionnalités**
* **Checklist de finition XR** : démarre sur le casque sans PC, recentrage correct, aucune chute d'images par seconde sur Quest 2, aucun son saturé, menu fonctionnel, fin → retour au menu, crédits
* **Capsules optionnelles** (30–45 min, non bloquantes), selon le groupe :
    * **RM asymétrique par OSC** : un coéquipier sur téléphone ou tablette agit sur le monde de la personne dans le casque — reprend les notes OSC de l'ancien cours
    * **Numériser l'espace réel** : photogrammétrie ou balayage, importation, mise à l'échelle
    * **SDK Meta** : Building Blocks, MR Utility Kit
* **Répétition générale** au Grand studio si disponible : installation, diffusion à l'écran, minutage

!!! abstract "Jalon formatif F4 — Bêta / *release candidate*"
    Contenu complet, APK de validation. Les *issues* `must` encore ouvertes sont passées en revue : ce qui reste à la fin de la rencontre est exactement ce qui sera vérifié à la S15.

**Hors classe (≈ 3 h)** : version finale, README, carte de preuves, vidéo commentée, préparation de l'oral.

### S15 — Présentations orales

* Au Grand studio, environ 12 minutes par équipe :
    * intention et rôle donné à l'utilisateur (2 min)
    * démonstration jouée en direct par une personne extérieure à l'équipe, image diffusée à l'écran (5 min)
    * **parole individuelle** : chaque membre présente le système qu'il porte, une difficulté technique et sa résolution, ce qu'il ferait autrement
    * questions
* Remise : APK, répertoire marqué `v1.0`, vidéo de démonstration commentée, README complet
* Co-évaluation finale

---

## Évaluation

| # | Évaluation | Mode | Séance | Pondération |
|---|------------|------|--------|-------------|
| 1 | **Premier build** — une application autonome sur le casque | Individuel | Vérifié au début de la S3 | **5 %** |
| 2 | **Carnet d'essais XR** | Individuel | Remis la veille de la S5 | **5 %** |
| 3 | **Cabinet de curiosités XR** + défense de code | Individuel | Remis la veille de la S7, défendu à la S7 | **25 %** |
| 4 | **Dossier de conception** | Équipe | Remis avant la S8 | **5 %** |
| 5 | **Projet final** — l'expérience immersive + oral | Équipe, avec volets individuels | S15 | **60 %** |
| | | | **Total** | **100 %** |

**61 % de la note est individuelle** (5 + 5 + 25 + 26 points individuels du projet final), et **chacun des deux objectifs est évalué individuellement** deux fois : au cabinet, puis au projet final (système porté pour l'objectif 2, oral). La PIEA (art. 5.5) est respectée sans affaiblir le travail d'équipe.

Les grilles sont **granulaires et majoritairement binaires** : une exigence fonctionne ou ne fonctionne pas. Seuls les critères d'attitude (créativité et sens esthétique, esprit d'équipe) et l'oral sont notés en qualité.

### Évaluation 1 — Premier build (5 %)

Projet configuré (OpenXR, XRI, Quest 2 et Quest 3 visés), scène avec XR Origin, un objet saisissable et un socle; **APK installé et lancé sur le casque sans PC**; vidéo de 20 secondes capturée dans le casque; répertoire GitHub public avec README. Mesure un pipeline parcouru au complet : installation, configuration, compilation.

### Évaluation 2 — Carnet d'essais XR (5 %)

* Au moins **quatre expériences**, de quatre catégories :
    1. accueil ou tutoriel (l'expérience d'accueil préinstallée du casque, par exemple)
    2. interaction physique (ex. *Elixir*, la démo de *I Expect You To Die*)
    3. récit ou documentaire (ex. *Notes on Blindness*)
    4. RM, multijoueur ou asymétrique (ex. *Keep Talking and Nobody Explodes*)
* Une fiche par expérience selon la **grille commune** (une demi-page), avec une capture
* **Synthèse** : trois choses à reprendre et trois choses à éviter dans une expérience à soi
* Les deux premières fiches sont faites en classe à la S1

### Évaluation 3 — Cabinet de curiosités XR (25 %)

Une pièce virtuelle — ou un coin de la pièce réelle, en RM — qui expose **cinq curiosités** : des objets qui font quelque chose quand on les approche, les regarde, les prend ou les pose.

| Section | Exigences | Points |
|---------|-----------|--------|
| **A — Médias** (objectif 1) | Environnement réglé (skybox et éclairage, ou *passthrough*) · au moins un modèle 3D personnel (582-314) importé à l'échelle, intégré au style Synty · une animation · un son spatialisé qui se localise · un système de particules · classement `Assets/_/` et nommage | 10 |
| **B — Programmation** (objectif 2) | Curiosité 1 : événement XRI → méthode écrite · curiosité 2 : zone déclencheuse codée (mini-CES) · curiosité 3 : condition de durée ou de regard · curiosité 4 : machine à états qui pilote son ou particules · curiosité 5 : action de manette par Input System **ou** objet posé sur une surface réelle · APK autonome fonctionnel sur le casque | 12 |
| **C — Défense de code** | Explication de deux scripts choisis par l'enseignant; une modification faite en direct (changer une condition, un délai, une cible) | 3 |

Aucune curiosité ne peut reposer sur le CES. Les trois katas (S3, S4, S5) sont **formatifs** : corrigés en classe, ils produisent les curiosités.

### Évaluation 4 — Dossier de conception (5 %)

* Intention en une phrase; public; RV ou RM; posture (assis, debout, à l'échelle de la pièce); durée visée (5 à 8 min)
* Rôle donné à l'utilisateur et parcours : **storyboard spatial** (plan vue de dessus + séquence)
* **Tableau des systèmes et de leurs porteurs**
* Médias prévus : Synty, modèles faits par l'équipe, médias externes
* Confort : déplacement choisi et justifié
* Casque de présentation (Quest 2 ou Quest 3) et justification si Quest 3 seulement
* Colonne `Won't` : trois choses que l'expérience ne fera pas
* Trois leçons tirées des carnets et de la sortie
* Charte d'équipe en annexe

### Évaluation 5 — Projet final (60 %)

**Cahier des charges commun** — liberté de thème et de forme (RV, RM, ou passage de l'une à l'autre), obligations identiques pour tous :

* **Structure** : accueil qui enseigne les contrôles, menu (interface virtuelle), au moins une transition de scène avec fondu, fin claire et retour au menu
* **Interactivité** : interactions avec des objets; au moins deux événements déclenchés par condition (durée, position ou regard); déplacement choisi et option de confort; **un système programmé par membre**
* **Médias** : environnement Synty éclairé (cuit) ou *passthrough*; au moins un modèle 3D fait par l'équipe par membre, importé et intégré au style Synty; une animation; son spatialisé et ambiance contrôlée par code; particules contrôlées par code; effets plein écran compatibles RV
* **Technique** : **APK autonome** (aucun PC, aucun réseau); 72 images par seconde tenues sur Quest 2, avec capture de mesure (ou sur Quest 3 pour une RM qui l'exige, sur entente au dossier); s'installe et démarre sur l'autre modèle du parc
* **Documentation** : README avec intention, contrôles, **crédits de tous les médias externes ou générés**, **carte de preuves** (où trouver chaque exigence en jouant), **tableau des contributions** (système ↔ membre ↔ *issues* et *pull requests*); vidéo commentée

**Contraintes dures** : une seule expérience, 5 à 8 minutes.

| Critère | Mode | Pondération |
|---------|------|-------------|
| **Intégration des médias** — objectif 1 | Équipe | 14 % |
| **Système porté** — fonctionne, lisible, expliqué par son porteur — objectif 2 | **Individuel** | 14 % |
| **Fonctionnement d'ensemble** — flux, application autonome, performance, confort — objectif 2 | Équipe | 8 % |
| **Classement et finition** — arborescence, nommage, README, crédits, carte de preuves | Équipe | 4 % |
| **Créativité et sens esthétique** — intention tenue, cohérence visuelle et sonore, usage singulier du médium | Équipe | 8 % |
| **Esprit d'équipe** — revues de code, *issues* des jalons fermées, co-évaluation | **Individuel** | 6 % |
| **Oral** — système présenté, difficulté résolue, regard critique | **Individuel** | 6 % |
| | **Total** | **60 %** |

Les critères d'intégration du devis sont tous couverts : *programmation adéquate de l'interactivité* (système porté, fonctionnement d'ensemble), *intégration juste des contenus visuels et sonores* (intégration des médias), *classement correct des fichiers* (classement et finition).

**Aucun point d'ampleur.** Une scène de plus ou un système de plus que le nombre de membres ne rapporte rien. Le chemin le plus court vers une bonne note est de livrer exactement le socle, avec une intention claire, très bien fait.

### Jalons formatifs

| # | Séance | État attendu |
|---|--------|--------------|
| **F1** | S9 | **Prototype jouable** — greybox sur le casque, du début à la fin; chaque système existe, même laid |
| **F2** | S11 | **Tranche verticale** — un segment fini à 72 images par seconde sur Quest 2 → rétroaction objectif 1, co-évaluation formative |
| **F3** | S13 | **Alpha** — tous les systèmes branchés, expérience complète, testée par des pairs → rétroaction objectif 2, système par système |
| **F4** | S14 | **Bêta / RC** — contenu complet, fonctionnalités gelées, APK de validation |

Chaque rencontre produit un avis écrit et des *issues* `must` (comptées au critère *Esprit d'équipe*) ou `should`, **assignées à un membre précis**. Une tâche d'équipe sans porteur n'est la tâche de personne.

!!! warning "Filet de sécurité"
    L'APK de F3 sert d'artéfact de repli si rien n'est remis à la S15. Un membre qui décroche se voit dès F1 : la marche à suivre de la charte s'applique, et la part individuelle de sa note ne dépend pas du reste de l'équipe.

---

## Couverture des savoirs essentiels

**Objectif 1 — Intégrer des modèles 3D, des animations et des médias visuels et sonores**

| Savoir | Séances |
|--------|---------|
| Définition de la RM, immersion, applications | S1, carnet d'essais, S6 |
| Logiciels d'intégration et choix du logiciel | S1 |
| Installation et configuration | S1, S2 |
| Création d'un environnement virtuel | S2, S8 |
| Caméra virtuelle pour la RV | S2 |
| Classement des fichiers et des médias | S2, S8 — évalué aux évaluations 3 et 5 |
| Médias visuels | S8, S11 |
| Médias sonores | S4, S10 |
| Importation et ajustement de modèles 3D et d'animations | S8 |
| Intégration de modèles 3D et d'animations | S8, S11 |
| Éclairage | S9 |
| Effets de simulation (ombres, ciel, skybox) | S9 |
| Systèmes de particules | S4, S9 |
| Effets plein écran | S9 |

**Objectif 2 — Programmer l'interactivité**

| Savoir | Séances |
|--------|---------|
| Systèmes d'interaction pour la RM | S2, S5, S12 |
| Déplacement dans l'environnement | S2 |
| Interface virtuelle (menu) | S10 |
| Transition entre des scènes | S5, S10 |
| Déclenchement d'événements par programmation selon des conditions | S3, S4, S11 |
| Interaction avec des objets | S2, S3, S12 |
| Contrôle de l'ambiance sonore par programmation | S4, S10 |
| Contrôle dynamique des particules | S4, S9 |
| Optimisation de l'ambiance visuelle et sonore | S9, S13 |
| Problèmes de compatibilité et de configuration | S2, S13 |
| Compilation | S2, puis à chaque jalon |

Tous les savoirs sont vus **avant la S13**. Les activités de rétroaction exigées ont lieu au cabinet de curiosités (S7, les deux objectifs, sommatif), puis aux jalons F2 (objectif 1) et F3 (objectif 2).

!!! note "Écart assumé au devis — effets plein écran"
    Le devis cite *motion blur* et profondeur de champ. Ces deux effets sont enseignés, mais comme **contre-indiqués en RV** : ils simulent une caméra que l'œil remplace, et ils favorisent l'inconfort. L'élève démontre le savoir en choisissant et en justifiant des effets compatibles.

---

## À valider avant la session

**Calendrier**

- [ ] Calendrier officiel H2027 : date de début, semaine de relâche, reprises de jours fériés; recaler le [calendrier provisoire](#calendrier-provisoire)

**Casques et application autonome**

- [ ] Nombre de Quest 2 et de Quest 3; idéalement un casque par équipe en production (S8–S15)
- [ ] Mode développeur activé sur chaque casque; comptes associés
- [ ] Prêt de casques **dès la S1** pour le carnet d'essais; formulaire de prêt à jour
- [ ] Accès aux casques hors des heures de cours (prêt ou laboratoire ouvert) : environ la moitié du travail hors classe en dépend
- [ ] Expériences installées sur les casques de l'école pour le carnet (liste de l'ancien cours à actualiser)
- [ ] Câbles USB-C de données pour l'installation des APK
- [ ] Lien PC (Horizon Link ou Steam Link) : **optionnel** — à installer seulement si les postes le permettent

**Laboratoire et Git**

- [ ] Version d'Unity 6 LTS installée avec le module Android — la même pour tous
- [ ] Organisation GitHub dédiée au cours, sur le modèle de celle de Web 3; protection de la branche `main` possible
- [ ] Mettre à jour les notes de l'ancien cours sur GitHub et les conflits (elles parlent encore d'HDRP et d'Unity 2022.3) et vérifier les scripts `fix-conflict` avec Unity 6
- [ ] Synty : accès de chaque élève au pack utilisé au 301; décider si le pack est committé (avec Git LFS) ou importé par chaque membre (même version obligatoire)

**Multijoueur (S12)**

- [ ] Routeur Wi-Fi dédié, sans Internet, pour le Grand studio — le réseau du collège bloque souvent les connexions directes entre appareils (à vérifier)
- [ ] Projet de base préparé et testé : gabarit *VR Multiplayer* en mode réseau local, sur Quest 2 et Quest 3
- [ ] Grand studio réservé pour la S12, la S14 (répétition) et la S15

**Sortie**

- [ ] Réserver une option ouverte à l'année (**Zero Latency Montréal** en premier choix, Escaparium Laval en second) pour la semaine du 8 mars
- [ ] Surveiller en janvier la programmation du Vieux-Port (Expériences Infinity, Panorama Expérience) et de PHI, et basculer si une exposition RV est annoncée
- [ ] Budget, tarif de groupe, formulaire de sortie du collège

**Plan de cours officiel**

- [ ] Modalités d'évaluation de la langue selon la politique départementale
- [ ] Règles de présence pour la sortie (S6), la défense de code (S7), la S12 et l'oral (S15)

---

## Médiagraphie

**Fondements**

- Milgram, P. et Kishino, F. (1994). A Taxonomy of Mixed Reality Visual Displays. *IEICE Transactions on Information and Systems*, E77-D(12), 1321–1329. — le continuum réalité-virtualité.
- Slater, M. et Wilbur, S. (1997). A Framework for Immersive Virtual Environments (FIVE). *Presence*, 6(6), 603–616. — la distinction immersion / présence.
- Slater, M. (2009). Place illusion and plausibility can lead to realistic behaviour in immersive virtual environments. *Philosophical Transactions of the Royal Society B*, 364(1535), 3549–3557.
- Jerald, J. (2015). *The VR Book: Human-Centered Design for Virtual Reality*. ACM Books / Morgan & Claypool. — conception centrée sur la personne, confort, interaction.
- LaViola, J. J. (2000). A discussion of cybersickness in virtual environments. *ACM SIGCHI Bulletin*, 32(1), 47–56.
- Kennedy, R. S., Lane, N. E., Berbaum, K. S. et Lilienthal, M. G. (1993). Simulator Sickness Questionnaire. *The International Journal of Aviation Psychology*, 3(3), 203–220.

**Documentation technique**

- [XR Interaction Toolkit 3.5](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.5/manual/index.html) | Unity.
- [Mixed Reality Template](https://docs.unity3d.com/Packages/com.unity.template.mixed-reality@latest) | Unity.
- [VR Multiplayer Template](https://docs.unity3d.com/Packages/com.unity.template.vr-multiplayer@2.1/manual/index.html) et son [journal des versions](https://docs.unity3d.com/Packages/com.unity.template.vr-multiplayer@2.2/changelog/CHANGELOG.html) (mode hors ligne / réseau local, *Multiplayer Play Mode*) | Unity.
- [Plans sur Meta Quest — Unity OpenXR: Meta](https://docs.unity3d.com/Packages/com.unity.xr.meta-openxr@2.0/manual/features/planes.html) | Unity.
- [Packages and templates for Meta Quest development (Unity 6.3)](https://docs.unity.com/en-us/engine/6000.3/manual/xr/configuring-project-for/meta-quest-develop/packages.md) | Unity.
- [Use Link for App Development](https://developers.meta.com/horizon/documentation/unity/unity-link/) | Meta.
- [Shared Spatial Anchors](https://developers.meta.com/horizon/documentation/unity/unity-shared-spatial-anchors/) | Meta.
- [Meta Is Winding Down Quest 2 & Quest Pro Support Next Year](https://uploadvr.com/meta-is-winding-down-quest-2-quest-pro-support-next-year) | UploadVR, novembre 2026.
