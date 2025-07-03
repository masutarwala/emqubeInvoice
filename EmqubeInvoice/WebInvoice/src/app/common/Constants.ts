export class Constants {
    public messageType: any;
    public ParameterType: any;

    constructor() {
        this.messageType = {
             Succes: '1',
              Error: '2',
            Warning: '3'
        }
        this.ParameterType = {
            VATTAX: '7',
            PaymentTerms:'10',
            UserType:'8',
            InvoiceType:'5',
            RateType:'6',
            Department:'11',
            QuoteType:'12'
       }

    }

}