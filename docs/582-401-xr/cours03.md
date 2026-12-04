# Cours 3 — Événements : du CES au C#

*[CES]: Collider Event System
*[XRI]: XR Interaction Toolkit

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Ouvrir la boîte noire du CES | 15 min | Théorie |
| Le modèle événementiel | 20 min | Théorie |
| Les événements XRI | 30 min | Théorie |
| Les références | 20 min | Théorie |
| Les collisions par code | 20 min | Théorie |
| Déboguer | 15 min | Théorie |
| Kata 1 — Le mini-CES | 120 min | Labo |
| Hors classe | ≈ 2 h | |

## Ouvrir la boîte noire du CES

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - Montrer le code du CES, ou une version épurée : `OnTriggerEnter` → condition → `UnityEvent.Invoke()`
    - Message central : la logique est connue depuis le 301; il ne manque que la syntaxe
    - Rappel des trois règles du code du cours (CES et exigences, défense de code, boîte à outils)

## Le modèle événementiel

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Émetteur et abonnés; découplage
    - `UnityEvent` (sérialisé, branché dans l'Inspector) vs `event Action` (C# pur, code seulement) — `UnityEvent` d'abord
    - `UnityEvent<float>` pour transmettre une valeur
    - S'abonner par code : `AddListener` dans `OnEnable`, `RemoveListener` dans `OnDisable` (sinon : appels sur objets détruits, abonnements en double)

## Les événements XRI

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Espaces de noms XRI 3 : `UnityEngine.XR.Interaction.Toolkit`, `UnityEngine.XR.Interaction.Toolkit.Interactables` (`XRGrabInteractable`, `XRSimpleInteractable`)
    - Événements : `hoverEntered` / `hoverExited`, `selectEntered` / `selectExited`, `activated` / `deactivated` (gâchette pendant la saisie)
    - Signature : `void OnSaisie(SelectEnterEventArgs args)`; `args.interactorObject.transform` → quelle main tient l'objet
    - Démonstration : une lampe qui s'allume à la saisie et s'éteint au lâcher — d'abord deux méthodes publiques branchées dans l'Inspector, puis la même chose par code
    - Pièges : interactable sans `Collider` = aucun événement; `Rigidbody` requis pour la saisie

## Les références

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - `[SerializeField] private` plutôt que `public` : même visibilité dans l'Inspector, sans exposer le champ aux autres scripts
    - `GetComponent<T>()` une seule fois, dans `Awake`; `TryGetComponent(out T c)` pour tester sans exception; `[RequireComponent(typeof(AudioSource))]`
    - `NullReferenceException` : lire la pile d'appels, double-cliquer pour atteindre la ligne fautive
    - Jamais de `GameObject.Find` dans `Update`

## Les collisions par code

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - `OnTriggerEnter(Collider other)` / `OnTriggerExit` : un des deux objets porte un `Rigidbody` (cinématique accepté), l'autre `isTrigger`
    - `OnCollisionEnter(Collision c)` : `c.relativeVelocity.magnitude` → volume d'un son d'impact (`PlayOneShot(clip, volume)`); plafonner, et ignorer les petites valeurs (bruit au repos)
    - `CompareTag("Player")` plutôt que `tag ==`; calques et matrice de collision (`Project Settings > Physics`)
    - Que détecter chez le joueur XR : le `CharacterController` de l'XR Origin, la tête (collider sur la caméra) ou les mains — à choisir selon l'intention

## Déboguer

*≈ 15 min · théorie*

??? note "Notes enseignant"
    - `Debug.Log($"Entrée de {other.name}", this)` : le second argument sélectionne l'objet quand on clique sur le message
    - Débogueur : VS Code + extension Unity (ou Visual Studio), mode *Debug* activé dans la barre d'état d'Unity, point d'arrêt, inspection des variables, pas à pas
    - Sur le casque, les `Debug.Log` partent dans les journaux Android — vu à la S13

## Kata 1 — Le mini-CES

*≈ 120 min · labo*

??? note "Notes enseignant"
    - `ZoneEvenement.cs` (≈ 40 lignes) : `[SerializeField] string tagFiltre`, `UnityEvent onEnter`, `UnityEvent onExit`, option « une seule fois »
    - Objet qui réagit à sa saisie et à son lâcher : méthodes écrites par l'élève, branchées sur `selectEntered` / `selectExited`
    - Dernières 20 minutes : correction en classe (formatif); scripts rangés dans `Assets/_/scripts/` → **curiosités 1 et 2** du cabinet
    - Défi pour les plus rapides : délai d'activation et compteur d'entrées

## Hors classe

*≈ 2 h*

??? note "Notes enseignant"
    - Terminer le kata 1
    - Une expérience du carnet d'essais
