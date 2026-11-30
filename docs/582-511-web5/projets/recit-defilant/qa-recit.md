# **Récit défilant** :material-clipboard-check-multiple:  Le contrôle de la qualité croisé *Tester une autre équipe avec les issues GitHub*

<div class="essentiel" markdown>
<p class="essentiel__titre">L'essentiel en 3 points</p>

1. Chaque personne teste le récit **d'une autre équipe**, en ligne, et signale chaque problème dans une **issue GitHub** de son dépôt.
2. Votre équipe reçoit des issues : chacun corrige celles de **ses** chapitres, et le *commit* cite le numéro de l'issue.
3. C'est **individuel** (10 % du projet) : les issues que vous écrivez, et les correctifs que vous faites.

</div>

## Les dates { #dates }

| Quand | Quoi |
|---|---|
| ***mer 2 déc***, cours 14.1 | La bêta est en ligne. On lance les tests. |
| ***ven 4 déc***, début du cours 14.2 | Vos issues sont écrites dans le dépôt de l'autre équipe. |
| ***mer 9 déc***, cours 15.1 | Les issues reçues sont corrigées, ou justifiées. |

## Qui teste qui { #qui-teste-qui }

<!-- MM : compléter les paires d'équipes -->
Je vous donne en classe l'équipe que vous testez. Dans votre équipe, chaque personne teste sur un appareil différent :

- :material-account-outline: **une personne** : à l'ordinateur, dans Chrome ou Firefox;
- :material-account-outline: **l'autre** : sur un **vrai téléphone**.

Les deux testent le récit **au complet**, avec son adresse GitHub Pages (en haut du `README.md` de l'équipe).

## Quoi tester { #quoi-tester }

- [ ] **Ça fonctionne** : aucune erreur dans la console; le navigateur de chapitres et la barre de progression marchent; la dataviz affiche de vraies données.
- [ ] **Les animations** : chaque chapitre a son animation; elles partent au bon moment, sans saut ni décalage.
- [ ] **Sur téléphone** : rien ne déborde, le texte est lisible, les animations restent fluides.
- [ ] **L'accessibilité** : textes alternatifs, contraste, navigation au clavier, et le récit reste lisible avec le mouvement réduit.
- [ ] **Le poids** : onglet Réseau, le total de la page (visé : 10 Mo au plus).
- [ ] **Le contenu** : fautes, crédits des médias dans le `README.md`.

Notes de cours sur le sujet : [l'accessibilité](../../qa/accessibilite.md), [optimiser les médias](../../qa/optimisation-medias.md).

## Écrire une issue { #issue }

Dans le dépôt de l'autre équipe : onglet **Issues**, **New issue**. **Une issue par problème.**

- **Le titre** : le chapitre, puis le problème. Ex. `Ch. 3 : l'image du loup déborde sur téléphone`.
- **La gravité**, en première ligne : *Bloquant* (le récit ne fonctionne pas), *Majeur* (un chapitre est brisé ou illisible) ou *Mineur* (un détail).
- **Les étapes** pour le reproduire, **l'attendu**, puis **l'observé**.
- **L'appareil** et le navigateur.
- **Une capture d'écran** : collez-la directement dans l'issue.

??? example "Un exemple d'issue"
    **Titre** : `Ch. 3 : l'image du loup déborde sur téléphone`

    ```markdown
    Gravité : Majeur

    Étapes : ouvrir le récit sur téléphone, défiler jusqu'au chapitre 3.
    Attendu : l'image du loup tient dans l'écran.
    Observé : l'image déborde à droite, on peut défiler à l'horizontale.
    Appareil : iPhone 12, Safari.
    ```

    Puis la capture d'écran.

## Corriger les issues reçues { #corriger }

- **Triez** : les bloquants, puis les majeurs, puis les mineurs si le temps le permet.
- **Chacun corrige ses chapitres** (voir votre matrice de responsabilités). Assignez-vous l'issue : **Assignees**, à droite.
- **Le *commit* cite l'issue** : `Corrige #12 : l'image du loup tient dans l'écran`. Le `#12` crée un lien entre le *commit* et l'issue.
- **Fermez l'issue** une fois la correction en ligne, avec un commentaire : ce qui a été fait.
- **Pas corrigé?** C'est permis, si c'est justifié : expliquez pourquoi dans un commentaire, puis fermez l'issue.

!!! tip "Ce que je regarde"
    Les issues que vous avez **écrites** : claires, reproductibles, une par problème. Et les issues que vous avez **corrigées** : le *commit* qui cite l'issue, et le commentaire de fermeture.
