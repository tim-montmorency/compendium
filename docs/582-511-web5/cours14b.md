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

Les images les plus lourdes d'abord, dans Squoosh.

[:octicons-arrow-right-24: Optimiser](#images){ .stretched-link }
</div>

<div class="card" markdown>
:material-wrench-outline: __Corriger les issues__

---

Étiqueter, se répartir, citer l'issue dans le *commit*.

[:octicons-arrow-right-24: Corriger](projets/recit-defilant/qa-correctifs.md){ .stretched-link }
</div>

</div>

## Aujourd'hui

- [ ] Optimiser vos images les plus lourdes
- [ ] Les issues reçues : trier et se répartir
- [ ] Le mouvement réduit dans votre récit
- [ ] Atelier : corriger

## :material-image-size-select-large:  Optimiser vos images les plus lourdes *20 min* { #images }

Le poids visé pour la remise finale : **10 à 15 Mo**. Ce n'est pas un plafond strict : ce qui compte, c'est une nette amélioration entre l'avant et l'après. Quelques images font presque toujours l'essentiel du poids : commencez par elles.

1. ***Mesurez*** : onglet Réseau, filtre *Img*, cochez *Désactiver le cache*, rechargez. Cliquez sur la colonne *Taille* pour trier : les plus lourdes en haut. [Mesurer d'abord](qa/optimisation-medias.md#mesurer) et le noter pour la documentation.
2. ***Optimisez les images les plus lourdes*** de vos chapitres dans [Squoosh](https://squoosh.app/){ target="_blank" } : format WebP, qualité autour de 80. Réduisez la taille seulement si l'image est plus grande que son affichage : jamais une spritesheet ni un arrière-plan qui défile. [Le bon format](qa/optimisation-medias.md#format)
3. ***Remplacez les fichiers*** dans `assets/images/`, puis l'extension dans votre code (dans data.json)
4. ***Remesurez***, et vérifiez visuellement : rechargez sans cache (++ctrl+shift+r++). [Mesurer après, et le documenter](qa/optimisation-medias.md#documenter)

Beaucoup d'images? Un script peut les convertir toutes d'un coup : [automatiser l'optimisation](qa/automatiser-images.md), *facultatif*.

## :material-wrench-outline:  Les issues reçues : trier et se répartir *10 min* { #trier }

:material-account-group-outline: **En équipe**, dans l'onglet **Issues** de votre dépôt :

- [ ] Une personne crée les 3 labels : `bloquant` en rouge `#D73A4A`, `majeur` en orange `#F66A0A`, `mineur` en jaune `#FBCA04` (**Issues**, **Labels**, **New label**).
- [ ] Lisez toutes les issues reçues, et donnez à chacune son label selon la gravité en première ligne (**Labels**, à droite).
- [ ] Chaque personne s'assigne celles de **ses** chapitres (**Assignees**, à droite).
- [ ] Les issues **communes** (`main.js`, `data.json`, mise en page générale) : celui qui a moins contribué aux parties communes jusqu'ici en prend plus. C'est le moment de rééquilibrer.
- [ ] Commencez par les **bloquants**, puis les **majeurs**.

[:material-wrench-outline: Corriger les issues : labels, tri, correctifs](projets/recit-defilant/qa-correctifs.md){ .md-button .md-button--primary }

## :material-motion-pause-outline:  Le mouvement réduit dans votre récit *15 min* { #mouvement-reduit }

Exigé à la remise finale : votre récit reste *lisible au complet* sans animation.

1. ***Activez*** le mouvement réduit dans votre navigateur, puis parcourez tout votre récit.
2. ***Repérez*** ce qui manque : un texte invisible, une image absente, une section épinglée vide.
3. ***Corrigez*** : vos animations GSAP dans `gsap.matchMedia()`, ou, si vous avez déjà des `gsap.to()` partout, [le raccourci](projets/recit-defilant/mouvement-reduit.md#raccourci) à ajouter une seule fois dans `main.js`.

[:material-motion-pause-outline: Le mouvement réduit : tester et corriger](projets/recit-defilant/mouvement-reduit.md){ .md-button .md-button--primary }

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

### D'ici le mer 9 déc, cours 15.1

- Finalisez le **responsive** de vos chapitres le plus possible : au 15.1, on lance la QA du responsive, sur mobile, sur votre propre récit.

### D'ici le dim 13 déc, 23h59

- Les issues reçues sont **corrigées**, ou **justifiées** dans un commentaire.
- Vos images optimisées, en ligne.

[Voir le calendrier](projets/recit-defilant/index.md#calendrier)
