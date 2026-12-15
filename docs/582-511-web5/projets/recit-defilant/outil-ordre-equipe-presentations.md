# :material-shuffle-variant:  Ordre de passage *Présentations finales, jeu. 17 déc.*

<!-- MM : outil pour l'enseignante. Hors navigation. Les noms restent dans le navigateur (localStorage), rien n'est envoyé. Version des défenses : outil-ordre-defense.md. -->

<!-- 
Une équipe par ligne. Pour forcer une équipe à une place, ajoutez à la fin de sa ligne `@` et le numéro de passage (`@3`) ou l'heure (`@10:33`). *Réordonner* place les autres au hasard dans les cases libres. La liste est gardée dans ce navigateur.

```
Alice Tremblay, Bob Gagnon
Chloé Roy, David Côté @3
Émile Leblanc, Fanny Morin @11:42
```

-->

??? "Info UI"
    ***Le minuteur* enchaîne les phases tout seul:**

    - le récit (5 min),
    - le partage (défi, fierté, colabo) (2 min),
    - le parcours des détails (5 min),
    - les commentaires de la classe (30 s),
    - puis la transition (1 min 30).

    **L'interface:**

    - Au début de la transition, l'équipe est marquée *Fait* et la suivante devient *en cours*.
    - ++space++ démarre ou met en pause le dernier minuteur utilisé. 
    - *Pleine fenêtre* : le minuteur remplit toute la fenêtre du navigateur (++esc++ pour revenir). Pratique avec 2 fenêtres côte à côte : le minuteur à gauche, la liste à droite. Les deux fenêtres restent synchronisées.

    **Ajout des équipes:**

    Une équipe par ligne. Pour forcer une équipe à une place, ajoutez à la fin de sa ligne `@` et le numéro de passage (`@3`) ou l'heure (`@10:33`). *Réordonner* place les autres au hasard dans les cases libres. La liste est gardée dans ce navigateur.

    ```
    Alice Tremblay, Bob Gagnon
    Chloé Roy, David Côté @3
    Émile Leblanc, Fanny Morin @11:42
    ```




<div class="ordre" data-ordre="am" data-debut="09:50" data-pause="6">
  <h2 style="padding-top: 0;">Groupe du matin</h2>
  <div class="chrono" data-chrono>
    <p class="total__equipe">[Total : 12 min]</p>
    <p class="chrono__equipe">En cours : <b data-c-equipe>–</b></p>
    <p class="chrono__suivante" data-c-suivante></p>
    <p class="chrono__phase" data-c-phase>Prêt</p>
    <p class="chrono__temps" data-c-temps>5:00</p>
    <div class="chrono__barre" data-c-barre></div>
    <div class="chrono__boutons">
      <button type="button" class="is-principal" data-c="go">Démarrer</button>
      <button type="button" data-c="next">Phase suivante</button>
      <button type="button" data-c="reset">Recommencer</button>
      <button type="button" data-c="plein">Pleine fenêtre</button>
      <label><input type="checkbox" data-c="son"> Son</label>
    </div>
  </div>
  <details data-details>
    <summary>La liste et les réglages</summary>
    <div class="ordre__reglages">
      <label>Début <input type="time" data-r="debut"></label>
      <label>Mise en place <input type="number" min="0" data-r="accueil" value="15"> min</label>
      <label>Par équipe <input type="number" min="1" data-r="duree" value="12"> min</label>
      <label>Entre deux <input type="number" min="0" data-r="entre" value="2"> min</label>
      <label>Pause après l'équipe <input type="number" min="0" data-r="pauseApres"></label>
      <label>Pause <input type="number" min="0" data-r="pause" value="15"> min</label>
    </div>
    <textarea rows="12" data-liste placeholder="Une équipe par ligne"></textarea>
    <div class="ordre__boutons">
      <button type="button" class="md-button md-button--primary" data-action="melanger">Réordonner</button>
      <button type="button" class="md-button" data-action="copier">Copier pour Excel</button>
      <span class="ordre__message" data-message></span>
    </div>
  </details>
  <div data-resultat></div>
</div>

<div class="ordre" data-ordre="pm" data-debut="14:25" data-pause="0">
  <h2 style="padding-top: 0;">Groupe de l'après-midi</h2>
  <div class="chrono" data-chrono>
    <p class="chrono__equipe">En cours : <b data-c-equipe>–</b></p>
    <p class="chrono__suivante" data-c-suivante></p>
    <p class="chrono__phase" data-c-phase>Prêt</p>
    <p class="chrono__temps" data-c-temps>5:00</p>
    <div class="chrono__barre" data-c-barre></div>
    <div class="chrono__boutons">
      <button type="button" class="is-principal" data-c="go">Démarrer</button>
      <button type="button" data-c="next">Phase suivante</button>
      <button type="button" data-c="reset">Recommencer</button>
      <button type="button" data-c="plein">Pleine fenêtre</button>
      <label><input type="checkbox" data-c="son"> Son</label>
    </div>
  </div>
  <details data-details>
    <summary>La liste et les réglages</summary>
    <div class="ordre__reglages">
      <label>Début <input type="time" data-r="debut"></label>
      <label>Mise en place <input type="number" min="0" data-r="accueil" value="15"> min</label>
      <label>Par équipe <input type="number" min="1" data-r="duree" value="12"> min</label>
      <label>Entre deux <input type="number" min="0" data-r="entre" value="2"> min</label>
      <label>Pause après l'équipe <input type="number" min="0" data-r="pauseApres"></label>
      <label>Pause <input type="number" min="0" data-r="pause" value="15"> min</label>
    </div>
    <textarea rows="7" data-liste placeholder="Une équipe par ligne"></textarea>
    <div class="ordre__boutons">
      <button type="button" class="md-button md-button--primary" data-action="melanger">Réordonner</button>
      <button type="button" class="md-button" data-action="copier">Copier pour Excel</button>
      <span class="ordre__message" data-message></span>
    </div>
  </details>
  <div data-resultat></div>
</div>

<style>
.md-typeset .ordre {
  margin: 2rem 0;
  padding: 1rem 1.2rem;
  border: 0.05rem solid var(--md-default-fg-color--lighter);
  border-top: 0.25rem solid var(--md-primary-fg-color);
  border-radius: 0.2rem;
}
.md-typeset .ordre h2 {
  margin-top: 0;
}
.md-typeset .ordre__reglages {
  display: flex;
  flex-wrap: wrap;
  gap: 0.4rem 1.2rem;
  margin-bottom: 0.8rem;
  font-size: 0.7rem;
}
.md-typeset .ordre__reglages input {
  width: 4.2em;
  padding: 0.1rem 0.3rem;
  border: 0.05rem solid var(--md-default-fg-color--lighter);
  border-radius: 0.1rem;
  background: var(--md-default-bg-color);
  color: var(--md-default-fg-color);
}
.md-typeset .ordre__reglages input[type="time"] {
  width: 6.5em;
}
.md-typeset .ordre textarea {
  width: 100%;
  padding: 0.5rem;
  font-family: var(--md-code-font-family);
  font-size: 0.7rem;
  border: 0.05rem solid var(--md-default-fg-color--lighter);
  border-radius: 0.1rem;
  background: var(--md-code-bg-color);
  color: var(--md-default-fg-color);
}
.md-typeset .ordre__boutons {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.6rem;
  margin: 0.6rem 0;
}
.md-typeset .ordre__message {
  font-size: 0.7rem;
}
.md-typeset .ordre__message.is-erreur {
  color: var(--md-primary-fg-color);
  font-weight: 700;
}
.md-typeset .ordre table {
  width: 100%;
}
.md-typeset .ordre tr.is-bloc td {
  font-weight: 700;
  background: var(--md-code-bg-color);
}
.md-typeset .ordre .ordre__fixe {
  margin-left: 0.4rem;
  font-size: 0.6rem;
  font-weight: 700;
  text-transform: uppercase;
  color: var(--md-primary-fg-color);
}
.md-typeset .ordre td.ordre__actions {
  white-space: nowrap;
  text-align: right;
}
.md-typeset .ordre__actions button {
  margin-left: 0.2rem;
  padding: 0.05rem 0.4rem;
  font-size: 0.6rem;
  border: 0.05rem solid var(--md-default-fg-color--lighter);
  border-radius: 0.1rem;
  background: var(--md-default-bg-color);
  color: var(--md-default-fg-color);
  cursor: pointer;
}
.md-typeset .ordre__actions button:hover {
  border-color: var(--md-primary-fg-color);
}
.md-typeset .ordre tr.is-fait td {
  opacity: 0.45;
  text-decoration: line-through;
}
.md-typeset .ordre tr.is-fait td.ordre__actions {
  text-decoration: none;
}
.md-typeset .ordre tr.is-encours td {
  background: color-mix(in srgb, var(--md-primary-fg-color) 26%, transparent);
  font-weight: 700;
}
.md-typeset .ordre tr.is-pont td {
  background: color-mix(in srgb, var(--md-primary-fg-color) 14%, transparent);
}
.md-typeset .ordre tr.is-pont2 td {
  background: color-mix(in srgb, var(--md-primary-fg-color) 6%, transparent);
}
.md-typeset .ordre tr.is-absent td {
  opacity: 0.45;
}
.md-typeset .ordre .ordre__etat {
  margin-left: 0.4rem;
  font-size: 0.6rem;
  font-weight: 700;
  text-transform: uppercase;
}
/* le minuteur des présentations */
.md-typeset .chrono {
  margin: 0 0 1rem; padding: 1rem 1.2rem; border-radius: 0.4rem;
  background: #0d1a3a; color: #ffffff; text-align: center;
}
.md-typeset .total__equipe { margin: 0; font-size: 0.75rem; color: #8fa0c8; }
.md-typeset .chrono__equipe { margin: 0; font-size: 0.75rem; color: #c9d4ee; }
.md-typeset .chrono__equipe b { color: #ffffff; font-size: 1rem; }
.md-typeset .chrono__suivante { margin: 0.2rem 0 0; font-size: 0.65rem; color: #8fa0c8; }
.md-typeset .chrono__phase { margin: 0.8rem 0 0; font-size: 0.85rem; font-weight: 700; letter-spacing: 0.06em; text-transform: uppercase; color: #ffd9a0; }
.md-typeset .chrono__temps { margin: 0; font-size: 4.5rem; font-weight: 700; line-height: 1.1; font-variant-numeric: tabular-nums; transition: color 0.3s; }
.md-typeset .chrono.is-bientot .chrono__temps { color: #f3b27a; }
.md-typeset .chrono.is-fini .chrono__temps { color: #ff2b47; }
.md-typeset .chrono__barre { display: flex; gap: 4px; margin: 0.6rem auto 0.9rem; max-width: 34rem; }
.md-typeset .chrono__barre span { position: relative; height: 0.5rem; border-radius: 0.25rem; background: rgba(255,255,255,0.15); overflow: hidden; }
.md-typeset .chrono__barre span i { position: absolute; inset: 0; width: 0; background: var(--c); }
.md-typeset .chrono__boutons { display: flex; flex-wrap: wrap; gap: 0.4rem; justify-content: center; align-items: center; font-size: 0.7rem; }
.md-typeset .chrono__boutons button { padding: 0.35rem 0.8rem; border: 1px solid rgba(255,255,255,0.35); border-radius: 0.2rem; background: transparent; color: #ffffff; cursor: pointer; }
.md-typeset .chrono__boutons button.is-principal { background: #ff2b47; border-color: #ff2b47; font-weight: 700; }
.md-typeset .chrono__boutons label { color: #c9d4ee; }
.chrono.is-plein {
  position: fixed; inset: 0; z-index: 1000; margin: 0; border-radius: 0;
  display: flex; flex-direction: column; justify-content: center; padding: 3vh 3vw;
}
.md-typeset .chrono__equipe b{line-height: 1;}
.chrono.is-plein .chrono__temps { font-size: min(34vw, 42vh); line-height: 1; }
.chrono.is-plein .chrono__equipe { font-size: min(3.5vw, 3vh); }
.chrono.is-plein .chrono__equipe b { font-size: min(7vw, 6vh); display: block; }
.chrono.is-plein .chrono__suivante { font-size: min(2.8vw, 2.4vh); }
.chrono.is-plein .chrono__phase { font-size: min(4.5vw, 4vh); }
.chrono.is-plein .chrono__barre { width: 90%; max-width: none; }
.chrono.is-plein .chrono__barre span { height: 1.6vh; }
.chrono.is-plein .chrono__boutons { font-size: min(2vw, 1.8vh); }
.md-typeset .ordre details { margin: 0 0 0.8rem; }
</style>


<script>
(function () {
  const DUREE_COURS = 215; // 3 h 35
  const PHASES = [
    { nom: "Raconter le récit", s: 300, c: "#4f7fd1" },
    { nom: "Le partage (défi, fierté, collabo)", s: 120, c: "#dc7a3e" },
    { nom: "Le parcours des détails (dataviz, extension GSAP, mobile...)", s: 300, c: "#ff2b47" },
    { nom: "Commentaires de la classe", s: 30, c: "#ffd27a" },
    { nom: "Transition : l'équipe suivante s'installe", s: 90, c: "#8fa0c8" }
  ];
  let actif = null; // le minuteur qui répond à la barre d'espace

  function enMinutes(hhmm) { const p = String(hhmm).split(":"); return parseInt(p[0], 10) * 60 + parseInt(p[1], 10); }
  function enHeure(min) { const h = Math.floor(min / 60) % 24, m = min % 60; return String(h).padStart(2, "0") + ":" + String(m).padStart(2, "0"); }
  function echapper(t) { return String(t).replace(/[&<>"]/g, function (c) { return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c]; }); }
  function mmss(s) { const n = Math.max(0, s); return Math.floor(n / 60) + ":" + String(n % 60).padStart(2, "0"); }
  function bip() {
    try {
      const ctx = new (window.AudioContext || window.webkitAudioContext)();
      const o = ctx.createOscillator(), g = ctx.createGain();
      o.frequency.value = 880; g.gain.value = 0.15; o.connect(g); g.connect(ctx.destination);
      o.start(); o.stop(ctx.currentTime + 0.35);
    } catch (e) { /* pas de son */ }
  }
  // "Alice, Bob @3" ou "Alice, Bob @10:33"
  function lireListe(texte) {
    return texte.split("\n").map(function (l) { return l.trim(); }).filter(Boolean).map(function (l) {
      const m = l.match(/^(.*?)\s*@\s*(\d{1,2}:\d{2}|\d+)\s*$/);
      return m ? { nom: m[1].trim(), fixe: m[2], statut: "" } : { nom: l, fixe: null, statut: "" };
    });
  }
  function horaire(r, n) {
    const lignes = [];
    let t = enMinutes(r.debut);
    lignes.push({ type: "bloc", nom: "Mise en place et consignes", debut: t, fin: t + r.accueil });
    t += r.accueil;
    for (let i = 1; i <= n; i++) {
      lignes.push({ type: "equipe", place: i, debut: t, fin: t + r.duree });
      t += r.duree;
      if (r.pauseApres > 0 && i === r.pauseApres && i < n) {
        lignes.push({ type: "bloc", nom: "Pause", debut: t, fin: t + r.pause });
        t += r.pause;
      } else if (i < n) {
        t += r.entre;
      }
    }
    const finCours = enMinutes(r.debut) + DUREE_COURS;
    lignes.push({ type: "bloc", nom: "Marge et fin du cours (" + (finCours - t) + " min)", debut: t, fin: finCours });
    return lignes;
  }

  function init() {
    document.querySelectorAll(".ordre").forEach(function (bloc) {
      if (bloc.dataset.pret) return;
      bloc.dataset.pret = "1";
      const cle = "w5-ordre-passage-" + bloc.dataset.ordre;
      const champ = bloc.querySelector("[data-liste]");
      const sortie = bloc.querySelector("[data-resultat]");
      const message = bloc.querySelector("[data-message]");
      const details = bloc.querySelector("[data-details]");
      const inputs = {};
      bloc.querySelectorAll("[data-r]").forEach(function (el) { inputs[el.dataset.r] = el; });
      inputs.debut.value = bloc.dataset.debut;
      inputs.pauseApres.value = bloc.dataset.pause;
      let ordre = []; // [{nom, fixe, statut}], statut : "" | "fait" | "absent"

      function reglages() {
        return {
          debut: inputs.debut.value || bloc.dataset.debut,
          accueil: +inputs.accueil.value || 0,
          duree: +inputs.duree.value || 12,
          entre: +inputs.entre.value || 0,
          pauseApres: +inputs.pauseApres.value || 0,
          pause: +inputs.pause.value || 0
        };
      }
      function dire(texte, erreur) { message.textContent = texte; message.classList.toggle("is-erreur", !!erreur); }
      function sauver() {
        try { localStorage.setItem(cle, JSON.stringify({ texte: champ.value, ordre: ordre, reglages: reglages() })); } catch (e) { /* stockage indisponible */ }
      }
      function presents() { return ordre.filter(function (e) { return e.statut !== "absent"; }); }
      function enCours() { const l = presents(); const i = l.findIndex(function (e) { return e.statut !== "fait"; }); return { liste: l, i: i }; }

      function afficher() {
        majChronoEquipe();
        if (!ordre.length) { sortie.innerHTML = ""; return; }
        const c = enCours(), liste = c.liste, iCours = c.i;
        const lignes = horaire(reglages(), liste.length);
        let html = "<table><thead><tr><th>#</th><th>Équipe</th><th>Début</th><th>Fin</th><th></th></tr></thead><tbody>";
        lignes.forEach(function (l) {
          if (l.type === "bloc") {
            html += '<tr class="is-bloc"><td colspan="2">' + echapper(l.nom) + "</td><td>" + enHeure(l.debut) + "</td><td>" + enHeure(l.fin) + "</td><td></td></tr>";
            return;
          }
          const i = l.place - 1, e = liste[i], idx = ordre.indexOf(e);
          let cls = "", etat = "";
          if (e.statut === "fait") cls = "is-fait";
          else if (i === iCours) { cls = "is-encours"; etat = "en cours"; }
          else if (i === iCours + 1) { cls = "is-pont"; etat = "transition au prochain"; }
          else if (i === iCours + 2) { cls = "is-pont2"; etat = "va se préparer"; }
          html += '<tr class="' + cls + '"><td>' + l.place + "</td><td>" + echapper(e.nom)
            + (e.fixe ? '<span class="ordre__fixe">fixe</span>' : "")
            + (etat ? '<span class="ordre__etat">' + etat + "</span>" : "")
            + "</td><td>" + enHeure(l.debut) + "</td><td>" + enHeure(l.fin) + '</td><td class="ordre__actions">'
            + '<button type="button" data-i="' + idx + '" data-a="fait">' + (e.statut === "fait" ? "Annuler" : "Fait") + "</button>"
            + (e.statut === "fait" ? "" : '<button type="button" data-i="' + idx + '" data-a="fin">À la fin</button><button type="button" data-i="' + idx + '" data-a="absent">Absent</button>')
            + "</td></tr>";
        });
        ordre.forEach(function (e, idx) {
          if (e.statut !== "absent") return;
          html += '<tr class="is-absent"><td>×</td><td>' + echapper(e.nom) + '<span class="ordre__etat">absent</span></td><td></td><td></td><td class="ordre__actions"><button type="button" data-i="' + idx + '" data-a="absent">Présent</button></td></tr>';
        });
        sortie.innerHTML = html + "</tbody></table>";
      }
      function agir(i, a) {
        const e = ordre[i];
        if (!e) return;
        if (a === "fait") e.statut = e.statut === "fait" ? "" : "fait";
        if (a === "absent") e.statut = e.statut === "absent" ? "" : "absent";
        if (a === "fin") { ordre.splice(i, 1); e.fixe = null; ordre.push(e); dire("« " + e.nom + " » passe à la fin de la liste."); }
        afficher(); sauver();
      }
      sortie.addEventListener("click", function (ev) { const b = ev.target.closest("button[data-a]"); if (b) agir(+b.dataset.i, b.dataset.a); });

      function melanger() {
        const equipes = lireListe(champ.value);
        if (!equipes.length) { dire("La liste est vide.", true); return; }
        if (ordre.some(function (e) { return e.statut; }) && !window.confirm("Des équipes sont déjà marquées (fait ou absent). Tout réordonner?")) return;
        const n = equipes.length;
        const lignes = horaire(reglages(), n).filter(function (l) { return l.type === "equipe"; });
        const places = new Array(n).fill(null), libres = [];
        for (const e of equipes) {
          if (!e.fixe) { libres.push(e); continue; }
          let p;
          if (e.fixe.indexOf(":") > -1) {
            const t = enMinutes(e.fixe); let best = 0;
            lignes.forEach(function (l, i) { if (Math.abs(l.debut - t) < Math.abs(lignes[best].debut - t)) best = i; });
            p = best;
          } else p = parseInt(e.fixe, 10) - 1;
          if (p < 0 || p >= n) { dire("Place impossible pour « " + e.nom + " » : il y a " + n + " places.", true); return; }
          if (places[p]) { dire("Deux équipes forcées à la place " + (p + 1) + " : « " + places[p].nom + " » et « " + e.nom + " ».", true); return; }
          places[p] = e;
        }
        for (let i = libres.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [libres[i], libres[j]] = [libres[j], libres[i]]; }
        let k = 0;
        for (let i = 0; i < n; i++) if (!places[i]) places[i] = libres[k++];
        ordre = places;
        afficher(); sauver();
        dire(n + " équipes placées, dont " + equipes.filter(function (e) { return e.fixe; }).length + " fixes.");
      }
      function copier() {
        if (!ordre.length) { dire("Réordonnez d'abord.", true); return; }
        const liste = presents(), lignes = horaire(reglages(), liste.length);
        const tsv = ["#\tÉquipe\tDébut\tFin"].concat(lignes.map(function (l) {
          if (l.type === "bloc") return "\t" + l.nom + "\t" + enHeure(l.debut) + "\t" + enHeure(l.fin);
          return l.place + "\t" + liste[l.place - 1].nom + "\t" + enHeure(l.debut) + "\t" + enHeure(l.fin);
        })).join("\n");
        navigator.clipboard.writeText(tsv).then(function () { dire("Copié : collez dans Excel."); }, function () { dire("La copie a échoué.", true); });
      }

      // --- le minuteur ---
      const ch = bloc.querySelector("[data-chrono]");
      const elTemps = ch.querySelector("[data-c-temps]"), elPhase = ch.querySelector("[data-c-phase]");
      const elEquipe = ch.querySelector("[data-c-equipe]"), elSuiv = ch.querySelector("[data-c-suivante]");
      const btnGo = ch.querySelector('[data-c="go"]'), son = ch.querySelector('[data-c="son"]');
      const barre = ch.querySelector("[data-c-barre]");
      PHASES.forEach(function (p) { const s = document.createElement("span"); s.style.flex = p.s; s.title = p.nom; s.innerHTML = '<i style="--c:' + p.c + '"></i>'; barre.appendChild(s); });
      const chrono = { phase: 0, reste: PHASES[0].s, id: null, demarre: false };

      function majChronoEquipe() {
        const c = enCours();
        const e = c.i > -1 ? c.liste[c.i] : null, s = c.i > -1 ? c.liste[c.i + 1] : null;
        elEquipe.textContent = e ? e.nom : (ordre.length ? "Toutes les équipes sont passées" : "–");
        elSuiv.textContent = s ? "Ensuite : " + s.nom : "";
      }
      function majChrono() {
        const p = PHASES[chrono.phase];
        elPhase.textContent = chrono.demarre ? p.nom : "Prêt : " + p.nom;
        elTemps.textContent = mmss(chrono.reste);
        ch.classList.toggle("is-bientot", chrono.reste <= 30 && chrono.reste > 0 && chrono.phase < 3);
        ch.classList.toggle("is-fini", chrono.reste <= 0);
        barre.querySelectorAll("i").forEach(function (el, k) {
          el.style.width = k < chrono.phase ? "100%" : k > chrono.phase ? "0" : (100 * (1 - chrono.reste / p.s)) + "%";
        });
        btnGo.textContent = chrono.id ? "Pause" : "Démarrer";
      }
      function arreter() { clearInterval(chrono.id); chrono.id = null; majChrono(); }
      function allerA(ph) {
        chrono.phase = ph; chrono.reste = PHASES[ph].s;
        // au début de la transition, l'équipe qui vient de présenter est faite
        if (ph === 4) {
          const c = enCours();
          if (c.i > -1) { c.liste[c.i].statut = "fait"; afficher(); sauver(); }
        }
        majChrono();
      }
      function tic() {
        chrono.reste--;
        if (chrono.reste <= 0) {
          if (son.checked) bip();
          if (chrono.phase < PHASES.length - 1) allerA(chrono.phase + 1);
          else { chrono.reste = 0; arreter(); allerA(0); chrono.demarre = false; majChrono(); return; }
        }
        majChrono();
      }
      function goPause() {
        actif = ch;
        if (chrono.id) { arreter(); return; }
        chrono.demarre = true;
        chrono.id = setInterval(tic, 1000);
        majChrono();
      }
      btnGo.addEventListener("click", goPause);
      ch.querySelector('[data-c="next"]').addEventListener("click", function () {
        actif = ch; chrono.demarre = true;
        if (chrono.phase < PHASES.length - 1) allerA(chrono.phase + 1);
        else { allerA(0); }
      });
      ch.querySelector('[data-c="reset"]').addEventListener("click", function () { actif = ch; arreter(); chrono.demarre = false; allerA(0); });
      ch.querySelector('[data-c="plein"]').addEventListener("click", function () {
        actif = ch;
        pleineFenetre(!ch.classList.contains("is-plein"));
      });
      function pleineFenetre(oui) {
        ch.classList.toggle("is-plein", oui);
        document.documentElement.style.overflow = oui ? "hidden" : "";
        ch.querySelector('[data-c="plein"]').textContent = oui ? "Réduire (Échap)" : "Pleine fenêtre";
      }
      ch._pleine = pleineFenetre;
      ch.addEventListener("pointerdown", function () { actif = ch; });
      ch._goPause = goPause;

      bloc.querySelector('[data-action="melanger"]').addEventListener("click", melanger);
      bloc.querySelector('[data-action="copier"]').addEventListener("click", copier);
      Object.values(inputs).forEach(function (el) { el.addEventListener("input", function () { afficher(); sauver(); }); });
      champ.addEventListener("input", sauver);

      try {
        const sauve = JSON.parse(localStorage.getItem(cle) || "null");
        if (sauve) {
          champ.value = sauve.texte || "";
          ordre = (sauve.ordre || []).map(function (e) { e.statut = e.statut || ""; return e; });
          if (sauve.reglages) Object.keys(sauve.reglages).forEach(function (k) { if (inputs[k]) inputs[k].value = sauve.reglages[k]; });
          if (ordre.length) dire("Dernier ordre retrouvé.");
        }
      } catch (e) { /* rien de sauvé */ }
      // une autre fenêtre a changé la liste (Fait, À la fin, Absent, transition) : on suit
      window.addEventListener("storage", function (ev) {
        if (ev.key !== cle || !ev.newValue) return;
        try {
          const d = JSON.parse(ev.newValue);
          champ.value = d.texte || "";
          ordre = (d.ordre || []).map(function (e) { e.statut = e.statut || ""; return e; });
          if (d.reglages) Object.keys(d.reglages).forEach(function (k) { if (inputs[k]) inputs[k].value = d.reglages[k]; });
          afficher();
        } catch (e) { /* ignorer */ }
      });
      if (!ordre.length) details.open = true;
      afficher(); majChrono();
    });
  }
  document.addEventListener("keydown", function (e) {
    if (e.key === "Escape") { document.querySelectorAll(".chrono.is-plein").forEach(function (c) { c._pleine(false); }); return; }
    if (e.key !== " " || !actif || e.target.matches("input, textarea, button, select")) return;
    e.preventDefault(); actif._goPause();
  });
  if (window.document$) window.document$.subscribe(init);
  else document.addEventListener("DOMContentLoaded", init);
})();
</script>
