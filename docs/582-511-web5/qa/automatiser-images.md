# **Contrôle de la qualité** :material-image-multiple:  Automatiser l'optimisation des images *Un script, une commande*

<div class="essentiel" markdown>
<p class="essentiel__titre">L'essentiel en 3 points</p>

1. *Facultatif* : un script convertit vos *JPG et PNG* en WebP, avec une seule commande. Vos SVG et GIF gardent leur format.
2. Vos *originaux* restent sur votre poste, dans `src-images/`. Seules les images *optimisées* vont dans Git.
3. On mesure le poids *avant*, on lance le script, puis on mesure *après* : c'est votre preuve.

</div>

[:material-download: Télécharger le script fourni (.zip)](demo-optimiser-images.zip){ .md-button .md-button--primary }

## Deux commandes, au choix { #commandes }

| Commande | Ce qu'elle fait |
|---|---|
| `npm run images` | Convertit en WebP. *Les tailles ne changent pas.* Le choix sûr. |
| `npm run images-reduire` | Convertit en WebP, *et* réduit à 2000px de large les images plus larges. |

- Une *spritesheet* (son nom contient `sprite`) garde toujours sa taille.
- Une grande image qui défile, plus large que 2000px? Utilisez `npm run images`, ou gardez-la hors de `src-images/`.
- Une autre largeur? En haut de `optimiser-images.js`, changez `MAX_WIDTH`.

## Installer, une fois par personne { #installer }

<a id="git-bash"></a>

!!! warning "Le terminal : Git Bash, pas PowerShell"
    Au collège, `npm` est bloqué dans PowerShell, le terminal ouvert par défaut. Utilisez *Git Bash*.

<div class="grid grid-1-2">
  <img src="assets/terminal-git-bash.webp" alt="Le menu de la flèche à côté du +, dans le terminal de VS Code : PowerShell, Git Bash, puis Sélectionner le profil par défaut. En bas à droite, le terminal actif indique bash." data-zoom-image>
  <div>
    <p>Dans le panneau du terminal, cliquez sur la flèche à côté du <strong>+</strong> :</p>
    <ul>
      <li><em>Une fois</em> : choisissez <em>Git Bash</em>.</li>
      <li><em>Par défaut, pour toujours</em> : choisissez <em>Sélectionner le profil par défaut</em>, puis <em>Git Bash</em>. Fermez le terminal (la poubelle) et rouvrez-en un.</li>
      <li>À droite du panneau, le terminal doit dire <em>bash</em>, pas <em>powershell</em>.</li>
    </ul>
  </div>
</div>

1. Copiez `package.json`, `optimiser-images.js` et `.gitignore` à la racine de votre dépôt, à côté d'`index.html`. Vous avez déjà un `.gitignore`? Ajoutez-y seulement les 2 lignes qui se trouvent dans la gitignore fourni.
2. Dans le terminal de VS Code, *en Git Bash* ([voir ci-dessus](#git-bash)) : `npm install`.
3. Commit des 3 fichiers. Votre coéquipier fait un *pull*, puis son propre `npm install`.

## Lancer le script { #utiliser }

Chacun optimise les images de *ses* chapitres seulement.

1. Créez votre dossier d'originaux :
   
  - copiez `assets/images/`, renommez la copie `src-images/` et placez-la *à la racine* du dépôt;
  - *dans `src-images/` seulement*, supprimez les dossiers des chapitres de votre coéquipier. Il reste vos originaux à vous.
  - *Ne touchez pas à `assets/images/`* : il garde les images de *tous* les chapitres, celles que le récit affiche.

  ```
  mon-recit/
      assets/images/   <- tous les chapitres : les images publiées
          ch-01/ ch-02/ ch-03/ ch-04/ ch-05/ ch-06/

      src-images/      <- vos chapitres seulement : vos originaux
          ch-01/ ch-02/ ch-05/

      index.html
  ```

2. Dans le terminal Git Bash : `npm run images` (ou `npm run images-reduire` si vous souhaitez à la fois convertir en webp et réduire à max 2000px). Dans la console, chaque ligne affiche le poids avant et après.
3. Dans le code de vos chapitres (json ou autre), remplacez `.jpg` et `.png` par `.webp` : [ tout modifier d'un coup](#remplacer).
4. Rechargez sans cache (++ctrl+shift+r++) et vérifiez chaque image : nette, transparence conservée, spritesheet qui s'anime bien. Trop compressée? Montez `QUALITY` à `90` dans le script, puis relancez.
5. Supprimez les anciens `.jpg` et `.png` de vos chapitres dans `assets/images/`, puis commit.

### Remplacer les extensions d'un coup { #remplacer }

Dans VS Code, ouvrez le fichier (CSS, JS ou `data.json`), puis ++ctrl+h++. Activez les expressions régulières (`.*`), et :

- Rechercher : `\.(jpe?g|png)\b`
- Remplacer : `.webp`

!!! warning "Dans `data.json` : seulement vos chapitres"
    Sélectionnez d'abord le bloc de vos chapitres, puis activez *Rechercher dans la sélection* (++alt+l++).

## Problèmes fréquents { #problemes }

| Symptôme | Solution |
|---|---|
| `npm.ps1 cannot be loaded`, ou « l'exécution de scripts est désactivée » | Vous êtes dans PowerShell : ouvrez [Git Bash](#git-bash). |
| `npm` n'est pas reconnu | Vérifiez Node avec `node -v`, puis fermez et rouvrez VS Code. |
| `Cannot find module 'sharp'` | Lancez `npm install` sur ce poste. |
| `Dossier src-images/ introuvable` | Déplacez-le à la racine, à côté d'`index.html`. |
| `ERREUR` devant une image | Image trop grande (plus de 16 383px) ou abîmée : optimisez-la à la main. |
| Les anciennes images s'affichent encore | Remplacez les extensions, puis rechargez sans cache. |

??? info "Pour les curieux : ce que contient le zip"
    | Fichier | À quoi il sert |
    |---|---|
    | `package.json` | Dit à *npm* quel outil installer ([sharp](https://sharp.pixelplumbing.com/){ target="_blank" }) et définit les 2 commandes. |
    | `optimiser-images.js` | Le script. Il tourne dans *Node*, pas dans le navigateur. |
    | `.gitignore` | Exclut de Git `node_modules/` (l'outil, lourd, recréé par `npm install`) et `src-images/` (vos originaux). |
    | `README.md` | Un résumé des étapes, inutile dans votre dépôt. |

    Pourquoi chacun fait son `npm install`? Ni l'outil (`node_modules/`) ni les originaux (`src-images/`) ne passent par Git : pour convertir ses images, chacun a besoin de l'outil sur son poste.
