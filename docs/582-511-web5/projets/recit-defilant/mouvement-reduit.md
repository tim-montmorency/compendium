# **Récit défilant** :material-motion-pause-outline:  Le mouvement réduit *Un récit lisible sans animation*

<div class="class-content-link">
  <img src="../../assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

<div class="essentiel" markdown>
<p class="essentiel__titre">L'essentiel en 3 points</p>

1. Certaines personnes demandent moins de mouvement dans leur système (vertiges, nausées, troubles de l'attention). Votre récit doit rester *lisible au complet* pour elles : c'est exigé à la remise finale.
2. Avec le mouvement réduit, les animations disparaissent ou deviennent un simple fondu. *Le contenu, lui, reste là* : textes, images, données.
3. Le piège : un élément caché au départ par une animation, qui ne réapparaît jamais. On l'évite en gardant l'*état final dans le CSS*.

</div>

## Tester votre récit { #tester }

1. Activez le mouvement réduit dans votre navigateur :
   
  - ***Chrome*** : 
    - outils de développement (++f12++), cliquez dans leur panneau, puis ++ctrl+shift+p++, tapez « reduced motion », choisissez *prefers-reduced-motion: reduce*. Gardez les outils ouverts pendant tout le test.
    - ou
    - Sinon : [ ⋮ ] > More tools > Rendering > Emulate CSS media feature *prefers-reduced-motion*. 
  - ***Firefox*** : à l'adresse `about:config`, réglez `ui.prefersReducedMotion` à `1`.

2. Vérifiez que c'est actif : dans la console, `matchMedia('(prefers-reduced-motion: reduce)').matches` doit répondre `true`.
3. Rechargez, puis parcourez tout votre récit, du début à la fin.

## Ce que le récit doit donner { #attendu }

- Tout le texte est visible et se lit.
- Toutes les images sont à leur place.
- Aucune section épinglée ne reste vide ou interminable.
- La dataviz affiche ses données, sans animation.
- Les liens du navigateur de chapitres mènent au chapitre sans défilement doux.

## Les pièges fréquents { #pieges }

| Ce que vous voyez | La cause | La correction |
|---|---|---|
| Un texte ou une image invisible | L'élément est mis à `opacity: 0` (CSS ou `gsap.set()`) en dehors du mouvement réduit | Laissez l'élément visible dans le CSS, et animez avec `gsap.from()`*dans `gsap.matchMedia()` |
| Un texte découpé (SplitText) caché ou en morceaux | Le SplitText est créé en dehors de `gsap.matchMedia()` | Créez le SplitText dans `gsap.matchMedia()` : GSAP le défait tout seul |
| Une section épinglée vide, ou très longue | Le ScrollTrigger avec `pin` est en dehors de `gsap.matchMedia()` | Mettez-le dans `gsap.matchMedia()` |
| Une animation CSS au défilement encore active | Pas de `@media (prefers-reduced-motion: no-preference)` | Enveloppez l'animation dans ce `@media` |
| Une spritesheet ou une parallaxe qui bouge encore | Même cause | Même correction |

## Le patron à appliquer { #patron }

**En GSAP**, dans le `animate()` de votre chapitre :

```js
const mm = gsap.matchMedia();

mm.add("(prefers-reduced-motion: no-preference)", () => {
  // Toutes les animations GSAP du chapitre, ici
  gsap.from(".ch-02 h2", {
    opacity: 0,
    y: 40,
    scrollTrigger: { trigger: ".ch-02", start: "top 70%" },
  });
});
```

Avec `gsap.from()`, l'élément part de l'état indiqué et *arrive à son état CSS normal*. Avec le mouvement réduit, rien n'est créé : l'élément reste simplement à son état CSS, visible.

**En CSS** :

```css
@media (prefers-reduced-motion: no-preference) {
  .ch-03 .loup {
    animation: marcher 0.8s steps(8) infinite;
  }
}
```

L'animation n'existe que pour les personnes qui n'ont rien demandé. Pour les autres, l'élément reste à son état CSS de base.

## Le raccourci : vous avez déjà des `gsap.to()` partout { #raccourci }

Pas le temps de tout réécrire avec `gsap.matchMedia()`? Ajoutez ce bloc *une seule fois*, à la fin de `init()` dans `main.js`, après tous les `animate()` et le `ScrollTrigger.refresh()`. Avec le mouvement réduit, chaque animation saute directement à sa fin, et les épinglages sont retirés.

```js
// Mouvement réduit : chaque animation saute à sa fin
if (matchMedia("(prefers-reduced-motion: reduce)").matches) {
  ScrollTrigger.getAll().forEach((st) => {
    const anim = st.animation;
    st.kill(true, true); // retire le pin, garde l'animation
    if (anim) anim.progress(1); // l'animation saute à sa fin
  });
  // Les animations sans ScrollTrigger (ex. une boucle)
  gsap.globalTimeline.getChildren().forEach((t) => {
    t.progress(1).pause();
  });
}
```

Une animation créée *plus tard* (par exemple la dataviz, créée après le fetch) n'est pas prise par ce bloc. Elle a besoin du même test, juste avant sa création.

Pour vos animations CSS, ce filet de sécurité les coupe toutes avec le mouvement réduit :

```css
@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after {
    animation: none !important;
    transition: none !important;
  }
}
```

Vérifiez quanvotre récit après : un élément dont l'*état CSS de base* est caché (`opacity: 0`) le restera.

## Notes de cours sur le sujet 

- [animations au défilement en CSS](../../css/animations-scroll.md#deux-regles-obligatoires)
- [le mouvement réduit avec GSAP](../../js/gsap-bases.md#le-mouvement-reduit-avec-gsap)
- [la parallaxe](../../css/parallaxe.md)
- [la spritesheet](../../css/animation-spritesheet.md#moins-de-mouvement)
