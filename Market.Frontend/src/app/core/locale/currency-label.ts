/**
 * Currency label shown in the UI. The ISO code of the convertible mark is BAM, but users know it as KM;
 * API requests and responses keep the ISO code.
 */
export function currencyLabel(code: string | null | undefined): string {
  return code === 'BAM' ? 'KM' : (code ?? '');
}
