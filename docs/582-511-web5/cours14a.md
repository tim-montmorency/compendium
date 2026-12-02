# **Cours 14.1** La bêta et le contrôle de la qualité
<!-- mer. 2 déc. -->

![](assets/cours14a-banniere.webp){.w-100}

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

!!! danger "Avant tout : votre récit est-il en ligne?"
    L'autre équipe teste votre récit **en ligne**. Si ce n'est pas fait, maintenant :

    1. **Rendez votre dépôt public** : **Settings**, **General**, tout en bas dans **Danger Zone** : **Change repository visibility**, puis **Change to public**.
    2. **Mettez-le en ligne** : **Settings**, **Pages**, **Branch** : `main` et `/ (root)`, puis **Save**.
    3. **Copiez l'adresse** (`https://...github.io/...`) en haut de votre `README.md`, puis *commit* et *push*.
    4. **Remettez l'adresse dans Teams**, dans le devoir « Récit défilant: Version Bêta - Remise avant votre cours le 2 déc. ». C'est avec elle que je donne votre récit à l'équipe qui le teste.

    Attendez une ou deux minutes, puis ouvrez l'adresse : votre récit doit s'afficher. [Les étapes en détail, avec les pièges fréquents](projets/portfolio/deploiement-github-pages.md)

<div class="grid" markdown>

<div class="card" markdown>
:material-flag-checkered: __Remise 4 : la bêta__

---

Un récit fonctionnel, pas fini, en ligne.

[:octicons-arrow-right-24: Les consignes](projets/recit-defilant/index.md#beta){ .stretched-link }
</div>

<div class="card" markdown>
:material-clipboard-check-multiple: __Le contrôle de la qualité croisé__

---

Tester une autre équipe, avec les issues GitHub.

[:octicons-arrow-right-24: Les consignes](projets/recit-defilant/qa-recit.md){ .stretched-link }
</div>

</div>

## Aujourd'hui

- [ ] Remise de la bêta : en ligne, son adresse dans le `README.md`
- [ ] Le contrôle de la qualité croisé : qui teste qui, et comment
- [ ] Atelier : tester l'autre équipe, écrire vos issues

## 1. :material-flag-checkered:  Remise : la bêta { #beta }

Je vérifie au début du cours que chaque récit est **en ligne**. [Les consignes de la bêta](projets/recit-defilant/index.md#beta)

## 2. :material-clipboard-check-multiple:  Le contrôle de la qualité croisé *20 min* { #qa }

Chaque personne teste le récit d'une autre équipe, et signale chaque problème dans une **issue GitHub**. C'est individuel : 10 % du projet. Chacun teste seul : aucun test ne se copie sur son coéquipier.

- **Qui teste qui** : je vous le donne en classe.
- **Deux équipes différentes** : vous et votre coéquipier ne testez pas la même équipe.
- **2 navigateurs et 2 résolutions** : je vous attribue Chrome en plein écran, ou Firefox en 1280 × 720.
- **Une issue par problème** : le chapitre, la gravité, les étapes, une capture.

[:material-clipboard-check-multiple: Le contrôle de la qualité croisé : les consignes](projets/recit-defilant/qa-recit.md){ .md-button .md-button--primary }

## 3. :material-account-outline:  Atelier : tester, écrire vos issues { #atelier }

- [ ] Ouvrez le récit de l'autre équipe avec son adresse GitHub Pages.
- [ ] Suivez la liste [Quoi tester](projets/recit-defilant/qa-recit.md#quoi-tester).
- [ ] Écrivez vos issues dans **leur** dépôt ([écrire une issue](projets/recit-defilant/qa-recit.md#issue)).

??? tip "Si le temps le permet : l'auto-test mobile (15 min)"
    Votre **propre** récit, en ligne, sur **votre téléphone**. Pas de téléphone? Firefox en mode adaptatif (++ctrl+shift+m++), en 375 × 667.

    Le responsive n'était pas exigé à la bêta : des problèmes, il y en aura. Le but, c'est de voir le travail qui reste d'ici le 17 déc.

    - [ ] Dans **vos** chapitres, refaites 4 scénarios : [S8 Mise en page, S5 et S7 les animations, S2 la navigation au doigt, S9 la fluidité](projets/recit-defilant/qa-recit.md#quoi-tester).
    - [ ] Créez un label `mobile` dans **votre** dépôt, si votre coéquipier ne l'a pas déjà fait.
    - [ ] Chaque problème devient une issue dans votre dépôt, avec le label `mobile`. C'est votre liste de travail pour le responsive.

    C'est formatif : ça ne compte pas dans le 10 % du contrôle de la qualité.

## Devoirs

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

### D'ici le ven 4 déc, début du cours 14.2

- **Vos issues** sont écrites dans le dépôt de l'autre équipe.
- Lisez les issues reçues par votre équipe : au 14.2, on les corrige.

!!! warning "Vous commencez les correctifs? Laissez les images de côté"
    Au cours 14.2, je vous montre comment **compresser toutes vos images d'un coup**, avec un script. Ne les optimisez pas une à une à la main d'ici là : corrigez plutôt le reste.
