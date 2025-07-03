import * as _ from 'lodash';
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'gridFilter'
})
export class GridFilterPipe implements PipeTransform {

  transform(array: any[], query: string, field: string): any {
    if (query) {
      query = query.toLowerCase();
      debugger;
      return _.filter(array, 
      row=>row[field].toString().toLowerCase().indexOf(query) > -1
      );
    }
    return array;
  }
}
