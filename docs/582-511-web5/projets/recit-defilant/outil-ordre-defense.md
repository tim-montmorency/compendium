# :material-shuffle-variant:  Ordre de passage *Défenses individuelles, ven. 11 déc.*

<!-- MM : outil pour l'enseignante. Hors navigation. Les noms restent dans le navigateur (localStorage), rien n'est envoyé. Version des présentations finales : outil-ordre-equipe-presentations.md. -->

Un étudiant par ligne. Pour forcer un étudiant à une place, ajoutez à la fin de sa ligne `@` et le numéro de passage (`@3`) ou l'heure (`@10:30`). *Réordonner* place les autres au hasard dans les cases libres. La liste est gardée dans ce navigateur.

```
Alice Tremblay
Bob Gagnon @3
Chloé Roy @11:20
```

Pendant les défenses : *Fait* barre la ligne, *À la fin* envoie un étudiant pas prêt au bout de la liste, *Absent* le retire de l'horaire. Les heures suivantes se recalculent. Trois lignes sont surlignées, du plus foncé au plus pâle : *en cours*, *transition au prochain* et *va se préparer*. Les deux suivants peuvent donc s'installer à leur poste à l'avance.

<div class="ordre" data-ordre="am" data-debut="09:50">
  <h2>Groupe du matin</h2>
  <div class="ordre__reglages">
    <label>Début <input type="time" data-r="debut"></label>
    <label>Accueil <input type="number" min="0" data-r="accueil" value="15"> min</label>
    <label>Par étudiant <input type="number" min="1" data-r="duree" value="10"> min</label>
    <label>Pause après l'étudiant <input type="number" min="0" data-r="pauseApres" value="0"></label>
    <label>Pause <input type="number" min="0" data-r="pause" value="10"> min</label>
  </div>
  <textarea rows="18" data-liste placeholder="Un étudiant par ligne"></textarea>
  <div class="ordre__boutons">
    <button type="button" class="md-button md-button--primary" data-action="melanger">Réordonner</button>
    <button type="button" class="md-button" data-action="copier">Copier pour Excel</button>
    <span class="ordre__message" data-message></span>
  </div>
  <div data-resultat></div>
</div>

<div class="ordre" data-ordre="pm" data-debut="14:25">
  <h2>Groupe de l'après-midi</h2>
  <div class="ordre__reglages">
    <label>Début <input type="time" data-r="debut"></label>
    <label>Accueil <input type="number" min="0" data-r="accueil" value="15"> min</label>
    <label>Par étudiant <input type="number" min="1" data-r="duree" value="10"> min</label>
    <label>Pause après l'étudiant <input type="number" min="0" data-r="pauseApres" value="0"></label>
    <label>Pause <input type="number" min="0" data-r="pause" value="10"> min</label>
  </div>
  <textarea rows="18" data-liste placeholder="Un étudiant par ligne"></textarea>
  <div class="ordre__boutons">
    <button type="button" class="md-button md-button--primary" data-action="melanger">Réordonner</button>
    <button type="button" class="md-button" data-action="copier">Copier pour Excel</button>
    <span class="ordre__message" data-message></span>
  </div>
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
</style>

<script>
(function () {
  const DUREE_COURS = 215; // 3 h 35

  function enMinutes(hhmm) {
    const p = String(hhmm).split(":");
    return parseInt(p[0], 10) * 60 + parseInt(p[1], 10);
  }
  function enHeure(min) {
    const h = Math.floor(min / 60) % 24;
    const m = min % 60;
    return String(h).padStart(2, "0") + ":" + String(m).padStart(2, "0");
  }
  function echapper(t) {
    return String(t).replace(/[&<>"]/g, function (c) {
      return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c];
    });
  }
  // "Alice Tremblay" ou "Alice Tremblay @3" ou "Alice Tremblay @10:30"
  function lireListe(texte) {
    return texte.split("\n").map(function (l) { return l.trim(); })
      .filter(Boolean)
      .map(function (l) {
        const m = l.match(/^(.*?)\s*@\s*(\d{1,2}:\d{2}|\d+)\s*$/);
        if (!m) return { nom: l, fixe: null, statut: "" };
        return { nom: m[1].trim(), fixe: m[2], statut: "" };
      });
  }
  // Les heures de passage pour n étudiants présents
  function horaire(r, n) {
    const lignes = [];
    let t = enMinutes(r.debut);
    lignes.push({ type: "bloc", nom: "Préparation des postes et pige de l'ordre", debut: t, fin: t + r.accueil });
    t += r.accueil;
    for (let i = 1; i <= n; i++) {
      lignes.push({ type: "etudiant", place: i, debut: t, fin: t + r.duree });
      t += r.duree;
      if (r.pauseApres > 0 && i === r.pauseApres && i < n) {
        lignes.push({ type: "bloc", nom: "Pause", debut: t, fin: t + r.pause });
        t += r.pause;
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
      const cle = "w5-ordre-defense-" + bloc.dataset.ordre;
      const champ = bloc.querySelector("[data-liste]");
      const sortie = bloc.querySelector("[data-resultat]");
      const message = bloc.querySelector("[data-message]");
      const inputs = {};
      bloc.querySelectorAll("[data-r]").forEach(function (el) { inputs[el.dataset.r] = el; });
      inputs.debut.value = bloc.dataset.debut;

      let ordre = []; // [{nom, fixe, statut}], statut : "" | "fait" | "absent"

      function reglages() {
        return {
          debut: inputs.debut.value || bloc.dataset.debut,
          accueil: +inputs.accueil.value || 0,
          duree: +inputs.duree.value || 10,
          pauseApres: +inputs.pauseApres.value || 0,
          pause: +inputs.pause.value || 0
        };
      }
      function dire(texte, erreur) {
        message.textContent = texte;
        message.classList.toggle("is-erreur", !!erreur);
      }
      function sauver() {
        try {
          localStorage.setItem(cle, JSON.stringify({ texte: champ.value, ordre: ordre, reglages: reglages() }));
        } catch (e) { /* stockage indisponible : on continue */ }
      }
      function presents() {
        return ordre.filter(function (e) { return e.statut !== "absent"; });
      }

      function afficher() {
        if (!ordre.length) { sortie.innerHTML = ""; return; }
        const liste = presents();
        const lignes = horaire(reglages(), liste.length);
        const iCours = liste.findIndex(function (e) { return e.statut !== "fait"; });
        let html = "<table><thead><tr><th>#</th><th>Étudiant</th><th>Début</th><th>Fin</th><th></th></tr></thead><tbody>";
        lignes.forEach(function (l) {
          if (l.type === "bloc") {
            html += '<tr class="is-bloc"><td colspan="2">' + echapper(l.nom) + "</td><td>" + enHeure(l.debut) + "</td><td>" + enHeure(l.fin) + "</td><td></td></tr>";
            return;
          }
          const i = l.place - 1;
          const e = liste[i];
          const idx = ordre.indexOf(e);
          let cls = "", etat = "";
          if (e.statut === "fait") { cls = "is-fait"; }
          else if (i === iCours) { cls = "is-encours"; etat = "en cours"; }
          else if (i === iCours + 1) { cls = "is-pont"; etat = "transition au prochain"; }
          else if (i === iCours + 2) { cls = "is-pont2"; etat = "va se préparer"; }
          html += '<tr class="' + cls + '"><td>' + l.place + "</td><td>" + echapper(e.nom)
            + (e.fixe ? '<span class="ordre__fixe">fixe</span>' : "")
            + (etat ? '<span class="ordre__etat">' + etat + "</span>" : "")
            + "</td><td>" + enHeure(l.debut) + "</td><td>" + enHeure(l.fin) + '</td><td class="ordre__actions">'
            + '<button type="button" data-i="' + idx + '" data-a="fait" title="Défense terminée">' + (e.statut === "fait" ? "Annuler" : "Fait") + "</button>"
            + (e.statut === "fait" ? "" : '<button type="button" data-i="' + idx + '" data-a="fin" title="Pas prêt : passe à la fin de la liste">À la fin</button>'
            + '<button type="button" data-i="' + idx + '" data-a="absent" title="Absent : retiré de l\'horaire">Absent</button>')
            + "</td></tr>";
        });
        ordre.forEach(function (e, idx) {
          if (e.statut !== "absent") return;
          html += '<tr class="is-absent"><td>×</td><td>' + echapper(e.nom) + '<span class="ordre__etat">absent</span></td><td></td><td></td><td class="ordre__actions">'
            + '<button type="button" data-i="' + idx + '" data-a="absent">Présent</button></td></tr>';
        });
        sortie.innerHTML = html + "</tbody></table>";
      }

      function agir(i, a) {
        const e = ordre[i];
        if (!e) return;
        if (a === "fait") e.statut = e.statut === "fait" ? "" : "fait";
        if (a === "absent") e.statut = e.statut === "absent" ? "" : "absent";
        if (a === "fin") {
          ordre.splice(i, 1);
          e.fixe = null;
          ordre.push(e);
          dire("« " + e.nom + " » passe à la fin de la liste.");
        }
        afficher();
        sauver();
      }
      sortie.addEventListener("click", function (ev) {
        const b = ev.target.closest("button[data-a]");
        if (b) agir(+b.dataset.i, b.dataset.a);
      });

      function melanger() {
        const gens = lireListe(champ.value);
        if (!gens.length) { dire("La liste est vide.", true); return; }
        if (ordre.some(function (e) { return e.statut; }) &&
            !window.confirm("Des défenses sont déjà marquées (fait ou absent). Tout réordonner?")) return;
        const n = gens.length;
        const lignes = horaire(reglages(), n).filter(function (l) { return l.type === "etudiant"; });
        const places = new Array(n).fill(null);
        const libres = [];
        for (const e of gens) {
          if (!e.fixe) { libres.push(e); continue; }
          let p;
          if (e.fixe.indexOf(":") > -1) {
            const t = enMinutes(e.fixe);
            let best = 0;
            lignes.forEach(function (l, i) {
              if (Math.abs(l.debut - t) < Math.abs(lignes[best].debut - t)) best = i;
            });
            p = best;
          } else {
            p = parseInt(e.fixe, 10) - 1;
          }
          if (p < 0 || p >= n) { dire("Place impossible pour « " + e.nom + " » : il y a " + n + " places.", true); return; }
          if (places[p]) { dire("Deux étudiants forcés à la place " + (p + 1) + " : « " + places[p].nom + " » et « " + e.nom + " ».", true); return; }
          places[p] = e;
        }
        for (let i = libres.length - 1; i > 0; i--) {
          const j = Math.floor(Math.random() * (i + 1));
          [libres[i], libres[j]] = [libres[j], libres[i]];
        }
        let k = 0;
        for (let i = 0; i < n; i++) if (!places[i]) places[i] = libres[k++];
        ordre = places;
        afficher();
        sauver();
        dire(n + " étudiants placés, dont " + gens.filter(function (e) { return e.fixe; }).length + " fixes.");
      }

      function copier() {
        if (!ordre.length) { dire("Réordonnez d'abord.", true); return; }
        const liste = presents();
        const lignes = horaire(reglages(), liste.length);
        const tsv = ["#\tÉtudiant\tDébut\tFin"].concat(lignes.map(function (l) {
          if (l.type === "bloc") return "\t" + l.nom + "\t" + enHeure(l.debut) + "\t" + enHeure(l.fin);
          return l.place + "\t" + liste[l.place - 1].nom + "\t" + enHeure(l.debut) + "\t" + enHeure(l.fin);
        })).join("\n");
        navigator.clipboard.writeText(tsv).then(
          function () { dire("Copié : collez dans Excel."); },
          function () { dire("La copie a échoué.", true); }
        );
      }

      bloc.querySelector('[data-action="melanger"]').addEventListener("click", melanger);
      bloc.querySelector('[data-action="copier"]').addEventListener("click", copier);
      Object.values(inputs).forEach(function (el) {
        el.addEventListener("input", function () { afficher(); sauver(); });
      });
      champ.addEventListener("input", sauver);

      try {
        const sauve = JSON.parse(localStorage.getItem(cle) || "null");
        if (sauve) {
          champ.value = sauve.texte || "";
          ordre = sauve.ordre || [];
          if (sauve.reglages) {
            Object.keys(sauve.reglages).forEach(function (k) {
              if (inputs[k]) inputs[k].value = sauve.reglages[k];
            });
          }
          afficher();
          if (ordre.length) dire("Dernier ordre retrouvé.");
        }
      } catch (e) { /* rien de sauvé */ }
    });
  }

  if (window.document$) {
    window.document$.subscribe(init);
  } else {
    document.addEventListener("DOMContentLoaded", init);
  }
})();
</script>
