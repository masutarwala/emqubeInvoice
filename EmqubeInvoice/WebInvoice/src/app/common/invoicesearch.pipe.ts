import {Pipe, PipeTransform } from '@angular/core';
@Pipe({
    name: 'invoicefreeSearch'
})
export class InvoiceFreeSearchPipe implements PipeTransform {

    transform(items: any[], Search: string, Search1: string, Search2: string, Search3: string, Search4: string, Search5: string, Search6: string, Search7: string, Search8: string, Search9: string){debugger
        if (items && items.length){
            return items.filter(item =>{
                if(item.PaymentRecdDateString == null)
                item.PaymentRecdDateString ="";
                if ((Search && item.InvoiceNumber.toLowerCase().indexOf(Search.trim().toLowerCase()) === -1)&&(Search1 && item.CustomerName.toLowerCase().indexOf(Search1.trim().toLowerCase()) ===-1)&&(Search2 && item.DivisionName.toLowerCase().indexOf(Search2.trim().toLowerCase()) === -1)
                && (Search3 && item.SExecutiveName.toLowerCase().indexOf(Search3.trim().toLowerCase()) === -1)&&(Search4 && item.ProductName.toLowerCase().indexOf(Search4.trim().toLowerCase()) === -1)&&(Search5 &&item.InvoiceDateString.toLowerCase().indexOf(Search5.trim().toString().toLowerCase()) === -1)
                && (Search6 &&  item.PaymentRecdDateString.toLowerCase().indexOf(Search6.trim().toString().toLowerCase()) === -1)&&(Search8 &&   item.InvoiceTotal!= Search8.trim())
                && (Search9 && item.TotalVAT!= Search9.trim())){
                    return false;

                }



                return true;
           })
        }
        else{
            return items;
        }
    }
}