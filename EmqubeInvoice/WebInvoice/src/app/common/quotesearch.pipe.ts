import {Pipe, PipeTransform } from '@angular/core';
import { concat } from 'rxjs/operator/concat';
@Pipe({
    name: 'quotefreeSearch'
})
export class QuoteFreeSearchPipe implements PipeTransform {

    transform(items: any[], Search: string){debugger
        if (items && items.length){

            return items.filter(item =>{
                if ((Search && (item.QuoteNumber).indexOf(Search.trim().toLowerCase()) === -1)&&(Search && item.CustomerName.toLowerCase().indexOf(Search.trim().toLowerCase()) ===-1)&&(Search && item.DivisionName.toLowerCase().indexOf(Search.trim().toLowerCase()) === -1)
                && (Search && item.SExecutiveName.toLowerCase().indexOf(Search.trim().toLowerCase()) === -1)&&(Search && item.ProductName.toLowerCase().indexOf(Search.trim().toLowerCase()) === -1)&&(Search &&item.QuoteDateString.toLowerCase().indexOf(Search.trim().toString().toLowerCase()) === -1)&&
               (Search &&   item.InvoiceTotal!= Search.trim()) && (Search && item.TotalVAT!= Search.trim())&&(Search && (item.QuotetypeText).toLowerCase().indexOf(Search.trim().toLowerCase()) === -1) ){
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
