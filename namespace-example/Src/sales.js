"use strict";
var ExternalSales;
(function (ExternalSales) {
    function salesNetProfit(cogs, expenses, actualSales, gstPercent) {
        const netSales = actualSales - (actualSales * gstPercent / 100);
        return netSales - (cogs + expenses);
    }
    ExternalSales.salesNetProfit = salesNetProfit;
})(ExternalSales || (ExternalSales = {}));
var InternalSales;
(function (InternalSales) {
    function salesNetProfit(cogs, expenses, actualSales) {
        return actualSales - (cogs + expenses);
    }
    InternalSales.salesNetProfit = salesNetProfit;
})(InternalSales || (InternalSales = {}));
const cogs = 1000;
const expenses = 500;
const actualSales = 2000;
const gstPercent = 18;
const formatRupees = (amount) => new Intl.NumberFormat("en-IN", {
    style: "currency",
    currency: "INR"
}).format(amount);
console.log(`External sales net profit (with ${gstPercent}% GST): ${formatRupees(ExternalSales.salesNetProfit(cogs, expenses, actualSales, gstPercent))}`);
console.log(`Internal sales net profit (without GST): ${formatRupees(InternalSales.salesNetProfit(cogs, expenses, actualSales))}`);
//# sourceMappingURL=sales.js.map