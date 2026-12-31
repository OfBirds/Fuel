import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { AdditivesMark, AdditivesBreakdown } from './Additives';

describe('AdditivesMark', () => {
  it('renders nothing when additives are unknown or none', () => {
    const { container } = render(<><AdditivesMark codes={null} /><AdditivesMark codes={[]} /></>);
    expect(container).toBeEmptyDOMElement();
  });

  it('shows E, or E! naming the flagged codes', () => {
    render(<><AdditivesMark codes={['E330']} /><AdditivesMark codes={['E330', 'E250']} /></>);
    expect(screen.getByRole('img', { name: 'Additives: E330' })).toHaveTextContent(/^E$/);
    expect(screen.getByRole('img', { name: 'Flagged additives: E250' })).toHaveTextContent('E!');
  });
});

describe('AdditivesBreakdown', () => {
  it('is hidden when additives are unknown', () => {
    const { container } = render(<AdditivesBreakdown codes={null} />);
    expect(container).toBeEmptyDOMElement();
  });

  it('says so when Open Food Facts lists none', () => {
    render(<AdditivesBreakdown codes={[]} />);
    expect(screen.getByText('Open Food Facts lists none for this product.')).toBeInTheDocument();
  });

  it('lists every code; only flagged ones get a level and a sourced note', () => {
    render(<AdditivesBreakdown codes={['E330', 'E250', 'E951']} />);
    const [plain, nitrite, aspartame] = screen.getAllByRole('listitem');
    expect(plain).toHaveTextContent(/^E330$/);
    expect(nitrite).toHaveTextContent('EU-restricted');
    expect(nitrite).toHaveTextContent('Reg. (EU) 2023/2108');
    expect(aspartame).toHaveTextContent('Debated');
    expect(screen.getByText(/no flag does not mean safe/)).toBeInTheDocument();
  });
});
