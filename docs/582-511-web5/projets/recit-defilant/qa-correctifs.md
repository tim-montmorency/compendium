# **Récit défilant** :material-wrench-outline:  Les correctifs *Corriger les issues reçues*

<div class="class-content-link">
  <img src="../../assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

À partir du cours 14.2, jusqu'au *dim 13 déc, 23h59*. Les issues viennent [du contrôle de la qualité](qa-recit.md).

## 1. Créer les labels { #labels }

Une seule fois par dépôt : onglet *Issues*, *Labels*, *New label*. Collez le code dans le champ *Color*.

<div style="margin:1.2em 0;">
  <table style="width:100%; border-collapse:separate; border-spacing:0 6px; font-size:.7rem;">
    <thead>
      <tr>
        <th style="text-align:left; padding:.4em .8em; opacity:.7; font-weight:600;">Label</th>
        <th style="text-align:left; padding:.4em .8em; opacity:.7; font-weight:600;">Couleur</th>
        <th style="text-align:left; padding:.4em .8em; opacity:.7; font-weight:600;">Code</th>
      </tr>
    </thead>
    <tbody>
      <tr style="background:color-mix(in srgb, #D73A4A 14%, transparent);">
        <td style="padding:.8em; border-left:5px solid #D73A4A; border-radius:4px 0 0 4px; white-space:nowrap;">
          <span style="display:inline-block; padding:.2em .7em; border-radius:999px; background:#D73A4A; color:#0a0a0a; font-weight:700;">bloquant</span>
        </td>
        <td style="padding:.8em;">rouge</td>
        <td style="padding:.8em; border-radius:0 4px 4px 0;"><code>#D73A4A</code></td>
      </tr>
      <tr style="background:color-mix(in srgb, #F66A0A 14%, transparent);">
        <td style="padding:.8em; border-left:5px solid #F66A0A; border-radius:4px 0 0 4px; white-space:nowrap;">
          <span style="display:inline-block; padding:.2em .7em; border-radius:999px; background:#F66A0A; color:#0a0a0a; font-weight:700;">majeur</span>
        </td>
        <td style="padding:.8em;">orange</td>
        <td style="padding:.8em; border-radius:0 4px 4px 0;"><code>#F66A0A</code></td>
      </tr>
      <tr style="background:color-mix(in srgb, #FBCA04 14%, transparent);">
        <td style="padding:.8em; border-left:5px solid #FBCA04; border-radius:4px 0 0 4px; white-space:nowrap;">
          <span style="display:inline-block; padding:.2em .7em; border-radius:999px; background:#FBCA04; color:#0a0a0a; font-weight:700;">mineur</span>
        </td>
        <td style="padding:.8em;">jaune</td>
        <td style="padding:.8em; border-radius:0 4px 4px 0;"><code>#FBCA04</code></td>
      </tr>
      <tr style="background:color-mix(in srgb, #1D76DB 14%, transparent);">
        <td style="padding:.8em; border-left:5px solid #1D76DB; border-radius:4px 0 0 4px; white-space:nowrap;">
          <span style="display:inline-block; padding:.2em .7em; border-radius:999px; background:#1D76DB; color:#ffffff; font-weight:700;">mobile</span>
        </td>
        <td style="padding:.8em;">bleu, pour <a href="qa-recit.md#mobile">la QA mobile</a></td>
        <td style="padding:.8em; border-radius:0 4px 4px 0;"><code>#1D76DB</code></td>
      </tr>
    </tbody>
  </table>
</div>

## 2. Trier et se répartir { #trier }

- *Un label par issue*, selon la gravité écrite en première ligne ([le tableau des gravités](qa-recit.md#gravite)). Seule votre équipe peut le faire : le testeur n'a pas ce droit.
- *Chacun s'assigne les issues de ses chapitres* (*Assignees*, à droite), selon votre matrice de responsabilités.
- *Les issues communes* (`main.js`, `data.json`, mise en page générale, `README.md`) : répartissez-les selon le travail fait jusqu'ici. Celui qui a moins contribué aux parties communes prend plus de ces correctifs : c'est le moment de rééquilibrer.
- *Dans l'ordre* : les bloquants, puis les majeurs, puis les mineurs si le temps le permet.

## 3. Corriger, sur votre branche { #chemin }

!!! danger "Un correctif = un commit = `Corrigé #N`"
    C'est la preuve de votre correctif, et c'est ce que j'évalue. Sans le `#` et le numéro, le commit n'apparaît pas dans l'issue : pour moi, le correctif n'existe pas.

    | :material-check-circle:{ style="color:#2ea043" } Oui | :material-close-circle:{ style="color:#D73A4A" } Non |
    |---|---|
    | `Corrigé #4 : l'image du loup tient dans l'écran` | `fix` |
    | `Corrigé #7 : la barre de progression atteint la fin` | `corrections QA` |
    | Un commit par issue | Un commit qui règle 5 issues d'un coup |

1. Corrigez *une* issue, puis faites *son* commit : `Corrigé #4 : ...`.
2. Ouvrez une pull request vers `main`, puis fusionnez.
3. Vérifiez le correctif *en ligne*.

!!! info "Le `#4`, c'est le numéro de l'issue, pas du scénario"
    GitHub le donne lui-même, dans l'ordre de création : `#1`, `#2`, `#3`... Dans l'issue, il est à côté du titre. Dans la liste, il est en gris, collé au nom du dépôt (`demo-chaperon-rouge#4`). Avec le `#`, GitHub relie le commit à l'issue.

!!! warning "Fusionnez avant de fermer"
    GitHub Pages publie `main`. Un correctif qui reste sur votre branche n'est pas en ligne. Une pull request peut regrouper plusieurs correctifs.

## 4. Fermer l'issue { #fermer }

<div class="grid grid-1-2">
  <img src="assets/qa-issue-fermee.webp" alt="Une issue fermée sur GitHub, titrée « S8 · Ch. 3 : l'image du loup déborde sur téléphone » : le commit « Corrige #1 » apparaît dans l'issue, puis le commentaire de fermeture, et l'état Done. Trois pastilles numérotées." data-zoom-image>
  <ol>
    <li><em>Le commit</em> apparaît tout seul dans l'issue.</li>
    <li><em>Un commentaire</em> : ce qui a été fait, et comment vous l'avez vérifié en ligne.</li>
    <li><em>Close with comment</em> : l'issue est fermée. GitHub change son état tout seul.</li>
  </ol>
</div>

!!! note "Pas corrigé?"
    C'est permis, si c'est justifié : expliquez pourquoi dans le commentaire, puis fermez l'issue.

## Remettre vos preuves { #preuves }

D'ici le *dim 13 déc, 23h59*, remettez 3 liens dans le devoir Teams *Récit défilant: QA-mes preuves: évalué 10% individuel* : *Ajouter un travail*, *Lien*, un lien à la fois, dans cet ordre.

1. Votre *rapport de tests croisé*, dans le dépôt de l'autre équipe.
2. Votre *rapport mobile*, dans votre dépôt.
3. Vos *correctifs* : la liste de vos issues fermées, dans votre dépôt. Copiez ce lien, puis remplacez les 2 mots en majuscules (`LIEN-VERS-DEPOT` et `TON-GITHUB-USERNAME`) :

```
LIEN-VERS-DEPOT/issues?q=is:issue+is:closed+assignee:TON-GITHUB-USERNAME
```

Par exemple :

```
https://github.com/marie-michelle-ouellet/demo-chaperon-rouge/issues?q=is:issue+is:closed+assignee:marie-michelle-ouellet
```

Ce lien fonctionne seulement si vous vous êtes assigné les issues que vous avez corrigées.

!!! tip "Ce que je regarde"
    Vos *2 rapports* : tous les scénarios testés, plus vos 2 scénarios supplémentaires au rapport croisé. Les issues que vous avez *écrites* : au moins 3 en QA croisée et 2 en QA mobile, claires, reproductibles, une par problème. Et les issues que vous avez *corrigées* : le commit qui cite l'issue, et le commentaire de fermeture.
