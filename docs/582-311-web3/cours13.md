# Cours 13

<!-- ![](./assets/images/calm.webp){.w-100} -->

*[glTF]: Graphics Library Transmission Format
*[glb] : Graphics Library Binary

## Objectif du jour

![type:video](./assets/videos/target-arrow.webm){.h-auto}

- Choisir une option de la touche supplémentaire et l'intégrer de façon pertinente dans `jeu.html`
- Monter le formulaire de contact avec DaisyUI dans `contact.html`
  - Envoyer un vrai courriel avec **EmailJS** et afficher un message de succès ou d'erreur au visiteur
- Faire au moins un _commit_ aujourd'hui

## « Touche supplémentaire »

Que ce soit `<model-viewer>`, Chart.js, Barba ou PhotoSwipe, chaque librairie s'intègre de la même façon :

1. **Installer** la librairie avec npm (aucun CDN)
1. **Préparer** le HTML nécessaire
1. **Écrire** son code dans **son propre fichier** dans `src/`, importé dans `main.js`
1. **Vérifier** que le conteneur existe avant d'appeler la librairie

```js title="src/main.js"
import "./style.css"
import "./gsap.js"
import "./galerie.js" // Exemple de fichier touche supplémentaire
```

!!! warning "Un site de plusieurs pages"

    Comme `main.js` est chargé sur **toutes** les pages, le code ajouté pour une page s'exécute aussi sur les pages même quand son conteneur n'existe pas (`querySelector` retourne `null` et la librairie affiche une erreur dans la console). Le code va donc dans un bloc conditionnel :

    ```js hl_lines="4 8"
    // #bar est sur l'accueil seulement
    const foo = document.querySelector("#bar");

    if (foo) {
      gsap.to(foo, { 
        //...
      })
    }
    ```

## `<model-viewer>` {#model-viewer}

![type:video](./assets/videos/3dface.webm){.h-auto}

**[`<model-viewer>`](https://modelviewer.dev/)** (Google) affiche un modèle 3D interactif avec **une balise HTML** 🤯.

### Format Web

Le format 3D en Web s'appelle [**glTF**](https://threejsresources.com/3d-models-for-websites). Il existe sous deux formes.

| Format | Description |
| :--- | :--- |
| `.gltf` | Plus lourd, mais déboguable |
| `.glb` ⭐️ | Fichier binaire optimisé |

??? question "`.fbx` et `.obj`"

    Ce sont des formats d'**échange** entre logiciels 3D, pas des formats de diffusion.

    - `.obj` n'enregistre que les mesh
    - `.fbx` est propriétaire (Autodesk)
    - `.glb` est _open source_

### Exporter un `.glb` depuis Unity

Les modèles du jeu sont déjà importés dans Unity, avec leurs matériaux refaits. Le plus simple est donc d'exporter le `.glb` **directement depuis Unity**, avec le paquet **Unity glTFast**.

Dans Unity : 

- Ouvrir le **Package Manager**
- Cliquer sur le **+**, puis **Install package by a technical name**
- Entrer `com.unity.cloud.gltfast` puis **Install**
- Dans la **Hierarchy**, sélectionner l'objet à exporter

  ??? tip "Avant d'exporter"

      - Placer l'objet à la position `0, 0, 0`, sans rotation, avec une échelle de `1, 1, 1`
      - Les matériaux **Lit** standards (URP) s'exportent bien.

- Menu *GameObject > Export glTF > **glTF-Binary (.glb)***
- Tester rapidement que l'export a fonctionné avec **[l'éditeur de model-viewer](https://modelviewer.dev/editor/)**
 
### Optimiser

Prenez le temps d'optimiser votre fichier en le passant dans **[optimizeglb.com](https://optimizeglb.com/dashboard)**.

<figure markdown>![](./assets/images/glb-optim.png){data-zoom-image}</figure>

### Positionner le fichier

Dans le projet Vite, les modèles vont dans `public/` :

```txt
public/
└── modeles/
    └── epee.glb
```

### Installation de `<model-viewer>`

```bash title="Terminal"
npm install @google/model-viewer three
```

```js title="src/main.js"
import "@google/model-viewer"
```

### Le HTML

```html title="jeu.html"
<model-viewer
  id="vitrine"
  src="./modeles/epee.glb"
  loading="lazy"
  camera-controls
  class="w-full h-[60vh]"
  alt="L'épée légendaire du héros">
</model-viewer>
```

??? info "Attributs"

    | Attribut | Rôle |
    | :--- | :--- |
    | `camera-controls` | Permet de tourner autour du modèle (souris ou doigt) |
    | `disable-zoom` | Désactive le zoom à la molette |
    | `auto-rotate` | Rotation automatique lente |
    | `camera-orbit` | Angle de la caméra : _theta_, _phi_ et _radius_ <br>Ex. : `camera-orbit="45deg 75deg 105%"` |
    | `shadow-intensity` | Ombre portée au sol (`0` à `1`)<br>Ex. :  `shadow-intensity="0.8"` |
    | `exposure` | Luminosité générale<br>Ex. : `exposure="1.2"` |
    | `environment-image` | Éclairage d'ambiance (`"neutral"` ou une image HDR) |

    Tous les attributs sont documentés, avec exemples interactifs, sur **[modelviewer.dev](https://modelviewer.dev/docs/)**.

<iframe src="https://tim-montmorency.com/Fragment/v/?f=model-viewer&onglets=html,css,resultat&actif=resultat&modifiable=1&disposition=onglets&numeros=1" class="aspect-16-9" style="width:100%;border:0" loading="lazy"></iframe>

### `<model-viewer>` + GSAP

GSAP ne modifie pas juste du CSS. Il peut aussi "animer" des variables, qui ensuivent peuvent servir à `<model-viewer>` !

La propriété `cameraOrbit` contrôle l'angle de la caméra. GSAP anime un nombre dans un objet et `onUpdate` transmet ce nombre au modèle à chaque image.

```js title="src/gsap.js"
const vitrine = document.querySelector("#vitrine");

if (vitrine) {
  const camera = { theta: 0 };

  gsap.to(camera, {
    theta: 360,
    duration: 6,
    ease: "none",
    repeat: -1,
    onUpdate: () => {
      vitrine.cameraOrbit = `${camera.theta}deg 75deg 105%`
    }
  })
}
```

<iframe src="https://tim-montmorency.com/Fragment/v/?f=model-viewer-gsap&actif=resultat&modifiable=1&disposition=onglets&numeros=1" class="aspect-16-9" style="width:100%;border:0" loading="lazy"></iframe>

## Chart.js {#chartjs}

**[Chart.js](https://www.chartjs.org/)** transforme des données en **graphiques** animés, dessinés dans une balise `<canvas>`.

<iframe src="https://tim-montmorency.com/Fragment/v/?f=chart-js&actif=resultat&modifiable=1&disposition=onglets&numeros=1" class="aspect-16-9" style="width:100%;border:0" loading="lazy"></iframe>

### Installation

```bash title="Terminal"
npm install chart.js
```

### Le HTML

La `<div>` conteneur contrôle la taille du graphique :

```html title="jeu.html"
<div class="w-full max-w-xl">
  <canvas id="stats-classes"></canvas>
</div>
```

### Le JavaScript

```js title="src/main.js"
import "./graphiques.js"
```

Le graphique se crée avec `new Chart(cible, configuration)`. La configuration est un objet à trois clés : **`type`**, **`data`** et **`options`**.

```js title="src/graphiques.js"
import Chart from "chart.js/auto"

const ctx = document.querySelector("#stats-classes")

if (ctx) {
  new Chart(ctx, {
    // 1. le type de graphique
    type: "radar", 
    // 2. les données
    data: {        
      labels: ["Force", "Agilité", "Magie", "Défense", "Vitesse"],
      datasets: [
        { label: "Guerrière", data: [9, 5, 2, 8, 4] },
        { label: "Mage", data: [2, 4, 10, 3, 6] }
      ]
    },
    // 3. les réglages
    options: {                                   
      plugins: {
        title: { display: true, text: "Les classes du jeu" }
      }
    }
  })
}
```

??? note "Les configurations"

    | Clé | Rôle |
    | :--- | :--- |
    | `type` | `bar`, `line`, `pie`, `doughnut`, `radar` ou `polarArea` |
    | `labels` | Les étiquettes de l'axe |
    | `datasets` | Un ou plusieurs **jeux de données** à tracer |
    | `datasets[].label` | Le nom du jeu de données (affiché dans la légende) |
    | `datasets[].data` | Les valeurs, **alignées** sur les `labels` (5 étiquettes → 5 valeurs) |
    | `datasets[].backgroundColor`<br>`datasets[].borderColor` | Les couleurs, lisibles dans les **deux thèmes** |
    | `options.plugins.legend` | Position/affichage de la légende (ex. : `{ position: "top" }`) |
    | `options.plugins.title` | Titre du graphique |
    | `options.scales.y.beginAtZero` | Axe vertical à partir de 0 (`bar` et `line`) |

??? note "Les couleurs"

    Chaque jeu de données reçoit ses propres couleurs. Une couleur hexadécimale à 8 caractères ajoute de la transparence au remplissage (`80` = 50 %).

    ```js title="src/graphiques.js"
    datasets: [
      {
        label: "Guerrière",
        data: [9, 5, 2, 8, 4],
        borderColor: "#f87171",       // contour
        backgroundColor: "#f8717180", // remplissage semi-transparent
      },
      // ...
    ]
    ```

    Pour les graphiques `pie`, `doughnut` et `polarArea`, `backgroundColor` reçoit plutôt **un tableau**, avec une couleur par portion :

    ```js
    backgroundColor: ["#f87171", "#60a5fa", "#facc15"]
    ```

## Barba {#barba}

Sur un site de plusieurs pages, chaque lien recharge la page au complet : la musique d'ambiance s'arrête. **[Barba](https://barba.js.org/)** intercepte les liens, charge la page suivante en arrière-plan et ne remplace **qu'une partie** de la page. Tout ce qui se trouve en dehors de cette partie (le header, le bouton son, la balise `<audio>`) reste en place, et la musique continue.

<iframe src="https://tim-montmorency.com/Fragment/v/?f=barba&onglets=html,js,resultat&actif=resultat&modifiable=1&disposition=onglets&numeros=1" class="aspect-16-9" style="width:100%;border:0" loading="lazy"></iframe>

### Installation

```bash title="Terminal"
npm install @barba/core
```

### Le HTML

Deux attributs suffisent : `data-barba="wrapper"` sur le `<body>`, et `data-barba="container"` sur la partie qui change d'une page à l'autre. **Les trois pages** ont la même structure.

```html title="index.html" hl_lines="1 7"
<body data-barba="wrapper">

  <!-- Tout ce qui est hors du conteneur (header, footer, script, etc.) reste en place d'une page à l'autre -->
  <header>...</header>

  <!-- Le container c'est ce qui sera remplacé de page en page -->
  <main data-barba="container">
    ...
  </main>

  <footer>...</footer>

</body>
```

### Le JavaScript

```js title="src/main.js"
import "./barba.js"
```

Les transitions avec Barba se décrivent en trois moments :

- `leave` (la page actuelle disparaît)
- `enter` (la nouvelle apparaît)
- `after` (une fois la nouvelle page en place)

On utilise ici GSAP pour les animations.

```js title="src/barba.js"
import barba from "@barba/core"
import { gsap } from "gsap"
import { ScrollTrigger } from "gsap/ScrollTrigger"
import { gsapAnimations } from "./gsap.js"

barba.init({
  transitions: [{
    
    leave(data) {
      return gsap.to(data.current.container, { opacity: 0, duration: 0.4 })
    },
    
    enter(data) {
      data.current.container.remove() // Retire l'ancienne page (sinon elle pousse la nouvelle vers le bas)
      window.scrollTo(0, 0) // Retourne en haut de la page
      return gsap.from(data.next.container, { opacity: 0, duration: 0.4 })
    },

    after() {
      ScrollTrigger.killAll()
      // Recréer ici les animations de la nouvelle page. Exemple : 
      gsapAnimations() 
    }
    
  }]
})

gsapAnimations() 
```

## PhotoSwipe {#photoswipe}

**[PhotoSwipe](https://photoswipe.com/)** ouvre les images d'une galerie en **plein écran**, avec zoom, flèches, balayage au doigt et fermeture avec la touche ++esc++.

<iframe src="https://tim-montmorency.com/Fragment/v/?f=photoswipe&onglets=html,js,resultat&actif=resultat&modifiable=1&disposition=onglets&numeros=1" class="aspect-4-3" style="width:100%;border:0" loading="lazy"></iframe>

### Installation

```bash title="Terminal"
npm install photoswipe
```

### Les médias

Pour PhotoSwipe, on a besoin d'image pleine résolution et de miniatures pour l'affichagesur le site. QUand on clic sur la miniature, ça charge l'image pleine résolution.

```txt
public/
└── captures/ 👇 grandes versions (ex. : 1920 × 1080)
    ├── zone-foret.webp            
    └── zone-ruines.webp
src/
└── assets/
    └── images/ 👇 miniatures (ex. : 640 × 360)
        ├── zone-foret-mini.webp   
        └── zone-ruines-mini.webp
```

??? question "Pourquoi `public/` pour les grandes versions ?"

    Vite traite les images des balises `<img>`, mais **pas** celles des liens `<a href>`. Une grande version placée dans `src/` fonctionne avec `npx vite`, mais disparaît après `npx vite build`. Dans `public/`, elle est copiée telle quelle dans `dist/`.

### Le HTML

Chaque miniature est entourée d'un lien vers sa grande version. PhotoSwipe a besoin des **dimensions réelles** de la grande version, en pixels.

```html title="jeu.html"
<div id="galerie" class="grid grid-cols-3 gap-4">

  <a href="./captures/zone-foret.webp" data-pswp-width="1920" data-pswp-height="1080">
    <img src="./src/assets/images/zone-foret-mini.webp" alt="..." loading="lazy" class="rounded-box">
  </a>

  <a href="./captures/zone-ruines.webp" data-pswp-width="1920" data-pswp-height="1080">
    <img src="./src/assets/images/zone-ruines-mini.webp" alt="..." loading="lazy" class="rounded-box">
  </a>

  ...

</div>
```

### Le JavaScript

```js title="src/main.js"
import "./galerie.js"
```

```js title="src/galerie.js"
import PhotoSwipeLightbox from "photoswipe/lightbox"
import PhotoSwipe from "photoswipe"
import "photoswipe/style.css"

if (document.querySelector("#galerie")) {
  const lightbox = new PhotoSwipeLightbox({
    gallery: "#galerie",     // le conteneur de la galerie
    children: "a",           // les liens à l'intérieur
    pswpModule: PhotoSwipe,  // le core
  })

  lightbox.init()
}
```

!!! tip "Des dimensions exactes"

    Si `data-pswp-width` et `data-pswp-height` ne correspondent pas à la vraie taille de l'image, elle apparaît étirée ou écrasée en plein écran.

??? info "Quelques options pour PhotoSwipeLightbox"

    | Option | Effet |
    | :--- | :--- |
    | `bgOpacity: 0.9` | Opacité du fond noir |
    | `showHideAnimationType: "fade"` | Animation d'ouverture : `"zoom"` (défaut), `"fade"` ou `"none"` |
    | `wheelToZoom: true` | Zoom avec la molette de la souris |
    | `loop: false` | Ne revient pas à la première image après la dernière |

    Toutes les options sont dans la [documentation](https://photoswipe.com/options/).

## EmailJS

![type:video](./assets/videos/cat-mail.webm){.h-auto}

> Le formulaire de la page *Contact* doit **réellement envoyer un courriel**.

Le site n'aura pas de serveur pour envoyer des courriels. Donc **[EmailJS](https://www.emailjs.com/)** jouera ce rôle. C'est un service qui envoie le courriel directement depuis le navigateur avec javascript. 

La version gratuite permet l'envoie de 200 courriels, amplement suffisant pour notre situation.

### Créer un compte

Créer un compte à l'adresse : <https://dashboard.emailjs.com/sign-up>

<figure markdown>
  ![](./assets/images/email-js-signup.png){data-zoom-image .w-50}
</figure>

### Récupérer la clé publique

La clé publique se trouve dans l'onglet **Account**.

<figure markdown>
  ![](./assets/images/email-js-public-key.png){data-zoom-image .w-50}
</figure>

!!! info "Une clé « publique »"

    Comme son nom l'indique, cette clé est faite pour se retrouver dans le code du site. Elle peut donc être publiée dans le répertoire GitHub.

### Configurer un Email Service

1. Choisir le service **Gmail**
1. Laisser intact le **Service ID** généré automatiquement
1. Cliquer sur **Connect Account** et se connecter avec un compte Gmail
1. Autoriser EmailJS à envoyer des courriels au nom de ce compte
1. Cocher « Send test email to verify configuration »
1. Cliquer sur **Create Service**

<figure markdown>
![](./assets/images/emailjs-gmail.png){data-zoom-image .w-50}
</figure>

### Configurer un Email Template

Les modèles contiennent des **variables**, entre doubles accolades, remplacées par le contenu envoyé en JavaScript.

Autrement dit, si dans le site, un champ a un `name="coucou"`, dans le template la variable `{{coucou}}` sera remplacé par le contenu du champ du site.

<figure markdown>
![](./assets/images/email-js-template-preview.png){data-zoom-image .w-50}
</figure>

1. Choisir le modèle de départ « Contact Us »
1. Cliquer sur **Create Template**
1. **Edit Content** puis **Design Editor** (ou code editor 🤷)
1. Retirer le contenu et ajouter la variable `{{mon_message}}`
1. **Apply Changes**
1. Dans le champ **Subject**, ajouter `{{mon_sujet}}`
1. Dans le champ **Reply To**, ajouter `{{email}}`, pour pouvoir répondre directement au visiteur
1. **Save**

Donc avec cette configuration là, il faudrait un formulaire de 3 champs. Par exemple : 

```html
<input type="email" name="courriel">
<input type="text" name="mon_sujet">
<textarea name="mon_message">  
</textarea>
```

### Installation

```bash title="Terminal"
npm install @emailjs/browser
```

### Le HTML

Un formulaire stylé avec les composants de daisyUI. 

L'attribut `name` de chaque champ sert à le retrouver en JavaScript. 

La `<div>` vide à la fin sert à afficher le message de succès ou d'erreur. (Envoyé ! -ou- Une erreur s'est produite.)

```html title="contact.html"
<form id="formulaire-contact" class="flex flex-col gap-4 max-w-xl">

  <label class="floating-label">
    <span>Courriel</span>
    <input type="email" name="courriel" placeholder="Courriel" class="input w-full" required>
  </label>

  <label class="floating-label">
    <span>Sujet</span>
    <input type="text" name="sujet" placeholder="Sujet" class="input w-full" required>
  </label>

  <label class="floating-label">
    <span>Message</span>
    <textarea name="message" placeholder="Message" class="textarea w-full" required></textarea>
  </label>

  <button type="submit" class="btn btn-primary">Envoyer</button>

  <div id="retour-envoi" role="alert"></div>
</form>
```

### Le JavaScript

```js title="src/main.js"
import "./contact.js"
```

```js title="src/contact.js" hl_lines="7 9 10 19-23"
import emailjs from "@emailjs/browser"

const formulaire = document.querySelector("#formulaire-contact")

if (formulaire) {
  // Initialisation
  emailjs.init({ publicKey: "VOTRE_PUBLIC_KEY" })

  const SERVICE_ID = "service_xxx"
  const TEMPLATE_ID = "template_xxx"

  const bouton = formulaire.querySelector("button[type='submit']")
  const retour = document.querySelector("#retour-envoi")

  formulaire.addEventListener("submit", (event) => {
    event.preventDefault() // évite le rechargement de la page
    bouton.disabled = true // évite les envois en double

    const templateParams = {
      mon_sujet: formulaire.sujet.value,     // <input name="sujet">
      mon_message: formulaire.message.value, // <textarea name="message">
      email: formulaire.courriel.value,      // <input name="courriel">
    }

    emailjs.send(SERVICE_ID, TEMPLATE_ID, templateParams)
      .then(() => {
        // ✅ Succès
        retour.className = "alert alert-success"
        retour.textContent = "Merci ! Votre message a bien été envoyé."
        formulaire.reset()
        // + son, animation 🤷
      })
      .catch(() => {
        // ❌ Erreur
        retour.className = "alert alert-error"
        retour.textContent = "Oups ! L'envoi a échoué. Veuillez réessayer plus tard."
      })
      .finally(() => {
        bouton.disabled = false
      })
  })
}
```

<iframe src="https://tim-montmorency.com/Fragment/v/?f=emailjs&onglets=html,js,resultat&actif=resultat&modifiable=1&disposition=onglets&numeros=1" class="aspect-4-3" style="width:100%;border:0" loading="lazy"></iframe>