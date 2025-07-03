import {Pipe, PipeTransform } from '@angular/core';
@Pipe({
    name: 'invoiceSearch'
})
export class InvoiceSearchPipe implements PipeTransform {

    transform(items: any[], invoiceNoSearch: string, customerNameSearch: string, divisionSearch: string,executiveSearch: string,YearSearch:number){debugger
        if (items && items.length){
            return items.filter(item =>{
                if (invoiceNoSearch && item.InvoiceNumber.toLowerCase().indexOf(invoiceNoSearch.toLowerCase()) === -1){
                    return false;
                }
                if (customerNameSearch && item.CustomerName.toLowerCase().indexOf(customerNameSearch.toLowerCase()) === -1){
                    return false;
                }
                if (divisionSearch && item.DivisionName.toLowerCase().indexOf(divisionSearch.toLowerCase()) === -1){
                    return false;
                }
                if (executiveSearch && item.SExecutiveName.toLowerCase().indexOf(executiveSearch.toLowerCase()) === -1){
                    return false;
                }

                if (YearSearch.toString() !="0" && item.InvoiceDateString.toLowerCase().indexOf(YearSearch.toString().toLowerCase()) === -1){
                    return false;
                }
                // if (PaidSearch.toString() !="0" && item.IsPaid.toString().toLowerCase().indexOf(PaidSearch.toString().toLowerCase()) === -1){
                //     return false;
                // }

                // if (MonthSearch.toString() !="0" && (new Date(item.InvoiceDate).getMonth()+1).toString().toLowerCase().indexOf(MonthSearch.toString().toLowerCase()) === -1){
                //     return false;

                // }
                return true;
           })
        }
        else{
            return items;
        }
    }
}