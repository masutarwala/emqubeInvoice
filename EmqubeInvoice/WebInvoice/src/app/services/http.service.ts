import {Injectable}  from '@angular/core';
import {Http, Response, RequestOptions, Headers, Request, RequestMethod, HttpModule} from '@angular/http';
import 'rxjs/add/observable/throw';
import 'rxjs/add/operator/catch';
import 'rxjs/add/operator/debounceTime';
import 'rxjs/add/operator/distinctUntilChanged';
import 'rxjs/add/operator/map';
import 'rxjs/add/operator/switchMap';
import 'rxjs/add/operator/toPromise';
import { Observable }   from 'rxjs/Observable';

@Injectable()
export class HTTPService {

  public baseURL: string = "http://localhost:41728/";
  //public baseURL: string = "http://110.173.188.59:82/api/";
  // public baseURL: string = "http://invoice.emqube.net/api/";

  // centralApiUrl: string = "https://centraldb-eekn.onrender.com/api";
  // centralBaseUrl: string = "https://centraldb-frontend.onrender.com"; 

  // centralApiUrl: string = "https://app.emqube.net:81/api";
  // centralBaseUrl: string = "https://app.emqube.net:82"; 

  centralApiUrl: string = "http://localhost:3001/api";
   centralBaseUrl: string = "http://localhost:4201"; 

  isCentralLogin: boolean = true;

  constructor(private _http: Http) {

  }

 ajaxPost(url: string, paramval?:any): Observable<any[]> {
    var headers = new Headers();
    headers.append('Content-Type', 'application/json');
    return this._http.post( this.baseURL + "api/" +url,JSON.stringify(paramval), { headers: headers })
      .map(res => res.json());
  }

}