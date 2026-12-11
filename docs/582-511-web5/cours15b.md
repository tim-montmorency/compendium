# **Cours 15.2** Défenses et correctifs QA
<!-- ven. 11 déc. -->

![](assets/cours15b-banniere.webp){.w-100}


!!! danger "Défenses : à l'heure, sinon zéro"
    L'ordre de passage est pigé au hasard au début du cours. *À l'heure du début, la porte se ferme.* Pas là? C'est une absence à une évaluation : zéro à la défense. Aucun passe-droit.

!!! warning "Avant les défenses, 5 minutes : notez le dépôt que vous avez testé"
    À la défense, vous me montrez les issues que vous avez écrites en QA croisée, *dans le dépôt de l'autre équipe*. Retrouvez-le maintenant, pas pendant votre tour.

    1. Demandez son adresse à l'équipe que vous avez testée, ou retrouvez votre rapport (`Rapport de tests : Prénom`) dans ses issues.
    2. Notez ces 3 liens dans votre journal de bord, sous ce titre :

        ```markdown
        ## QA croisée (QA que j'ai fait du récit d'une autre équipe)

        - Dépôt testé (Dépot GitHub du récit de l'autre équipe) : https://github.com/...
        - Récit testé (Site web live du récit de l'autre équipe) : https://....github.io/...
        - Mon rapport de tests croisés : (le lien de l'issue « Rapport de tests : Prénom »)
        ```

    3. Commitez et poussez votre journal.

    Ce lien sert aussi à votre remise *Récit défilant: QA-mes preuves: évalué 10% individuel* et à votre suivi des correctifs.


## :material-account-voice:  Défenses individuelles { #defense }

Je vous appelle un à un, en privé, dans l'ordre pigé au hasard au début du cours : environ 8 minutes et demie chacun. Vous montrez, expliquez et modifiez en direct le code de *vos* zones.

*En début de cours, tout le monde prépare son poste* (environ 15 minutes), pendant que je pige l'ordre de passage. La première défense commence à *10 h 05* (groupe du matin) ou à *14 h 40* (groupe de l'après-midi). Gardez ensuite votre poste prêt : pas prêt quand j'arrive? Vous passez à la fin de la liste.

### Votre poste, prêt avant votre tour { #poste }

- [ ] Votre travail est commité et poussé, et votre projet est à jour (`git pull` sur `main`).
- [ ] Copilot est désactivé.
- [ ] *VS Code* est ouvert avec votre projet. C'est là que vous ferez les modifications demandées.
- [ ] *Live Server* est lancé depuis VS Code : votre récit en local (`127.0.0.1:5500`). Une modification enregistrée s'y voit tout de suite.
- [ ] Dans votre navigateur, ouvrez un onglet pour chacun de ces éléments :

  - [ ] *Votre récit en ligne*, la version déployée.
  - [ ] *GitHub, les commits* du dépôt de l'équipe, filtrés à votre nom : sur la page du dépôt, cliquez sur *N Commits* (l'icône d'horloge), puis sur *All users*, et choisissez votre nom.

    <video class="w-100" src="assets/cours15b-commits-par-auteur.webm" autoplay muted loop playsinline aria-label="Sur la page du dépôt GitHub, un clic sur 4 Commits ouvre l'historique; le menu All users, puis le nom de l'étudiante, ne garde que ses commits"></video>

  - [ ] *GitHub, vos issues reçues*, fermées : chacune avec son commit `Corrigé #N` ou son commentaire de justification. Dans votre dépôt : onglet *Issues*, puis *Assigned to me* dans la colonne de gauche, puis *Closed*. Cliquez sur *Closed* en dernier : *Assigned to me* revient aux issues ouvertes.

    <video class="w-100" src="assets/cours15b-issues-fermees.webm" autoplay muted loop playsinline aria-label="Dans le dépôt GitHub, l'onglet Issues affiche les issues ouvertes; Closed affiche les issues fermées; Assigned to me, dans la colonne de gauche, ne garde que les issues assignées à la personne"></video>

  - [ ] *GitHub, les issues que vous avez écrites*, dans le dépôt de l'équipe testée : le lien noté dans votre journal, sous *QA croisée*. Onglet *Issues*, menu *Author*, puis votre nom.
  - [ ] *La preuve de votre niveau* : le commit, le chapitre ou l'issue que vous avez donné dans le formulaire. Vous en avez donné plusieurs (3 au maximum)? Ouvrez chacun dans son propre onglet.
  - [ ] *Votre journal de bord*, ouvert sur github.com (`documentation/JOURNAL-prenom.md`) : il y est affiché mis en forme, plus facile à lire que le Markdown brut dans VS Code.

Les modifications se font *en local, dans VS Code, avec Live Server*, pas sur github.com : une modification en ligne prend plusieurs minutes avant d'apparaître. On ne commite rien pendant la défense. Après votre tour, annulez les modifications de la défense : ++ctrl+z++ dans les fichiers, ou `git restore .` dans le terminal (votre travail étant déjà commité, vous ne perdez rien).

[:material-account-voice: La défense individuelle](projets/recit-defilant/index.md#defense){ .md-button } [:material-clipboard-text-outline: La grille d'évaluation](projets/recit-defilant/grille-evaluation.md#defense){ .md-button }



## :material-account-outline:  Atelier : corriger { #atelier }

Pendant les défenses, vous finalisez vos correctifs.

!!! danger "Un correctif = un commit = `Corrigé #N`"
    Un commit par issue, qui commence par `Corrigé #` et le numéro de l'issue. Sans ça, le commit n'apparaît pas dans l'issue : pour moi, le correctif n'existe pas.

[:material-wrench-outline: Les correctifs](projets/recit-defilant/qa-correctifs.md){ .md-button }

## Devoirs

<div class="class-content-link">
  <img src="assets/IA-interdite.png">
  <span>L'utilisation de l'IA pour coder le projet Récit défilant est <strong>strictement interdite</strong>. Désactivez Copilot dans votre projet.</span>
</div>

### D'ici le dim 13 déc, 23h59

- Les issues sont *corrigées*, ou *justifiées* dans un commentaire.
- Le devoir Teams *Récit défilant: QA-mes preuves: évalué 10% individuel* est remis ([voir les consignes](projets/recit-defilant/qa-correctifs.md#preuves)).

### Jeu 17 déc, cours 15.3

- *Remise finale* et présentations des projets devant la classe.
- Préparez-vous pour la [remise et la présentation finale](projets/recit-defilant/index.md#remise-finale).

[Voir le calendrier](projets/recit-defilant/index.md#calendrier)
