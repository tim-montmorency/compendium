# **Cours 14.2** Optimiser et corriger
<!-- ven. 4 déc. -->

![](assets/cours14b-banniere.webp){.w-100}

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

<div class="grid" markdown>

<div class="card" markdown>
:material-image-size-select-large: __Optimiser les images__

---

Toutes vos images en WebP, en une commande.

[:octicons-arrow-right-24: Le script](qa/automatiser-images.md){ .stretched-link }
</div>

<div class="card" markdown>
:material-wrench-outline: __Corriger les issues__

---

Étiqueter, se répartir, citer l'issue dans le *commit*.

[:octicons-arrow-right-24: Corriger](projets/recit-defilant/qa-correctifs.md){ .stretched-link }
</div>

</div>

## Aujourd'hui

- [ ] Optimiser toutes vos images d'un coup
- [ ] Les issues reçues : trier et se répartir
- [ ] Atelier : corriger

## :material-image-size-select-large:  Optimiser toutes vos images d'un coup *20 min* { #images }

Le poids visé pour la remise finale : **10 à 15 Mo**. Ce n'est pas un plafond strict : ce qui compte, c'est une nette amélioration entre l'avant et l'après. Je vous fournis un script *facultatif* qui convertit vos JPG et PNG en WebP, en une seule commande. `npm run images` garde les tailles; `npm run images-reduire` réduit aussi les grandes images à 2000px de large (modifiable), à éviter pour vos spritesheets et vos grands arrière-plans qui défilent.

1. [Mesurez le poids avant](qa/optimisation-medias.md#mesurer), dans l'onglet Réseau.
2. Installez le script, puis lancez `npm run images` ou `npm run images-reduire`.
3. [Mesurez après, et documentez](qa/optimisation-medias.md#documenter) : dans le commentaire de fermeture de l'issue, si une issue signalait une image trop lourde.

[:material-image-multiple: Automatiser l'optimisation des images](qa/automatiser-images.md){ .md-button .md-button--primary }

## :material-wrench-outline:  Les issues reçues : trier et se répartir *10 min* { #trier }

:material-account-group-outline: **En équipe**, dans l'onglet **Issues** de votre dépôt :

- [ ] Une personne crée les 3 labels : `bloquant` en rouge `#D73A4A`, `majeur` en orange `#F66A0A`, `mineur` en jaune `#FBCA04` (**Issues**, **Labels**, **New label**).
- [ ] Lisez toutes les issues reçues, et donnez à chacune son label selon la gravité en première ligne (**Labels**, à droite).
- [ ] Chaque personne s'assigne celles de **ses** chapitres (**Assignees**, à droite).
- [ ] Les issues **communes** (`main.js`, `data.json`, mise en page générale) : celui qui a moins contribué aux parties communes jusqu'ici en prend plus. C'est le moment de rééquilibrer.
- [ ] Commencez par les **bloquants**, puis les **majeurs**.

[:material-wrench-outline: Corriger les issues : labels, tri, correctifs](projets/recit-defilant/qa-correctifs.md){ .md-button .md-button--primary }

## :material-account-outline:  Atelier : corriger { #atelier }

!!! danger "Un correctif = un commit = `Corrige #N`"
    Un commit par issue, qui commence par `Corrige #` et le numéro de l'issue. Sans ça, le commit n'apparaît pas dans l'issue : pour moi, le correctif n'existe pas.

- Exemple : `Corrige #12 : l'image du loup tient dans l'écran`.
- Une fois en ligne, fermez l'issue avec un commentaire : ce qui a été fait.
- Pas corrigé? Expliquez pourquoi dans un commentaire, puis fermez l'issue.

[:material-wrench-outline: Le chemin d'un correctif](projets/recit-defilant/qa-correctifs.md#chemin){ .md-button }

## Devoirs

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

### D'ici le dim 13 déc, 23h59

- Les issues reçues sont **corrigées**, ou **justifiées** dans un commentaire.
- Vos images optimisées, en ligne.

[Voir le calendrier](projets/recit-defilant/index.md#calendrier)
