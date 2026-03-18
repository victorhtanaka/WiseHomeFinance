/** Estrutura base de pessoa retornada pela API. */
export interface Person {
    id: number;
    name: string;
    birthDate: string;
}

/** Estrutura base de categoria retornada pela API. */
export interface Category {
    id: number;
    description: string;
    purpose: CategoryContext;
}

/**
 * Finalidade de uso da categoria.
 * Esses valores são os mesmos definidos no backend.
 */
export enum CategoryContext {
    Expense = 1,
    Income = 2,
    Both = 3
}

/** Estrutura de transação usada nas listagens e formulários. */
export interface Transaction {
    id: number;
    description: string;
    value: number;
    type: TransactionType;
    personId: number;
    personName?: string;
    categoryId: number;
    categoryDescription?: string;
}

/** Tipo da transação financeira. */
export enum TransactionType {
    Expense = 1,
    Income = 2
}

/** Totais financeiros de uma pessoa específica. */
export interface PersonTotals {
    personId: number;
    name: string;
    totalIncome: number;
    totalExpense: number;
    balance: number;
}

/** Totais consolidados do dashboard por pessoa e geral. */
export interface GeneralTotals {
    personTotals: PersonTotals[];
    generalTotalIncome: number;
    generalTotalExpense: number;
    generalBalance: number;
}

/** Totais de receitas, despesas e saldo de uma categoria específica. */
export interface CategoryTotals {
    categoryId: number;
    description: string;
    purpose: CategoryContext;
    totalIncome: number;
    totalExpense: number;
    balance: number;
}

/** Agrega os totais de todas as categorias e o consolidado geral. */
export interface GeneralCategoryTotals {
    categoryTotals: CategoryTotals[];
    generalTotalIncome: number;
    generalTotalExpense: number;
    generalBalance: number;
}