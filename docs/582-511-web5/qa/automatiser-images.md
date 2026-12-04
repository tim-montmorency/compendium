# **Contrôle de la qualité** :material-image-multiple:  Automatiser l'optimisation des images *Un script, une commande*

<div class="essentiel" markdown>
<p class="essentiel__titre">L'essentiel en 3 points</p>

1. *Facultatif* : un script convertit vos *JPG et PNG* en WebP, avec une seule commande. Il peut aussi réduire leur largeur, à 2000px par défaut. Vos SVG et GIF gardent leur format.
2. Vos *originaux* restent sur votre poste, dans `src-images/`. Seules les images *optimisées* vont dans Git.
3. On mesure le poids *avant*, on lance le script, puis on mesure *après* : c'est votre preuve.

</div>


## Un script que je vous fourni { #script }

Un module node.js que je vous fourni pour automatiser la compression de toutes vos images en 2 lignes de commandes.

[:material-download: Télécharger le script fourni (.zip)](demo-optimiser-images.zip){ .md-button .md-button--primary }

### Deux commandes, au choix { #commandes }

| Commande | Ce qu'elle fait | Pour qui |
|---|---|---|
| `npm run images` | Convertit en WebP. *Les tailles ne changent pas.* | Tout le monde, sans risque : vos spritesheets et vos grands arrière-plans restent intacts. |
| `npm run images-reduire` | Convertit en WebP, *et* réduit à 2000px de large les images plus larges. | Ceux qui ont de grandes photos, sans spritesheet ni grand arrière-plan qui défile dans `src-images/`. |

!!! tip "Une autre largeur que 2000px?"
    En haut de `optimiser-images.js`, changez le nombre de `MAX_WIDTH`, puis relancez `npm run images-reduire` :

    ```js
    const MAX_WIDTH = 2000; // largeur maximale, en pixels : modifiable
    ```

!!! warning "Avec `images-reduire`, gardez hors de `src-images/` ce qui doit garder sa taille"
    Une spritesheet ou une grande image qui défile, plus large que 2000px, doit garder sa taille. Laissez-la *hors de `src-images/`* : elle reste telle quelle dans `assets/images/`. Ou utilisez simplement `npm run images`.

## Les étapes en bref { #etapes }

1. [Mesurer le poids avant](optimisation-medias.md#mesurer), dans l'onglet Réseau.
2. [Installer](#installer) le script, une seule fois par personne.
3. [Lancer](#utiliser) `npm run images` ou `npm run images-reduire`.
4. [Mesurer après, et le documenter](optimisation-medias.md#documenter).

## Ce qu'il y a dans le zip { #fichiers }

[:material-download: Télécharger le script fourni (.zip)](demo-optimiser-images.zip){ .md-button .md-button--primary }

| Fichier | À quoi il sert |
|---|---|
| `package.json` | La fiche du projet pour *npm* : l'outil à installer et la commande à lancer. |
| `optimiser-images.js` | Le script lui-même, en JavaScript. Il tourne dans *Node*, pas dans le navigateur. |
| `.gitignore` | La liste de ce que Git doit ignorer. |
| `README.md` | Un résumé des étapes. Inutile de le copier dans votre dépôt. |

### `package.json` : la fiche du projet { #package-json }

*npm* (Node Package Manager) installe des outils écrits par d'autres. `package.json` lui dit lesquels, et quelles commandes votre projet offre.

```json
{
  "name": "recit-defilant",
  "private": true,
  "scripts": {
    "images": "node optimiser-images.js",
    "images-reduire": "node optimiser-images.js --reduire"
  },
  "devDependencies": {
    "sharp": "0.35.5"
  }
}
```

- `scripts` : des raccourcis. `npm run images` lance `node optimiser-images.js`. `npm run images-reduire` lance le même script, avec l'option `--reduire`.
- `devDependencies` : les outils de *développement*. Ici, [sharp](https://sharp.pixelplumbing.com/){ target="_blank" }, la librairie qui convertit les images. Le visiteur de votre récit ne la télécharge jamais.

### `node_modules/` : ce que `npm install` crée { #node-modules }

`npm install` lit `package.json`, télécharge sharp et le range dans un dossier `node_modules/`, à la racine. Ce dossier est lourd (des milliers de fichiers) et se recrée en une commande : il ne va *jamais* dans Git.

### `.gitignore` : ce que Git ignore { #gitignore }

Un fichier texte, à la racine du dépôt. Chaque ligne nomme un fichier ou un dossier que Git ne suivra pas : il n'apparaît plus dans GitHub Desktop, et il ne sera jamais publié.

```
node_modules/
src-images/
```

- `node_modules/` : trop lourd, et chacun le recrée avec `npm install`.
- `src-images/` : vos originaux, souvent lourds. Seules les versions optimisées sont publiées.

!!! warning "Vous avez déjà un `.gitignore`?"
    Ne le remplacez pas : ouvrez-le, et ajoutez-y seulement ces 2 lignes.

### `optimiser-images.js` : ce que fait le script { #script }

| Image | Format | Taille |
|---|---|---|
| *JPG, PNG, WebP* | Convertie en WebP, qualité 80 | Avec `images` : garde sa taille. Avec `images-reduire` : plus large que 2000px, elle est réduite à 2000px de large; la hauteur suit, en proportion, rien n'est déformé ni recadré. Plus petite, elle garde sa taille. |
| *Spritesheet* (son nom contient `sprite`) | Convertie en WebP, qualité 80 | Garde toujours sa taille exacte, même avec `images-reduire`. |
| *SVG et GIF* | Gardent leur format | Copiés tels quels, sans changement. |

Les sous-dossiers sont conservés : `src-images/ch-01/` devient `assets/images/ch-01/`.

## Installer, une seule fois par personne { #installer }

1. Dézippez, puis copiez `package.json`, `optimiser-images.js` et `.gitignore` à la racine de votre dépôt, à côté de `index.html`.
2. Ouvrez le terminal de VS Code (menu *Terminal*, *New Terminal*), puis tapez `npm install`.
3. Faites un commit des 3 fichiers. Votre coéquipier fait un *pull*, puis son propre `npm install`.

!!! question "Pourquoi chacun fait son `npm install`?"
    Chacun optimise *les images de ses chapitres*. Or ni vos originaux (`src-images/`) ni l'outil de conversion (`node_modules/`) ne passent par Git : votre coéquipier reçoit vos images déjà optimisées, mais pour convertir les siennes, il lui faut l'outil sur son poste.

## Lancer le script { #utiliser }

Chacun optimise les images de *ses* chapitres seulement.

!!! warning "Dans `src-images/` : seulement les images de vos chapitres"
    À l'étape 1, après la copie, supprimez les dossiers des chapitres de votre coéquipier. Les images communes à plusieurs chapitres : entendez-vous sur qui s'en occupe.

1. Copiez votre dossier `assets/images/`, renommez la copie `src-images/`, puis *déplacez-la à la racine* du dépôt, à côté d'`index.html` :

    ```
    mon-recit/
      assets/
        images/        <- les images optimisées, publiées
      css/
      data/
      js/
      src-images/      <- vos originaux, ici : pas dans assets/
      index.html
      optimiser-images.js
      package.json
    ```

    Par exemple, si vos chapitres sont le 1 et le 2 :

    ```
    src-images/
      ch-01/
        foret.jpg
        loup-sprite.png
      ch-02/
        maison.png
    ```

2. Dans le terminal : `npm run images`, ou `npm run images-reduire` ([laquelle?](#commandes)). Chaque ligne affiche le poids avant et après :

    ```
    optimisé   ch-01/foret.jpg 4210 Ko -> 312 Ko
    ```

3. Dans le code de *vos* chapitres (`data.json`, CSS, JS), remplacez `.jpg` et `.png` par `.webp` : [rechercher et remplacer, d'un coup](#remplacer).
4. Rechargez votre récit *en vidant le cache* (++ctrl+shift+r++), puis révisez chaque image de vos chapitres : rien de flou, pas de taches autour des contours, la transparence est conservée, les spritesheets s'animent sans décalage. Une image trop compressée? Ouvrez `optimiser-images.js`, montez `QUALITY` à `90`, puis relancez la même commande.
5. Supprimez les anciens `.jpg` et `.png` de vos chapitres dans `assets/images/` : vos originaux restent dans `src-images/`. Puis faites un commit.

Une nouvelle image? Déposez l'original dans `src-images/`, puis relancez la même commande.

### Remplacer les extensions d'un coup { #remplacer }

Pas besoin de les changer une à une : VS Code remplace toutes les extensions d'un fichier en une fois.

1. Ouvrez le fichier : votre CSS de chapitre, votre JS de chapitre, ou `data.json`.
2. ++ctrl+h++ : la barre *Rechercher et remplacer* s'ouvre.
3. Activez les *expressions régulières* : l'icône `.*`, à droite du champ de recherche.
4. Rechercher : `\.(jpe?g|png)\b`. Remplacer : `.webp`.
5. Vérifiez le nombre de résultats, puis *Tout remplacer* (++ctrl+alt+enter++).

!!! warning "Dans `data.json` : seulement vos chapitres"
    `data.json` contient aussi les chapitres de votre coéquipier. Sélectionnez d'abord le bloc de *vos* chapitres, puis activez *Rechercher dans la sélection* (l'icône :material-format-align-justify:, ou ++alt+l++) : le remplacement reste dans votre sélection.

!!! warning "Une image gardée hors de `src-images/`?"
    Elle est encore en `.jpg` ou `.png` : son extension ne doit pas changer. Dans ce cas, remplacez un par un avec ++ctrl+shift+1++, et sautez-la.

## Problèmes fréquents { #problemes }

| Message ou symptôme | Cause | Solution |
|---|---|---|
| `npm` n'est pas reconnu | Node n'est pas installé, ou VS Code était ouvert pendant l'installation | Vérifiez avec `node -v`. Fermez et rouvrez VS Code. |
| `ERREUR` devant une image | Image trop grande pour le WebP (plus de 16 383px de côté), ou fichier abîmé | Sortez-la de `src-images/` et optimisez-la à la main. Les autres images sont quand même converties. |
| `Cannot find module 'sharp'` | `npm install` n'a pas été fait sur ce poste | Lancez `npm install`. |
| `Dossier src-images/ introuvable` | Le dossier est dans `assets/`, ou il est mal nommé | Déplacez-le à la racine, à côté d'`index.html`, avec ce nom exact. |
| Le récit affiche encore les anciennes images | Le code pointe encore vers `.jpg` ou `.png` | Remplacez les extensions, puis rechargez sans cache (++ctrl+shift+r++). |

## Références

- [sharp : la documentation](https://sharp.pixelplumbing.com/){ target="_blank" }
- [npm : à propos de package.json](https://docs.npmjs.com/cli/configuring-npm/package-json){ target="_blank" }
- [Git : le fichier .gitignore](https://git-scm.com/docs/gitignore/fr){ target="_blank" }
