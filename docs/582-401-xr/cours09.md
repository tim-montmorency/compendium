# Cours 9 — Lumière, ambiance et performance

*[URP]: Universal Render Pipeline
*[GI]: Illumination globale
*[RM]: Réalité mixte
*[RV]: Réalité virtuelle

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| URP sur casque autonome | 30 min | Théorie |
| La lumière en RM | 10 min | Théorie |
| Effets plein écran en RV | 20 min | Théorie |
| Particules | 10 min | Théorie |
| Mesurer | 20 min | Théorie |
| Optimiser le son | 10 min | Théorie |
| Une recette de shader | 10 min | Théorie |
| Code de la séance | 10 min | Théorie |
| Atelier et jalon F1 | 120 min | Labo |
| Hors classe | ≈ 2 h | |

## URP sur casque autonome

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Asset URP : MSAA 4×, HDR désactivé, *Render Scale* 1, textures de profondeur et d'opaques désactivées sauf besoin, SRP Batcher actif
    - Ombres : une seule lumière principale, ombres dures, distance courte, une cascade; lumières additionnelles par sommet ou désactivées
    - Éclairage cuit : `Window > Rendering > Lighting`; lumières *Baked* ou *Mixed* (mode *Subtractive*, le moins coûteux); *Progressive GPU*; objets *Contribute GI*
    - *Light Probe Group* pour les objets dynamiques — les objets saisis se déplacent et doivent recevoir la lumière cuite
    - *Reflection Probes* cuites; skybox; brouillard URP (peu coûteux)
    - Fonctionnalités OpenXR Meta : rendu fovéal (*Foveated Rendering*); Application SpaceWarp en mention

## La lumière en RM

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Pas d'estimation de la lumière réelle sur Quest : régler à la main la lumière virtuelle pour la pièce
    - Ombre portée sur le plancher réel : matériau sur le plan détecté qui ne rend que l'ombre (Shader Graph)

## Effets plein écran en RV

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Fonctionnent : *tonemapping* (Neutral ou ACES), ajustements de couleur, *bloom* d'intensité modérée, vignette légère
    - À proscrire : *motion blur*, profondeur de champ (l'œil fait sa propre mise au point), aberration chromatique forte, grain, distorsion de lentille
    - Coût : chaque effet est une passe plein écran, en stéréo, sur un GPU mobile
    - Unity 6.3 : post-traitement *on-tile* pour la XR autonome (billet Unity de février 2026) — à explorer avant la séance
    - Rappel de l'écart assumé au devis (voir le plan de cours)

## Particules

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - Surdessin : des quads transparents empilés coûtent cher sur GPU mobile — limiter *Max Particles* et la taille à l'écran
    - Module *Collision* : *Planes* peu coûteux, *World* coûteux
    - Particules de maillages : GPU Instancing

## Mesurer

*≈ 20 min · théorie*

??? note "Notes enseignant"
    - Cible : **72 images par seconde tenues sur Quest 2** (le Quest 3 accepte aussi 90 et 120 Hz)
    - **OVR Metrics Tool** sur le casque : superposition FPS, utilisation GPU et CPU
    - Profiler : *Development Build* + *Autoconnect Profiler*, connexion par USB; regarder le CPU principal, le rendu et le GC
    - *Frame Debugger* dans l'éditeur; fenêtre *Statistics*
    - Règle : mesurer avant d'optimiser

## Optimiser le son

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - *Load Type* : *Decompress On Load* (effets courts), *Compressed In Memory* (moyens), *Streaming* (musique)
    - Qualité Vorbis; **Force To Mono** pour les sons spatialisés (un son 3D devrait être mono)
    - Nombre de voix simultanées : `Project Settings > Audio`

## Une recette de shader

*≈ 10 min · démonstration*

??? note "Notes enseignant"
    - Shader Graph, dissolution : bruit → `Step` contre un seuil → *Alpha Clip*; bord émissif; propriété de seuil exposée
    - Pilotée par script : `material.SetFloat("_Seuil", t)` dans une coroutine
    - Recette copiable, sans théorie des nœuds

## Code de la séance

*≈ 10 min · théorie*

??? note "Notes enseignant"
    - `UnityEngine.Pool.ObjectPool<T>` : `createFunc`, `actionOnGet`, `actionOnRelease`; `Release` au lieu de `Destroy`
    - Éviter les allocations dans `Update` : les pics du ramasse-miettes = saccades, très visibles en RV
    - Jamais de `Find` ni de `GetComponent` dans `Update`

## Atelier et jalon F1 — Prototype jouable

*≈ 120 min · labo, rotation*

??? note "Notes enseignant"
    - Attendu : greybox complète sur le casque, parcourable du début à la fin; chaque membre montre son système au stade « fonctionne, mais laid »; APK installé
    - Rencontre tableau ouvert; avis écrit; *issues* `must` / `should` étiquetées `f1` et assignées à un membre précis
    - Premier contrôle de *scope*

## Hors classe

*≈ 2 h*

??? note "Notes enseignant"
    - *Issues* de F1
    - Passe lumière et performance sur sa partie; entrée de *devlog*
