import { Injectable,ViewContainerRef } from '@angular/core';
import { Observable } from 'rxjs';
import { Subject } from 'rxjs/Subject';
import { ToastsManager,ToastOptions } from 'ng2-toastr/ng2-toastr';
@Injectable()


export class MessageService {

    constructor(public toastr: ToastsManager, vcr: ViewContainerRef)
    {
        this.toastr.setRootViewContainerRef(vcr);
    }

    private subject = new Subject<any>();
 
    showMessage(message: string,type : string) {
        switch(type)
        {
            case "1":
                    this.toastr.success(message);
                    break;
            case "2":    
                    this.toastr.error(message);
                    break;
            case "3":    
                    this.toastr.warning(message);
                    break;
            default: 
                   this.toastr.error(message);
                    break;  
        }
       
    }
 
    
}
