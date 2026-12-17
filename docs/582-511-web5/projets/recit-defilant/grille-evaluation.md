# **Récit défilant** :material-clipboard-text-outline:  La grille d'évaluation *Six critères, cinq niveaux*

## <span class="important-label">IMPORTANT</span> Intégrité intellectuelle et IA

![](../../assets/IA-interdite.png)

Dans le Récit défilant, l'*IA est interdite pour le code et la rédaction du cahier de charges*. Elle est permise seulement comme source d'un média, créditée dans le `README.md`.

Une utilisation de l'IA non permise, constatée ou démontrée, est un plagiat : la note **0** pour l'activité d'évaluation, selon l'article 6.1.2 de la PIEA. C'est l'engagement pris dans la Déclaration d'intégrité intellectuelle : « Je respecte toutes les consignes de réalisation des évaluations, y compris celles sur l'utilisation de l'Intelligence artificielle générative (IAg). »

En cas de doute, je vous rencontre : vous devez démontrer que vous comprenez le code et que vous l'avez écrit.

## Comment je vous évalue

- *Un seul niveau par critère.* Sous chaque critère, « Ce que je regarde » liste les indicateurs : ils ne sont pas notés un à un.
- *Les niveaux* : 
  - **Excellent** 100% 
  - **Très bien** 85% 
  - **Acceptable** 65% 
  - **En développement mais sous le seuil** 40% 
  - **Non observable** 0.
- *La qualité de la langue* est évaluée à part : une pénalité pouvant aller jusqu'à −10%.
- *Votre résultat* : après la remise finale, je vous envoie individuellement votre rapport d'évaluation en PDF : la grille complète, avec le niveau de chaque critère et le total sur 60%.

| # | Critère | % | Type |
|---|---|---|---|
| 1 | [Planification](#planification) | 5 | :material-account-group-outline: équipe |
| 2 | [Respect des échéances](#echeances) | 5 | :material-account-group-outline: équipe |
| 3 | [Produit final et présentation](#produit-final) | 15 | :material-account-group-outline: équipe |
| 4 | [Réalisation de vos zones](#zones) | 15 | :material-account-outline: **individuel** |
| 5 | [Contrôle de la qualité](#qa) | 10 | :material-account-outline: **individuel** |
| 6 | [Défense individuelle](#defense) | 10 | :material-account-outline: **individuel** |

:material-file-pdf-box: [La grille en une page (PDF)](assets/grille-recit-defilant.pdf){ target="_blank" }

## 1. Planification *5%, équipe* { #planification }

Cahier de charges *À JOUR* et storyboard V2.

Cette planificatoin est évaluée dans sa version finale.

Ce que je regarde
{ .w5-groupe }

- Un concept avec un angle (un point de vue, pas un sujet encyclopédique) et une identité visuelle prévue.
- Les chapitres : le contenu et l'animation de chacun, décrits concrètement (pas l'histoire racontée comme un film).
- La matrice de responsabilités : qui fait quoi (chapitres, média animable, composant Vue, dataviz), à jour.
- Les données et la dataviz : l'idée, le genre de données, l'API choisie.
- Les médias : sources, formats, média animable de chacun.
- Le storyboard : un cadre desktop et un cadre mobile par chapitre, le texte placé, la fiche d'annotation.

<div class="grille-niveaux" markdown>

| Excellent<br>100% | Très bien<br>85% | Acceptable<br>65% | En développement<br><span class="grille-seuil">mais sous le seuil</span><br>40% | <span class="grille-seuil">Non observable</span><br>0 |
|---|---|---|---|---|
| Complet et à jour. Le concept a un angle clair et une identité visuelle réfléchie. Chaque chapitre et chaque animation sont décrits concrètement. Le storyboard guide vraiment l'intégration. | Complet. Quelques descriptions restent générales, ou un élément n'a pas suivi l'évolution du projet. | Les parties sont là, mais plusieurs restent vagues (animations racontées plutôt que décrites, cadres mobiles incomplets, matrice floue). Concept générique. | Parties manquantes ou laissées au gabarit. Le storyboard ne permet pas de comprendre le récit prévu. | Rien de remis. |

</div>

## 2. Respect des échéances *5%, équipe* { #echeances }

5 remises : 

- cahier de charges (23 oct.),
- storyboard v2 (30 oct.),
- point de contrôle (6 nov.)
- prototype (18 nov.),
- bêta (2 déc.).

Par remise, sur un total finale de 15 : 

- Complet 3 pts
- De bonne foi 2 pts
- Bâclé 0,5 pts
- Absent 0 pt

<div class="grille-niveaux" markdown>

| Excellent<br>100% | Très bien<br>85% | Acceptable<br>65% | En développement<br><span class="grille-seuil">mais sous le seuil</span><br>40% | <span class="grille-seuil">Non observable</span><br>0 |
|---|---|---|---|---|
| 14 à 15<br>/15 | 11,5 à 13,5<br>/15 | 8 à 11<br>/15 | 3 à 7,5<br>/15 | 0 à 3<br>/15 |

</div>


## 3. Produit final et présentation *15%, équipe* { #produit-final }

Ce que je regarde
{ .w5-groupe }

- Le récit : 6 à 8 chapitres complets, du vrai texte, un fil qui se suit.
- La créativité : 
  - une identité visuelle cohérente, 
  - des animations qui racontent plutôt que décorer, 
  - au moins un moment surprenant,
  - une dataviz qui fait partie du récit.
- La technique d'équipe : 
  - phase 2 (chapitres chargés depuis `data.json`), 
  - les composants Vue en place, 
  - la dataviz avec les vraies données de l'API, 
  - au moins une extension GSAP.
- Le respect des garde-fous : 
  - épinglage, poids (10 à 15 Mo visés), responsive, mouvement réduit.
- Les crédits : chaque média est crédité dans le `README.md` (source, auteur, licence, modifications), y compris l'IA quand elle est la source d'un média.
- En ligne et fonctionnel, sans erreur dans la console.
- La présentation devant la classe : claire, dans le temps, chacun présente sa part.

<div class="grille-niveaux" markdown>

| Excellent<br>100% | Très bien<br>85% | Acceptable<br>65% | En développement<br><span class="grille-seuil">mais sous le seuil</span><br>40% | <span class="grille-seuil">Non observable</span><br>0 |
|---|---|---|---|---|
| Un récit abouti, cohérent et surprenant : les animations servent l'histoire. Toutes les exigences techniques fonctionnent, sur desktop et mobile. Présentation claire et bien partagée. | Un récit complet et soigné. Quelques faiblesses mineures : une animation décorative, un détail responsive, une transition à peaufiner. | Le récit fonctionne, mais reste générique ou inégal d'un chapitre à l'autre. Une exigence technique est incomplète (dataviz, Vue, mobile ou mouvement réduit). Présentation inégale. | Récit incomplet ou instable. Plusieurs exigences techniques manquent ou ne fonctionnent pas. | Rien en ligne, ou aucune présentation. |

</div>

## 4. Réalisation de vos zones *15%, individuel* { #zones }

Vos chapitres, votre média animable, votre composant Vue, votre code.

Ce que je regarde
{ .w5-groupe }

- Vos chapitres : complets, soignés, une animation signature qui sert le récit.
- Votre média animable : préparé par vous (calques, spritesheet ou SVG), intégré et animé.
- Votre composant Vue : fonctionnel.
- Votre code : propre, commenté dans vos mots (ce que fait chaque bloc, et pourquoi), que vous pouvez expliquer; vos chapitres sont responsives et respectent le mouvement réduit.
- Votre traçabilité : commits sur votre branche, messages clairs, pull requests.

<div class="grille-niveaux" markdown>

| Excellent<br>100% | Très bien<br>85% | Acceptable<br>65% | En développement<br><span class="grille-seuil">mais sous le seuil</span><br>40% | <span class="grille-seuil">Non observable</span><br>0 |
|---|---|---|---|---|
| Chapitres complets, soignés, responsives et lisibles en mouvement réduit; chaque animation sert le récit. Média animable préparé et animé par l'étudiant. Composant Vue fonctionnel. Code clair et *commenté dans vos mots* : chaque bloc dit ce qu'il fait et pourquoi. Commits qui racontent le travail. | Tout est en place et fonctionne. Quelques détails à peaufiner (une animation, le responsive). Code commenté, avec quelques blocs sans explication. | L'essentiel est là, mais un élément est incomplet ou fragile (un chapitre, le média animable, le composant ou le responsive). Commentaires rares, ou qui décrivent la syntaxe plutôt que l'intention. Contribution peu visible dans l'historique. | Plusieurs éléments manquent ou ne fonctionnent pas. Code non commenté. Peu de traces de contribution. | Aucune zone réalisée. |

</div>

## 5. Contrôle de la qualité *10%, individuel* { #qa }

Tester une autre équipe et votre récit sur mobile, corriger vos écarts. Preuves : devoir Teams *Récit défilant: QA-mes preuves: évalué 10% individuel* (dim. 13 déc.). [Les consignes de la remise](index.md#remise-qa).

Ce que je regarde
{ .w5-groupe }

- La QA croisée : tous les scénarios testés, rapport rempli, au moins 3 issues.
- La QA mobile : rapport mobile, au moins 2 issues avec le label `mobile`.
- La qualité des issues : scénario, étapes, attendu et obtenu, gravité.
- Les correctifs : chaque issue corrigée (un commit `Corrigé #N`) ou justifiée dans un commentaire, puis fermée.

<div class="grille-niveaux" markdown>

| Excellent<br>100% | Très bien<br>85% | Acceptable<br>65% | En développement<br><span class="grille-seuil">mais sous le seuil</span><br>40% | <span class="grille-seuil">Non observable</span><br>0 |
|---|---|---|---|---|
| Tous les scénarios testés, croisés et mobiles. Issues précises, au-delà du minimum. Toutes les issues sont traitées : corrigées (un commit `Corrigé #N` chacune) ou justifiées dans un commentaire, puis fermées. | Tous les scénarios testés, le minimum d'issues (3 + 2) bien rédigées. Presque toutes traitées : corrigées avec des commits liés, ou justifiées. | Scénarios testés en partie, rapports remis, mais des issues vagues ou incomplètes. Une partie seulement traitée, des justifications minces, ou des commits pas toujours liés à l'issue. | Rapport incomplet, moins d'issues que le minimum, peu ou pas de correctifs traçables ni de justifications. | Aucun rapport ni preuve remis. |

</div>

## 6. Défense individuelle *10%, individuel* { #defense }

Ven. 11 déc., en privé : le code (5 min, 2 demandes pigées), la traçabilité (1 min), l'auto-évaluation (2 min 30), à partir du formulaire rempli au cours 15.1. [Le déroulement](index.md#defense).

**Règle** : le niveau du critère ne peut pas dépasser celui obtenu pour le code.

Ce que je regarde
{ .w5-groupe }

- Expliquer : trouve le code demandé, explique comment il fonctionne, fait le lien entre les fichiers.
- Modifier : fait la modification en direct, sans aide, et explique pourquoi elle fonctionne.
- Traçabilité : retrouve le commit `Corrigé #N` d'une issue et dit ce qu'il change.
- Métacognition : auto-évaluation appuyée par des preuves; une difficulté réelle et un apprentissage nommés, avec le journal de bord comme appui.

<div class="grille-niveaux" markdown>

| Excellent<br>100% | Très bien<br>85% | Acceptable<br>65% | En développement<br><span class="grille-seuil">mais sous le seuil</span><br>40% | <span class="grille-seuil">Non observable</span><br>0 |
|---|---|---|---|---|
| Explique son code avec aisance et précision, dans ses mots. Modifie sans hésiter et prévoit l'effet. Retrouve le commit rapidement. Auto-évaluation lucide et prouvée. | Explique correctement, avec quelques hésitations. Réussit la modification après un court essai-erreur. Retrouve le commit. Auto-évaluation appuyée par au moins une preuve. | Sait *où* est le code, mais a de la difficulté à dire *comment* il fonctionne. Réussit la modification avec des indices, ou en partie. Commit difficile à retrouver. Auto-évaluation peu appuyée. | Ne peut pas expliquer une bonne partie de son code, ou ne réussit pas la modification, même avec des indices. Auto-évaluation vague ou contredite par ce qui est observé. | Absent au début du cours (porte fermée), ou défense impossible. |

</div>

<style>
/* Grille : 4 niveaux à 21,25%, Non observable à 15% */
.md-typeset .grille-niveaux .md-typeset__scrollwrap,
.md-typeset .grille-niveaux .md-typeset__table {
  display: block;
  width: 100%;
}
.md-typeset .grille-niveaux table:not([class]) {
  display: table;
  width: 100%;
  min-width: 30rem; /* sur mobile, le tableau défile de côté */
  table-layout: fixed;
}
.md-typeset .grille-niveaux th {
  line-height: 1.1;
  padding-top: 0.5em;
  padding-bottom: 0.3em;
}
.md-typeset .grille-niveaux th,
.md-typeset .grille-niveaux td {
  width: 21.25%;
  vertical-align: top;
}
.md-typeset .grille-niveaux th:last-child,
.md-typeset .grille-niveaux td:last-child {
  width: 15%;
}
.md-typeset .grille-seuil {
  font-weight: normal;
  font-size: 0.85em;
}
</style>
