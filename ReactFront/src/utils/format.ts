/**
 * Utilitários de formatação de dados para exibição na interface.
 */

/**
 * Formata um valor numérico como moeda brasileira (BRL).
 * Exemplo: formatCurrency(1234.5) → "R$ 1.234,50"
 */
export const formatCurrency = (value: number): string =>
  new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value);

/**
 * Calcula idade (anos completos) com base na data de nascimento no formato YYYY-MM-DD.
 */
export const calculateAgeFromBirthDate = (birthDate: string): number => {
  if (!birthDate) return 0;

  const [year, month, day] = birthDate.split('-').map(Number);
  if (!year || !month || !day) return 0;

  const today = new Date();
  let age = today.getFullYear() - year;

  const currentMonth = today.getMonth() + 1;
  const currentDay = today.getDate();
  const hadBirthdayThisYear =
    currentMonth > month || (currentMonth === month && currentDay >= day);

  if (!hadBirthdayThisYear) {
    age--;
  }

  return Math.max(age, 0);
};
