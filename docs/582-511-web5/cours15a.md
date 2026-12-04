# **Cours 15.1** La QA mobile et les correctifs
<!-- mer. 9 déc. -->

![](assets/cours15a-banniere.webp){.w-100}

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

<div class="grid" markdown>

<div class="card" markdown>
:material-cellphone-check: __La QA mobile__

---

Votre propre récit, sur un téléphone ou en émulation.

[:octicons-arrow-right-24: Les consignes](projets/recit-defilant/qa-recit.md#mobile){ .stretched-link }
</div>

<div class="card" markdown>
:material-wrench-outline: __Corriger les issues__

---

Le commit cite l'issue, puis on ferme avec un commentaire.

[:octicons-arrow-right-24: Corriger](projets/recit-defilant/qa-correctifs.md){ .stretched-link }
</div>

</div>

## Aujourd'hui

- [ ] La QA mobile de votre récit
- [ ] Atelier : corriger

## :material-cellphone-check:  La QA mobile de votre récit *30 min* { #mobile }

Le responsive est exigé à la remise finale. :material-account-outline: Chacun teste *tout* le récit de son équipe, seul :

- *personne A* : sur son téléphone;
- *personne B* : dans Edge, en émulation d'un modèle de l'autre système (iPhone ou Android).

Un rapport `Rapport mobile : Prénom` dans votre dépôt, et une issue par problème, avec le label `mobile`.

[:material-cellphone-check: La QA mobile : les consignes](projets/recit-defilant/qa-recit.md#mobile){ .md-button .md-button--primary }

## :material-account-outline:  Atelier : corriger { #atelier }

!!! danger "Un correctif = un commit = `Corrige #N`"
    Un commit par issue, qui commence par `Corrige #` et le numéro de l'issue. Sans ça, le commit n'apparaît pas dans l'issue : pour moi, le correctif n'existe pas.

- Vos chapitres d'abord : les bloquants, puis les majeurs.
- Un commit par issue, puis pull request vers `main`.
- Une fois en ligne, fermez l'issue avec un commentaire.

[:material-wrench-outline: Le chemin d'un correctif](projets/recit-defilant/qa-correctifs.md){ .md-button }

## Devoirs

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

### D'ici le ven 11 déc, cours 15.2

- Préparez votre [défense individuelle](projets/recit-defilant/index.md#defense) : vous expliquerez et modifierez le code de vos zones.

### D'ici le dim 13 déc, 23h59

- Les issues sont *corrigées*, ou *justifiées* dans un commentaire.
- Le devoir Teams « QA : mes preuves » est remis : vos liens ([voir les consignes](projets/recit-defilant/qa-correctifs.md#preuves)).

[Voir le calendrier](projets/recit-defilant/index.md#calendrier)
