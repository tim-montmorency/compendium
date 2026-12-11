# **Cours 15.1** La QA mobile et les correctifs
<!-- mer. 9 déc. -->

![](assets/cours15a-banniere.webp){.w-100}


!!! warning "Obligatoire : le formulaire d'auto-évaluation, *avant de quitter la classe*"
    Remplissez le formulaire [Récit défilant : contribution et auto-évaluation](https://forms.cloud.microsoft/r/tfBh0i7RuY){ target="_blank" } aujourd'hui, pendant le cours. Votre défense individuelle de vendredi se base en partie sur vos réponses.

    *Équipe de 3?* Remplissez plutôt le formulaire [Récit défilant : contribution et auto-évaluation (équipe de 3)](https://forms.cloud.microsoft/r/hvTxWfzC9d){ target="_blank" }.

!!! danger "Défenses du ven 11 déc : à l'heure, sinon zéro"
    Vendredi, le jour de la [défense individuelle](projets/recit-defilant/index.md#defense), l'ordre de passage est pigé au hasard au début du cours. *À l'heure du début, la porte se ferme.* Pas là? C'est une absence à une évaluation : zéro à la défense. Aucun passe-droit.
<!-- 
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
-->

## Aujourd'hui

- [ ] La QA mobile de votre récit
- [ ] <span class="label-important">Obligatoire</span> Le formulaire d'auto-évaluation, avant de quitter la classe
- [ ] Atelier : corriger

## :material-cellphone-check:  La QA mobile de votre récit *30 min* { #mobile }

Le responsive est exigé à la remise finale. :material-account-outline: Chacun teste *tout* le récit de son équipe, seul :

- *personne A* : sur son téléphone;
- *personne B* : dans Edge, en émulation d'un modèle de l'autre système (iPhone ou Android).

Un rapport `Rapport mobile : Prénom` dans votre dépôt, et une issue par problème, avec le label `mobile`.

[:material-cellphone-check: La QA mobile : les consignes](projets/recit-defilant/qa-recit.md#mobile){ .md-button .md-button--primary }

## :material-clipboard-check-outline:  Le formulaire d'auto-évaluation { #formulaire }

<span class="label-important">Obligatoire</span> Remplissez-le maintenant, seul, avant l'atelier : [Récit défilant : contribution et auto-évaluation](https://forms.cloud.microsoft/r/tfBh0i7RuY){ target="_blank" }. Vos réponses sont confidentielles.

*Équipe de 3?* Remplissez plutôt le formulaire [Récit défilant : contribution et auto-évaluation (équipe de 3)](https://forms.cloud.microsoft/r/hvTxWfzC9d){ target="_blank" }.

Votre défense de vendredi se base en partie sur vos réponses : répondez honnêtement, et mettez de vrais liens comme preuves (commit, chapitre, issue).

## :material-account-outline:  Atelier : corriger { #atelier }

!!! danger "Un correctif = un commit = `Corrigé #N`"
    Un commit par issue, qui commence par `Corrigé #` et le numéro de l'issue. Sans ça, le commit n'apparaît pas dans l'issue : pour moi, le correctif n'existe pas.

- Vos chapitres d'abord : les bloquants, puis les majeurs.
- Un commit par issue, puis pull request vers `main`.
- Une fois en ligne, fermez l'issue avec un commentaire.

[:material-wrench-outline: Le chemin d'un correctif](projets/recit-defilant/qa-correctifs.md){ .md-button }


## Préparez vous pour la défense

[défense individuelle](projets/recit-defilant/index.md#defense){ .md-button }

!!! danger "Défenses du ven 11 déc : à l'heure, sinon zéro"
    Vendredi, le jour de la [défense individuelle](projets/recit-defilant/index.md#defense), l'ordre de passage est pigé au hasard au début du cours. *À l'heure du début, la porte se ferme.* Pas là? C'est une absence à une évaluation : zéro à la défense. Aucun passe-droit.

## Devoirs

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

### D'ici le ven 11 déc, cours 15.2

- Préparez votre [défense individuelle](projets/recit-defilant/index.md#defense) : vous expliquerez et modifierez le code de vos zones.

### D'ici le dim 13 déc, 23h59

- Les issues sont *corrigées*, ou *justifiées* dans un commentaire.
- Le devoir Teams *Récit défilant: QA-mes preuves: évalué 10% individuel* est remis : vos liens ([voir les consignes](projets/recit-defilant/qa-correctifs.md#preuves)).

### D'ici le jeu 17 déc, cours 15.3

- Préparez-vous pour la [remise et la présentation finale](projets/recit-defilant/index.md#remise-finale).

[Voir le calendrier](projets/recit-defilant/index.md#calendrier)
