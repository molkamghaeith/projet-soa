package com.example.auth.soap;

import org.springframework.oxm.jaxb.Jaxb2Marshaller;
import org.springframework.stereotype.Component;
import org.springframework.ws.client.core.WebServiceTemplate;

@Component
public class BillingSoapClient {

    private final WebServiceTemplate webServiceTemplate;

    // URL du service SOAP .NET
    private static final String SERVICE_URL = "http://localhost:5120/soap/billingservice.asmx";

    public BillingSoapClient() {
        this.webServiceTemplate = new WebServiceTemplate();

        // Configuration du marshaller pour convertir les objets Java en XML
        Jaxb2Marshaller marshaller = new Jaxb2Marshaller();
        marshaller.setClassesToBeBound(
                GetStudentFinancialStatusRequest.class,
                GetStudentFinancialStatusResponse.class,
                GetAllFeesRequest.class,
                GetAllFeesResponse.class,
                RegisterPaymentRequest.class,
                RegisterPaymentResponse.class,
                GenerateInvoiceRequest.class,
                GenerateInvoiceResponse.class
        );
        try {
            marshaller.afterPropertiesSet();
        } catch (Exception e) {
            throw new RuntimeException("Erreur lors de l'initialisation du marshaller SOAP", e);
        }

        webServiceTemplate.setMarshaller(marshaller);
        webServiceTemplate.setUnmarshaller(marshaller);
    }

    // Méthode pour récupérer la situation financière d'un étudiant
    public GetStudentFinancialStatusResponse getStudentFinancialStatus(String studentId) {
        GetStudentFinancialStatusRequest request = new GetStudentFinancialStatusRequest();
        request.setStudentId(studentId);

        return (GetStudentFinancialStatusResponse)
                webServiceTemplate.marshalSendAndReceive(SERVICE_URL, request);
    }

    // Méthode pour récupérer toutes les fees
    public GetAllFeesResponse getAllFees() {
        GetAllFeesRequest request = new GetAllFeesRequest();
        return (GetAllFeesResponse)
                webServiceTemplate.marshalSendAndReceive(SERVICE_URL, request);
    }

    // Méthode pour enregistrer un paiement
    public RegisterPaymentResponse registerPayment(String studentId, double amount) {
        RegisterPaymentRequest request = new RegisterPaymentRequest();
        request.setStudentId(studentId);
        request.setAmount(amount);

        return (RegisterPaymentResponse)
                webServiceTemplate.marshalSendAndReceive(SERVICE_URL, request);
    }

    // Méthode pour générer une facture
    public GenerateInvoiceResponse generateInvoice(String studentId) {
        GenerateInvoiceRequest request = new GenerateInvoiceRequest();
        request.setStudentId(studentId);

        return (GenerateInvoiceResponse)
                webServiceTemplate.marshalSendAndReceive(SERVICE_URL, request);
    }
}
