namespace ExternalSales {
    export function salesNetProfit(
        cogs: number,
        expenses: number,
        actualSales: number,
        gstPercent: number
    ): number {
        const netSales = actualSales - (actualSales * gstPercent / 100);
        return netSales - (cogs + expenses);
    }
}

namespace InternalSales {
    export function salesNetProfit(
        cogs: number,
        expenses: number,
        actualSales: number
    ): number {
        return actualSales - (cogs + expenses);
    }
}

const cogs = 1000;
const expenses = 500;
const actualSales = 2000;
const gstPercent = 18;
const formatRupees = (amount: number): string =>
    new Intl.NumberFormat("en-IN", {
        style: "currency",
        currency: "INR"
    }).format(amount);

console.log(
    `External sales net profit (with ${gstPercent}% GST): ${formatRupees(
        ExternalSales.salesNetProfit(cogs, expenses, actualSales, gstPercent)
    )}`
);
console.log(
    `Internal sales net profit (without GST): ${formatRupees(
        InternalSales.salesNetProfit(cogs, expenses, actualSales)
    )}`
);
