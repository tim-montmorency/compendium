# **Récit défilant** :material-clipboard-check-multiple:  Contrôle de la qualité *Une autre équipe, puis votre récit sur mobile*

[:material-magnify-scan: Recap: contrôle de la qualité QA](qa/controle-qualite.md){ .md-button }

<div class="essentiel" markdown>
<p class="essentiel__titre">L'essentiel en 3 points</p>

1. *Au 14.1*, chaque personne teste le récit *d'une autre équipe*, en ligne, avec une liste de *scénarios*. Chaque problème devient une *issue GitHub* dans son dépôt.
2. *Au 15.1*, chaque personne teste *son propre récit, sur mobile*. Chaque problème devient une issue dans son dépôt.
3. Chacun corrige les issues de *ses* chapitres. C'est *individuel* (10 % du projet) : vos 2 rapports, vos issues et vos correctifs, remis dans le devoir [« QA : mes preuves »](#preuves).

</div>

## Les dates { #dates }

| Quand | Quoi |
|---|---|
| *mer 2 déc*, cours 14.1 | La bêta est en ligne. On lance les tests. |
| *ven 4 déc*, début du cours 14.2 | Votre rapport de tests et vos issues sont dans le dépôt de l'autre équipe. |
| *mer 9 déc*, cours 15.1 | [La QA mobile](#mobile) de votre récit, puis atelier : correctifs. |
| *ven 11 déc*, fin du cours 15.2 | Les issues sont corrigées, ou justifiées. Le devoir Teams [« QA : mes preuves »](#preuves) est remis. Pendant les défenses, le cours sert à finaliser vos correctifs. |

## Qui teste qui { #qui-teste-qui }

<!-- MM : compléter les paires d'équipes -->
Je vous donne en classe le récit que vous testez et son adresse. Les deux membres d'une équipe testent *deux équipes différentes*.

Le responsive n'est pas exigé à la bêta : on teste à l'ordinateur, mais dans *2 navigateurs* et *2 résolutions*. Je vous attribue aussi votre environnement :

- :material-account-outline: *personne 1* : Chrome, en plein écran sur le poste du local;
- :material-account-outline: *personne 2* : Firefox, en 1280 × 720 (mode d'affichage adaptatif : ++ctrl+shift+m++, puis tapez la taille en haut).

Chaque récit est donc testé par 2 personnes de 2 équipes différentes, une dans chaque environnement. Testez le récit *au complet*, en ligne, et suivez *tous* les scénarios.

!!! warning "C'est individuel, pas en équipe"
    Chacun teste seul, avec ses propres constats. Aucun test ne se copie : un rapport ou une issue repris de votre coéquipier ne compte pas.

## Les scénarios de tests { #quoi-tester }

Suivez chaque scénario, dans votre navigateur et votre résolution. Un scénario qui échoue devient une issue.

| # | Scénario | Étapes | Résultat attendu |
|---|---|---|---|
| S1 | Chargement | Ouvrez l'adresse GitHub Pages, console ouverte. | Tous les chapitres s'affichent, aucune erreur rouge. |
| S2 | Navigateur de chapitres | Cliquez chaque chapitre, puis défilez. | On arrive au bon chapitre; le chapitre actif suit le défilement. |
| S3 | Barre de progression | Défilez du début à la fin. | La barre avance, et atteint la fin en bas de page. |
| S4 | Dataviz | Défilez jusqu'au moment dataviz, onglet *Réseau* ouvert. | L'appel à l'API part en approchant; de vraies données s'affichent. |
| S5 | Une animation par chapitre | Défilez lentement tout le récit. | Chaque chapitre a au moins une animation liée au défilement. |
| S6 | Le rythme des animations | Défilez à vitesse *normale*, comme une personne qui lit, sans vous arrêter. | Chaque animation dure assez longtemps pour être vue et comprise. Aucune ne passe en un éclair. |
| S7 | Sans saut | Défilez lentement, puis remontez. | Rien ne bouge d'un coup. Un saut, c'est : du texte poussé par une image qui se charge, une section qui se décale au début ou à la fin d'un épinglage, une animation qui se replace instantanément au lieu de bouger, un contenu qui disparaît. Les sections épinglées se libèrent. |
| S8 | Mise en page | Parcourez tout le récit dans votre résolution. | Aucun défilement horizontal; le texte se lit; les images et les animations tiennent dans l'écran. |
| S9 | Fluidité | Défilez tout le récit. | Les animations restent fluides. |
| S10 | Clavier | Avec ++tab++, allez dans le navigateur de chapitres, puis ++enter++. | Le focus est visible; ++enter++ mène au chapitre. |
| S11 | Mouvement réduit | Chrome : ouvrez les outils de développement (++f12++), *cliquez dans leur panneau*, puis ++ctrl+shift+p++, tapez « reduced motion », choisissez *prefers-reduced-motion: reduce*. Sinon : ⋮, More tools, Rendering, *Emulate CSS media feature prefers-reduced-motion*. Firefox : à l'adresse `about:config`, réglez `ui.prefersReducedMotion` à `1`. Puis rechargez. | Le récit se lit au complet; rien ne reste caché. |
| S12 | Textes alternatifs | Inspectez les images. | Chaque image qui porte du sens a un `alt` qui la décrit. |
| S13 | Poids | Onglet *Réseau*, cochez *Désactiver le cache*, rechargez, défilez jusqu'à la fin. | Le total transféré est de 10 Mo au plus. |
| S14 | Contenu | Lisez tout le texte, puis le `README.md`. | Aucune faute; les crédits des médias sont dans le `README.md`. |

*Ajoutez 2 scénarios à vous* (S15 et S16), propres au récit que vous testez : son moment surprenant, son extension GSAP, sa dataviz...

Notes de cours sur le sujet : [l'accessibilité](../../qa/accessibilite.md), [optimiser les médias](../../qa/optimisation-medias.md).

## Votre rapport de tests { #rapport }

C'est votre preuve que tout a été testé. Dans le dépôt de l'autre équipe, créez *une issue* nommée `Rapport de tests : Prénom`, et collez-y ce gabarit. Pour chaque scénario : ✅ s'il réussit, ou ❌ avec le numéro de l'issue du problème.

```markdown
Récit testé : (l'adresse GitHub Pages)
Navigateur et résolution : (ex. Chrome, plein écran / Firefox, 1280 × 720)

- [ ] S1 Chargement :
- [ ] S2 Navigateur de chapitres :
- [ ] S3 Barre de progression :
- [ ] S4 Dataviz :
- [ ] S5 Une animation par chapitre :
- [ ] S6 Le rythme des animations :
- [ ] S7 Sans saut :
- [ ] S8 Mise en page :
- [ ] S9 Fluidité :
- [ ] S10 Clavier :
- [ ] S11 Mouvement réduit :
- [ ] S12 Textes alternatifs :
- [ ] S13 Poids :
- [ ] S14 Contenu :
- [ ] S15 (à moi) :
- [ ] S16 (à moi) :
```

Cochez chaque scénario une fois testé, par exemple : `- [x] S8 Mise en page : ❌ #4`.

<div class="grid grid-1-2">
  <img src="assets/qa-rapport-exemple.webp" alt="Une issue « Rapport de tests » sur GitHub : une liste de scénarios cochés, avec une coche verte pour ceux qui réussissent, et une croix rouge suivie du lien vers l'issue #1 pour la mise en page. Quatre pastilles numérotées." data-zoom-image>
  <ol>
    <li><em>Le titre</em> : <code>Rapport de tests : Prénom</code>.</li>
    <li><em>Chaque scénario coché</em> une fois testé, avec ✅ s'il réussit.</li>
    <li><em>❌ et le numéro de l'issue</em> du problème : GitHub affiche son titre et crée le lien.</li>
    <li><em>Vos 2 scénarios supplémentaires</em>, propres au récit testé.</li>
  </ol>
</div>

## Écrire une issue { #issue }

Dans le dépôt de l'autre équipe : onglet *Issues*, *New issue*. *Une issue par problème.*

<div class="grid grid-1-2">
  <img src="assets/qa-issue-formulaire.webp" alt="Le formulaire New issue de GitHub, rempli avec l'exemple : le titre « S8 · Ch. 3 : l'image du loup déborde sur téléphone », la gravité, les étapes, l'attendu, l'observé et l'appareil. Cinq pastilles numérotées." data-zoom-image>
  <ol>
    <li><em>Le titre</em> : le numéro du scénario qui a échoué, le chapitre, puis le problème.</li>
    <li><em>La gravité</em>, en première ligne : Bloquant, Majeur ou Mineur (<a href="#gravite">voir le tableau</a>).</li>
    <li><em>Les étapes</em> pour le reproduire, <em>l'attendu</em>, <em>l'observé</em>, puis <em>le navigateur et la résolution</em>. Puis collez une capture d'écran directement dans le champ.</li>
    <li><em>Assignees</em> : ne touchez à rien. C'est l'équipe qui corrige qui s'assigne l'issue.</li>
    <li><em>Create</em> : l'issue est publiée.</li>
  </ol>
</div>

Copiez ce gabarit dans la description, puis remplissez-le :

```markdown
Gravité : Bloquant / Majeur / Mineur

Étapes : 
Attendu : 
Observé : 
Navigateur et résolution : 

(collez votre capture d'écran ici)
```

### Choisir la gravité { #gravite }

Le testeur choisit la gravité dans son issue. L'équipe qui la reçoit s'en sert pour le label et pour l'ordre des correctifs.

<div style="--sev-bloquant:#D73A4A; --sev-majeur:#F66A0A; --sev-mineur:#FBCA04; margin:1.2em 0;">
  <table style="width:100%; border-collapse:separate; border-spacing:0 6px; font-size:.7rem;">
    <thead>
      <tr>
        <th style="text-align:left; padding:.4em .8em; opacity:.7; font-weight:600;">Gravité</th>
        <th style="text-align:left; padding:.4em .8em; opacity:.7; font-weight:600;">Définition</th>
        <th style="text-align:left; padding:.4em .8em; opacity:.7; font-weight:600;">Exemples</th>
      </tr>
    </thead>
    <tbody>
      <tr style="background:color-mix(in srgb, var(--sev-bloquant) 14%, transparent);">
        <td style="padding:.8em; border-left:5px solid var(--sev-bloquant); border-radius:4px 0 0 4px; white-space:nowrap;">
          <span style="display:inline-block; padding:.2em .7em; border-radius:999px; background:var(--sev-bloquant); color:#0a0a0a; font-weight:700;">● Bloquant</span>
        </td>
        <td style="padding:.8em;">Empêche de lire le récit ou d'utiliser une fonction.</td>
        <td style="padding:.8em; border-radius:0 4px 4px 0;">Page blanche. Les chapitres ne se chargent pas (<code>data.json</code> introuvable). Le navigateur de chapitres ne répond pas.</td>
      </tr>
      <tr style="background:color-mix(in srgb, var(--sev-majeur) 14%, transparent);">
        <td style="padding:.8em; border-left:5px solid var(--sev-majeur); border-radius:4px 0 0 4px; white-space:nowrap;">
          <span style="display:inline-block; padding:.2em .7em; border-radius:999px; background:var(--sev-majeur); color:#0a0a0a; font-weight:700;">● Majeur</span>
        </td>
        <td style="padding:.8em;">Le récit se lit, mais l'expérience est clairement dégradée.</td>
        <td style="padding:.8em; border-radius:0 4px 4px 0;">Une animation passe en un éclair. Un saut au début d'un épinglage. La dataviz n'affiche pas de données. Une image de 5 Mo.</td>
      </tr>
      <tr style="background:color-mix(in srgb, var(--sev-mineur) 14%, transparent);">
        <td style="padding:.8em; border-left:5px solid var(--sev-mineur); border-radius:4px 0 0 4px; white-space:nowrap;">
          <span style="display:inline-block; padding:.2em .7em; border-radius:999px; background:var(--sev-mineur); color:#0a0a0a; font-weight:700;">● Mineur</span>
        </td>
        <td style="padding:.8em;">Un détail.</td>
        <td style="padding:.8em; border-radius:0 4px 4px 0;">Une faute. Un alignement décalé de quelques pixels. Un espacement incohérent.</td>
      </tr>
    </tbody>
  </table>
</div>

## La QA mobile : votre propre récit { #mobile }

*Cours 15.1, mer 9 déc.* Le responsive est exigé à la remise finale. Cette fois, vous testez *votre propre récit*, en ligne, sur mobile. Chacun teste *tout le récit*, pas seulement ses chapitres.

- :material-account-outline: *personne A* : sur son téléphone, iPhone ou Android, dans son navigateur habituel.
- :material-account-outline: *personne B* : à l'ordinateur, dans *Edge*. Outils de développement (++f12++), cliquez dans leur panneau, puis mode appareil (++ctrl+shift+m++). Choisissez un modèle de *l'autre système* que A : un iPhone si A a un Android, un Pixel si A a un iPhone. Puis rechargez.
- :material-account-outline: *équipe de 3* : la 3e personne prend une tablette, ou Edge avec un modèle iPad.

L'émulation ne reproduit ni le vrai toucher, ni la barre d'adresse qui apparaît et disparaît. Le scénario M3 se juge surtout sur le vrai téléphone.

| # | Scénario | Étapes | Résultat attendu |
|---|---|---|---|
| S2 | Navigation au doigt | Touchez chaque chapitre du navigateur de chapitres. | On arrive au bon chapitre; le chapitre actif suit le défilement. |
| S6 | Le rythme des animations | Défilez au doigt, à vitesse normale. | Chaque animation dure assez longtemps pour être vue et comprise. |
| S7 | Sans saut | Défilez, puis remontez. | Rien ne bouge d'un coup ([voir S7](#quoi-tester)). |
| S8 | Mise en page | Parcourez tout le récit. | Aucun défilement horizontal; les images et les animations tiennent dans l'écran. |
| S9 | Fluidité | Défilez tout le récit. | Les animations restent fluides. |
| M1 | Lisibilité | Lisez chaque chapitre, sans zoomer. | Le texte se lit sans zoom, avec assez de contraste. |
| M2 | Toucher | Touchez chaque bouton et chaque lien. | Chaque cible se touche du premier coup, sans toucher sa voisine. |
| M3 | Épinglage | Dans chaque section épinglée, défilez lentement, puis vite, vers le bas et vers le haut. | La section reste en place; rien ne saute quand la barre d'adresse apparaît ou disparaît. |

La trace, dans *votre* dépôt :

- Un rapport, dans une issue nommée `Rapport mobile : Prénom` :

```markdown
Récit testé : (l'adresse GitHub Pages)
Appareil : (ex. iPhone 13, Safari / Edge, émulation Pixel 7)

- [ ] S2 Navigation au doigt :
- [ ] S6 Le rythme des animations :
- [ ] S7 Sans saut :
- [ ] S8 Mise en page :
- [ ] S9 Fluidité :
- [ ] M1 Lisibilité :
- [ ] M2 Toucher :
- [ ] M3 Épinglage :
```

- Une issue par problème, avec [le même gabarit](#issue) : le titre commence par le scénario (`M3 · Ch. 2 : ...`).
- Deux labels sur chaque issue : sa gravité, et `mobile`. Créez le label `mobile` une seule fois, en bleu `#1D76DB`.
- Corrigez comme les autres issues : voir [le chemin d'un correctif](#corriger).

## Corriger les issues { #corriger }

- *Créez 3 labels*, une seule fois par dépôt : onglet *Issues* / *Labels* / *New label*. 
  - `bloquant` en rouge `#D73A4A`  : collez le code dans le champ *Color*
  - `majeur` en orange `#F66A0A` : collez le code dans le champ *Color*
  - `mineur` en jaune `#FBCA04` : collez le code dans le champ *Color*
- *Triez* : à chaque issue, son label selon la gravité inscrite en première ligne (*Labels*, à droite). En cas de doute, revoyez [le tableau des gravités](#gravite). Le testeur ne peut pas le faire : seule votre équipe a ce droit.
- *Corrigez dans l'ordre* : les bloquants, puis les majeurs, puis les mineurs si le temps le permet.
- *Chacun corrige ses chapitres* (voir votre matrice de responsabilités). Assignez-vous l'issue : *Assignees*, à droite.

Le chemin d'un correctif, sur *votre branche* :

1. Corrigez, puis faites un commit qui cite le *numéro de l'issue* : `Corrige #4 : ...`.
  - Ce numéro, c'est GitHub qui le donne, dans l'ordre de création des issues du dépôt : `#1`, `#2`, `#3`... Dans l'issue, il s'affiche à côté du titre. Dans la liste des issues, il est en petit et en gris, sous le titre, collé au nom du dépôt : `demo-chaperon-rouge#4`.
  - Ce n'est *pas* le numéro du scénario (S8) : celui-là est dans le titre de l'issue.
  - Avec le `#`, GitHub relie le commit à l'issue : il apparaît dans l'issue, et le `#4` du commit devient un lien.
2. Ouvrez une pull request vers `main`, puis fusionnez. Une pull request peut regrouper plusieurs correctifs, chacun dans son commit.
3. Vérifiez le correctif *en ligne*, puis fermez l'issue avec un commentaire.

GitHub Pages publie `main` : un correctif qui reste sur votre branche n'est pas en ligne. Fusionnez avant de fermer l'issue.

<div class="grid grid-1-2">
  <img src="assets/qa-issue-fermee.webp" alt="Une issue fermée sur GitHub, titrée « S8 · Ch. 3 : l'image du loup déborde sur téléphone » : le commit « Corrige #1 » apparaît dans l'issue, puis le commentaire de fermeture, et l'état Done. Trois pastilles numérotées." data-zoom-image>
  <ol>
    <li><em>Le commit cite l'issue</em> : <code>Corrige #1 : l'image du loup tient dans l'écran</code>. GitHub l'affiche automatiquement dans l'issue.</li>
    <li><em>Un commentaire</em> : ce qui a été fait, et comment vous l'avez vérifié en ligne.</li>
    <li><em>Close with comment</em> : l'issue est fermée.</li>
  </ol>
</div>

*Pas corrigé?* C'est permis, si c'est justifié : expliquez pourquoi dans le commentaire, puis fermez l'issue.

## Remettre vos preuves { #preuves }

D'ici le *ven 11 déc, fin du cours 15.2*, dans le devoir Teams « QA : mes preuves », collez 3 liens :

1. Votre *rapport de tests croisé*, dans le dépôt de l'autre équipe.
2. Votre *rapport mobile*, dans votre dépôt.
3. Vos *correctifs* : la liste de vos issues fermées, dans votre dépôt. Remplacez les 3 mots en majuscules :

```
https://github.com/EQUIPE/DEPOT/issues?q=is:issue+is:closed+assignee:VOTRE-NOM-GITHUB
```

Ce 3e lien fonctionne seulement si vous vous êtes assigné les issues que vous avez corrigées.

!!! tip "Ce que je regarde"
    Vos *2 rapports* : tous les scénarios testés, plus vos 2 scénarios supplémentaires au rapport croisé. Les issues que vous avez *écrites* : claires, reproductibles, une par problème. Et les issues que vous avez *corrigées* : le commit qui cite l'issue, et le commentaire de fermeture.
