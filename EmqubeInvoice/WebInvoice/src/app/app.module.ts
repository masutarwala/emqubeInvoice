import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import {BrowserAnimationsModule} from '@angular/platform-browser/animations';
import { LocationStrategy,  PathLocationStrategy } from '@angular/common';
import { AppComponent } from './app.component';
import { InvoiceSearchPipe } from './common/search.pipe';
import { BsDropdownModule } from 'ng2-bootstrap/dropdown';
import { TabsModule } from 'ng2-bootstrap/tabs';
import { NAV_DROPDOWN_DIRECTIVES } from './shared/nav-dropdown.directive';
import { ChartsModule } from 'ng2-charts/ng2-charts';
import { SIDEBAR_TOGGLE_DIRECTIVES } from './shared/sidebar.directive';
import { AsideToggleDirective } from './shared/aside.directive';
import { BreadcrumbsComponent } from './shared/breadcrumb.component';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
//Layouts
import { FullLayoutComponent } from './layouts/full-layout.component';
import {ToastModule} from 'ng2-toastr/ng2-toastr';
import { LoginComponent } from 'app/login/login.component';
import { Routes, RouterModule } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard.component';
import { CustomerComponent } from './customer/customer.component';
import { FormsModule } from '@angular/forms';
import { SelectModule } from 'ng2-select';
import { HttpModule } from '@angular/http';
import { DataFilterPipe } from './shared/data-filter.pipe';
import { DataTableModule } from 'angular2-datatable';
import { ModalModule } from 'ng2-bootstrap/modal';
import { ModalDirective } from 'ng2-bootstrap/modal/modal.component';
import {CreateQuoteComponent} from './Quote/create-quote/create-quote.component';
import {QuotelistComponent} from './Quote/quotelist/quotelist.component';
import {CreateInvoiceComponent} from './invoice/create-invoice/create-invoice.component';
import {InvoicelistComponent} from './invoice/invoicelist/invoicelist.component';
import { TinyEditorComponent } from './tiny-editor/tiny-editor.component';
import {MasterComponent} from './master/master.component';
import { GridFilterPipe } from './grid-filter.pipe';
import { KeyValue } from './keyvalue.pipe';
import {ExecutiveComponent} from './executive/executive.component';
import {EmployeeComponent} from './employee/employee.component';
import {ChangePasswordComponent} from './ChangePassword/ChangePassword.component';
import { InvoiceFreeSearchPipe } from './common/invoicesearch.pipe';
import { QuoteFreeSearchPipe } from './common/quotesearch.pipe';
import { DatexPipe } from './common/datex.pipe';
//import {MatButtonToggleModule} from 'angular2-material;
const routes: Routes = [
    {path: '', redirectTo: 'login', pathMatch: 'full'},
    { path: 'login', component: LoginComponent },
    { path: '', component:FullLayoutComponent, children:[
    { path: 'dashboard',component: DashboardComponent },
    { path: 'customer',component: CustomerComponent },
    { path: 'createinvoice',component: CreateInvoiceComponent },
    { path: 'invoicelist',component: InvoicelistComponent },
    { path: 'createquote',component: CreateQuoteComponent },
    { path: 'quotelist',component: QuotelistComponent },

    {path:'master',component:MasterComponent, pathMatch: 'full' },
    {path:'executive',component:ExecutiveComponent},
    {path:'employee',component:EmployeeComponent},
    {path:'ChangePassword',component:ChangePasswordComponent},
   ]} // mdm
 ];
@NgModule({
  imports: [
    RouterModule.forRoot(routes),
    BrowserModule,
     BrowserAnimationsModule,
    BsDropdownModule.forRoot(),
    TabsModule.forRoot(),
    ChartsModule,
     ToastModule.forRoot(),
     FormsModule,
     SelectModule,
     HttpModule,DataTableModule,
     ModalModule.forRoot(),BsDatepickerModule.forRoot(),
     ModalModule.forRoot(),
   //  MatButtonToggleModule


  ],
  declarations: [
    AppComponent,
    FullLayoutComponent,
    NAV_DROPDOWN_DIRECTIVES,
    BreadcrumbsComponent,
    SIDEBAR_TOGGLE_DIRECTIVES,
    AsideToggleDirective,
    LoginComponent,
    DashboardComponent,
    CustomerComponent,
    DataFilterPipe,
    InvoicelistComponent,
    CreateInvoiceComponent,
    TinyEditorComponent,
    MasterComponent,
    GridFilterPipe,
    KeyValue,
    ExecutiveComponent,
    EmployeeComponent,
    InvoiceSearchPipe,
    ChangePasswordComponent,
    CreateQuoteComponent ,
    QuotelistComponent ,
    InvoiceFreeSearchPipe,
    QuoteFreeSearchPipe,
    DatexPipe
  ],

  providers: [{
    provide: LocationStrategy,
    useClass: PathLocationStrategy
  } ,
  ],
  exports: [RouterModule],
  bootstrap: [ AppComponent ]
})
export class AppModule {


}
