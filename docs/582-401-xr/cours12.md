# Cours 12 — Ensemble dans le même espace

*[NGO]: Netcode for GameObjects
*[RPC]: Appel de procédure distante
*[MPPM]: Multiplayer Play Mode
*[RM]: Réalité mixte
*[RV]: Réalité virtuelle

!!! warning "Squelette de séance — à remplacer"
    Table des matières tirée du [plan de cours](./plan-de-cours.md). Les blocs repliés « Notes enseignant » servent à la préparation et sont à supprimer une fois la matière rédigée.

| Bloc | Durée | Type |
|------|-------|------|
| Préparation (semaines précédentes) | — | Préparation |
| Les concepts du multijoueur | 45 min | Théorie |
| Aligner les mondes et sécurité | 30 min | Théorie |
| Un objet partagé par équipe | 60 min | Labo |
| Intégration | 15 min | Labo |
| Au Grand studio | 90 min | Labo |
| Hors classe | ≈ 3 h | |

## Préparation

??? note "Notes enseignant"
    - **Projet de base** : Unity Hub → nouveau projet → gabarit **VR Multiplayer** (v2.1 ou plus récente)
        - *Session Manager* : mode d'hébergement **local** (ajouté en 2.1.0 avec le support hors ligne / réseau local)
        - Désactiver le clavardage vocal (Vivox exige les services en ligne) — un fil du forum Unity décrit comment simuler le `VoiceChatManager`
        - Android : `Player Settings > Internet Access : Require` (sinon aucun socket réseau)
    - **Hôte** : un Quest, ou un build PC autonome branché au routeur (plus stable) — choisir et tester
    - **Routeur dédié** : Wi-Fi 5 GHz, SSID propre, aucune connexion Internet, DHCP, **isolation des clients désactivée**; casques connectés d'avance (ils afficheront « aucun accès Internet »)
    - Test complet sur 2 Quest 2 + 2 Quest 3 au moins une semaine avant
    - Grand studio réservé; limite de jeu tracée sur chaque casque **dans le Grand studio**
    - Repère au sol : ruban adhésif en X + flèche

## Les concepts du multijoueur

*≈ 45 min · théorie*

??? note "Notes enseignant"
    - Un seul état du monde → un état **partagé** à synchroniser
    - NGO 2.x : `NetworkManager`; `UnityTransport` (adresse, port 7777 par défaut); hôte = serveur + client
    - `NetworkObject` (le *prefab* doit figurer dans la liste `NetworkPrefabsList`); `NetworkTransform` (autorité serveur ou propriétaire)
    - `NetworkVariable<T>` : écriture serveur par défaut, événement `OnValueChanged`
    - **RPC** NGO 2 : `[Rpc(SendTo.Everyone)] void JouerEffetRpc()` — le nom doit se terminer par `Rpc`; c'est un événement qui traverse le réseau, dans la continuité directe de la S3
    - Propriété : `ChangeOwnership` côté serveur; pourquoi un objet saisi change de propriétaire (fluidité pour la main qui le tient); l'interactable réseau du gabarit gère déjà le transfert — **le lire avant d'écrire le sien**
    - Latence : ce que voit chacun n'est jamais exactement le même instant

## Aligner les mondes et sécurité

*≈ 30 min · théorie*

??? note "Notes enseignant"
    - Méthode du cours : chaque joueur se place sur le X, face à la flèche, et maintient le bouton Meta pour recentrer; l'origine de la scène correspond au X; une dérive de quelques centimètres est acceptable
    - Méthode de l'industrie, présentée seulement : ancres spatiales partagées + découverte de colocalisation (SDK Meta) — découverte par Bluetooth, partage par groupe, accès Internet et compte développeur vérifié requis
    - Sécurité en RV : personne ne voit les autres → avatars (tête et mains) obligatoires, **6 à 8 joueurs au maximum par vague**, observateurs sans casque qui surveillent
    - En RM, le *passthrough* (même en noir et blanc sur Quest 2) laisse voir les autres : le mode le plus sûr pour la colocalisation

## Un objet partagé par équipe

*≈ 60 min · labo*

??? note "Notes enseignant"
    - *Prefab* `ObjetPartage_<equipe>` : `NetworkObject` + `NetworkTransform` + interactable réseau du gabarit + script de l'équipe
    - Script : `activated` (gâchette) → `[Rpc(SendTo.Everyone)]` → son et particules joués chez tous les joueurs
    - Enregistrer le *prefab* dans `NetworkPrefabsList`
    - Test **sans casque** : `Window > Multiplayer > Multiplayer Play Mode` — jusqu'à quatre joueurs (l'éditeur principal + trois joueurs virtuels)

## Intégration

*≈ 15 min · labo*

??? note "Notes enseignant"
    - Collecte des *prefabs* (export `.unitypackage`, ou *pull request* au répertoire de classe pour le prolongement « salle commune »)
    - Compilation de l'APK de classe pendant la pause
    - **Plan B** : un APK préparé d'avance avec les objets de démonstration de l'enseignant, si l'intégration échoue

## Au Grand studio

*≈ 90 min · labo*

??? note "Notes enseignant"
    - Installation de l'APK de classe sur tous les casques (MQDH, par lots)
    - Vagues de 6 à 8 joueurs; les autres observent avec l'axe *Social* de la grille commune
    - Comparaison à chaud avec la sortie : ce que Zero Latency fait que la classe n'a pas fait (calibration, avatars, consignes, débit)

## Hors classe

*≈ 3 h*

??? note "Notes enseignant"
    - Brancher son système pour l'alpha (F3, S13)
    - Entrée de *devlog*
