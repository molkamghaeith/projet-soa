package com.example.auth.soap;

import java.util.Date;

public class GenerateInvoiceResponse {
    private Invoice invoice;
    private boolean success;

    public Invoice getInvoice() { return invoice; }
    public void setInvoice(Invoice invoice) { this.invoice = invoice; }

    public boolean isSuccess() { return success; }
    public void setSuccess(boolean success) { this.success = success; }

    public static class Invoice {
        private String id;
        private String studentId;
        private double amount;
        private String description;
        private Date date;
        private String content;

        public String getId() { return id; }
        public void setId(String id) { this.id = id; }

        public String getStudentId() { return studentId; }
        public void setStudentId(String studentId) { this.studentId = studentId; }

        public double getAmount() { return amount; }
        public void setAmount(double amount) { this.amount = amount; }

        public String getDescription() { return description; }
        public void setDescription(String description) { this.description = description; }

        public Date getDate() { return date; }
        public void setDate(Date date) { this.date = date; }

        public String getContent() { return content; }
        public void setContent(String content) { this.content = content; }
    }
}
