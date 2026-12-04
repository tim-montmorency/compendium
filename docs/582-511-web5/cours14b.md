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

[:octicons-arrow-right-24: Le script](qa/optimisation-medias.md#automatiser){ .stretched-link }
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

## 1. :material-image-size-select-large:  Optimiser toutes vos images d'un coup *20 min* { #images }

Le poids visé pour la remise finale : **10 Mo maximum**. Un script convertit toutes vos images en WebP, à la bonne taille, en une commande.

- Téléchargez le script, puis copiez ses 3 fichiers à la racine de votre dépôt.
- Dans le terminal de VS Code : `npm install`, une seule fois par personne.
- Vos originaux dans `src-images/`, puis `npm run images`.
- Dans votre code, remplacez `.jpg` et `.png` par `.webp`.

[:material-image-size-select-large: Automatiser : toutes les images d'un coup](qa/optimisation-medias.md#automatiser){ .md-button .md-button--primary }

Le terminal affiche le poids avant et après : si une issue signalait une image trop lourde, c'est votre preuve, dans le commentaire de fermeture.

## 2. :material-wrench-outline:  Les issues reçues : trier et se répartir *10 min* { #trier }

:material-account-group-outline: **En équipe**, dans l'onglet **Issues** de votre dépôt :

- [ ] Une personne crée les 3 labels : `bloquant` en rouge `#D73A4A`, `majeur` en orange `#F66A0A`, `mineur` en jaune `#FBCA04` (**Issues**, **Labels**, **New label**).
- [ ] Lisez toutes les issues reçues, et donnez à chacune son label selon la gravité en première ligne (**Labels**, à droite).
- [ ] Chaque personne s'assigne celles de **ses** chapitres (**Assignees**, à droite).
- [ ] Les issues **communes** (`main.js`, `data.json`, mise en page générale) : celui qui a moins contribué aux parties communes jusqu'ici en prend plus. C'est le moment de rééquilibrer.
- [ ] Commencez par les **bloquants**, puis les **majeurs**.

[:material-wrench-outline: Corriger les issues : labels, tri, correctifs](projets/recit-defilant/qa-correctifs.md){ .md-button .md-button--primary }

## 3. :material-account-outline:  Atelier : corriger { #atelier }

- Le *commit* cite l'issue : `Corrige #12 : l'image du loup tient dans l'écran`.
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
