# Cours 4 — Temps, conditions et états

*[XRI]: XR Interaction Toolkit

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Le temps | 25 min | Théorie |
| L'espace comme condition | 25 min | Théorie |
| Les états | 20 min | Théorie |
| Le son et les particules par code | 25 min | Théorie |
| L'Input System | 25 min | Théorie |
| Kata 2 — L'objet qui s'éveille | 120 min | Labo |
| Hors classe | ≈ 2 h 30 | |

## Le temps

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - `Time.deltaTime`, minuterie accumulée : `t += Time.deltaTime; if (t >= delai) { … }`
    - Coroutines : `IEnumerator`, `yield return new WaitForSeconds(2f)`, `StartCoroutine` / `StopCoroutine` (conserver la référence `Coroutine`)
    - Unity 6, en mention : `await Awaitable.WaitForSecondsAsync(2f);`
    - Pièges : une coroutine s'arrête quand son objet est désactivé; `WaitForSeconds` dépend de `Time.timeScale` (sinon `WaitForSecondsRealtime`)

## L'espace comme condition

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - `Vector3.Distance(a, b)`; `sqrMagnitude` dans les boucles (mention)
    - **Regard** : `Vector3.Dot(cam.forward, (cible.position - cam.position).normalized) > 0.95f` (cône d'environ 18°); seuil exposé dans l'Inspector
    - `Camera.main` = caméra de l'XR Origin (tag `MainCamera`) — à mettre en cache dans `Awake`
    - Variante avec occultation : `Physics.Raycast` depuis la caméra
    - Condition combinée à démontrer : regardé **et** à moins de 2 m **pendant** 2 s

## Les états

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - `enum EtatObjet { Endormi, Eveil, Actif, Epuise }` + `switch` dans `Update`
    - Méthode `ChangerEtat(EtatObjet nouvel)` qui exécute le code d'entrée et de sortie une seule fois
    - Parallèle explicite avec l'Animator du 301 : états, transitions, conditions — la même logique, maintenant écrite
    - Piège typique : code d'entrée placé dans le `switch`, donc exécuté à chaque image

## Le son et les particules par code

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - `AudioSource` : `Play`, `Stop`, `PlayOneShot`, `pitch`, `volume`
    - `AudioMixer` : exposer un paramètre (clic droit sur le volume du groupe → *Expose*), `mixer.SetFloat("VolumeAmbiance", dB)`; échelle en dB de −80 à 0, conversion `20f * Mathf.Log10(lineaire)`
    - *Snapshots* : `snapshot.TransitionTo(1.5f)`
    - `ParticleSystem` : `Play`, `Stop`; les modules sont des structures :
        - `var em = ps.emission; em.rateOverTime = 50f;`
        - `ps.emission.rateOverTime = 50f;` **ne compile pas** (CS1612)
        - `var main = ps.main; main.startColor = couleur;`

## L'Input System

*≈ 25 min · théorie*

??? note "Notes enseignant"
    - Champ `[SerializeField] InputActionReference boutonA` → action de l'asset *XRI Default Input Actions*, ou d'un asset maison avec la liaison `<XRController>{RightHand}/primaryButton`
    - `boutonA.action.performed += OnAppui;` dans `OnEnable`, `-=` dans `OnDisable`; `canceled` pour le relâchement
    - L'action doit être **activée** : l'`Input Action Manager` du rig active les assets de sa liste; un asset maison → l'ajouter à la liste, ou appeler `Enable()`
    - Pourquoi pas `Keyboard.current` : le projet doit fonctionner sur le casque et au simulateur
    - Le simulateur émule les boutons de manette : test sans casque possible

## Kata 2 — L'objet qui s'éveille

*≈ 120 min · labo*

??? note "Notes enseignant"
    - Regardé pendant 2 s : `Endormi` → `Eveil` → `Actif` → `Epuise`; chaque état change le son (clip ou hauteur) et les particules (débit ou couleur); le bouton A ramène à `Endormi`
    - Dernières 20 minutes : correction en classe (formatif)
    - → **curiosités 3 et 4** du cabinet

## Hors classe

*≈ 2 h 30*

??? note "Notes enseignant"
    - Terminer le kata 2
    - Compléter les fiches et la synthèse du **carnet d'essais** — remise la veille de la S5 (évaluation 2, 5 %)
