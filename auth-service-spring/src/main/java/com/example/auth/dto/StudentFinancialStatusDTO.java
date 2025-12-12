package com.example.auth.dto;

public class StudentFinancialStatusDTO {
    private String studentId;
    private double totalFees;
    private double totalPaid;
    private double remaining;

    // Constructeurs
    public StudentFinancialStatusDTO() {}

    public StudentFinancialStatusDTO(String studentId, double totalFees, double totalPaid, double remaining) {
        this.studentId = studentId;
        this.totalFees = totalFees;
        this.totalPaid = totalPaid;
        this.remaining = remaining;
    }

    // Getters & Setters
    public String getStudentId() { return studentId; }
    public void setStudentId(String studentId) { this.studentId = studentId; }

    public double getTotalFees() { return totalFees; }
    public void setTotalFees(double totalFees) { this.totalFees = totalFees; }

    public double getTotalPaid() { return totalPaid; }
    public void setTotalPaid(double totalPaid) { this.totalPaid = totalPaid; }

    public double getRemaining() { return remaining; }
    public void setRemaining(double remaining) { this.remaining = remaining; }
}
