import '../styles/additives.css';

// E-numbers worth a flag, each note naming its source. Everything else is listed
// without a verdict: no flag does not mean safe.
type Flag = { level: 'EU-restricted' | 'Debated'; note: string };

const restricted = (note: string): Flag => ({ level: 'EU-restricted', note });
const debated = (note: string): Flag => ({ level: 'Debated', note });
const NITRO = 'The EU lowered the permitted amounts over nitrosamine concerns (Reg. (EU) 2023/2108).';
const COLOUR = 'EU labels must warn it "may have an adverse effect on activity and attention in children" (Reg. (EC) 1333/2008, Annex V).';
const COHORT = 'in the French NutriNet-Santé cohort: an association, not proof.';

export const ADDITIVE_FLAGS: Record<string, Flag> = {
  E171: restricted('Titanium dioxide. Banned in EU food since 2022 (Reg. (EU) 2022/63).'),
  E249: restricted(`Potassium nitrite. ${NITRO}`),
  E250: restricted(`Sodium nitrite. ${NITRO}`),
  E251: restricted(`Sodium nitrate. ${NITRO}`),
  E252: restricted(`Potassium nitrate. ${NITRO}`),
  E102: restricted(`Tartrazine. ${COLOUR}`),
  E104: restricted(`Quinoline yellow. ${COLOUR}`),
  E110: restricted(`Sunset yellow FCF. ${COLOUR}`),
  E122: restricted(`Azorubine. ${COLOUR}`),
  E124: restricted(`Ponceau 4R. ${COLOUR}`),
  E129: restricted(`Allura red AC. ${COLOUR}`),
  E951: debated('Aspartame. IARC rates it "possibly carcinogenic" (2023); JECFA kept its acceptable daily intake of 40 mg/kg body weight.'),
  E407: debated(`Carrageenan. Linked to higher breast-cancer risk (PLoS Medicine, 2024) ${COHORT}`),
  E407a: debated(`Processed eucheuma seaweed (a carrageenan). Linked to higher breast-cancer risk (PLoS Medicine, 2024) ${COHORT}`),
  E471: debated(`Mono- and diglycerides of fatty acids. Linked to higher cancer and cardiovascular risk (PLoS Medicine, 2024; BMJ, 2023) ${COHORT}`),
};

type Codes = { codes: string[] | null | undefined };

/** Diary: just a mark. E = the food lists additives, E! = at least one is flagged. */
export function AdditivesMark({ codes }: Codes) {
  if (!codes?.length) return null;
  const flagged = codes.filter((c) => ADDITIVE_FLAGS[c]);
  const label = flagged.length ? `Flagged additives: ${flagged.join(', ')}` : `Additives: ${codes.join(', ')}`;
  return (
    <span className={`additives-mark${flagged.length ? ' flagged' : ''}`} role="img" aria-label={label} title={label}>
      {flagged.length ? 'E!' : 'E'}
    </span>
  );
}

/** Food form: every E-number; flagged ones with their level and sourced note. */
export function AdditivesBreakdown({ codes }: Codes) {
  if (!codes) return null; // unknown: not a barcode food, or no ingredient list on Open Food Facts
  return (
    <div className="ingredients-section additives-section">
      <h3>Additives</h3>
      {codes.length === 0 ? (
        <p className="settings-muted">Open Food Facts lists none for this product.</p>
      ) : (
        <ul className="additives-list">
          {codes.map((code) => {
            const flag = ADDITIVE_FLAGS[code];
            return (
              <li key={code}>
                <span className="additives-code">{code}</span>
                {flag && <span className="additives-flag">{flag.level}</span>}
                {flag && <span className="additives-note">{flag.note}</span>}
              </li>
            );
          })}
        </ul>
      )}
      <p className="settings-muted">
        From <a href="https://world.openfoodfacts.org" target="_blank" rel="noreferrer">Open Food Facts</a>.
        Only EU-restricted and debated additives are flagged; no flag does not mean safe.
      </p>
    </div>
  );
}
