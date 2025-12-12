package com.example.auth.controller;

import com.example.auth.dto.AuthRequest;
import com.example.auth.service.JwtUtil;
import com.example.auth.soap.BillingSoapClient;
import com.example.auth.soap.GetStudentFinancialStatusResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import org.springframework.http.HttpStatus;
import java.util.Map;

@RestController
@RequestMapping("/auth")
public class AuthController {

    @Autowired
    private JwtUtil jwtUtil;

    @Autowired
    private BillingSoapClient billingSoapClient;  // Injection du client SOAP

    @PostMapping("/login")
    public ResponseEntity<?> login(@RequestBody AuthRequest request) {
        // Ici tu devrais valider les credentials via ta DB ou service AuthService
        if ("student1".equals(request.getUsername()) && "pass123".equals(request.getPassword())) {
            // Génération du token JWT
            String token = jwtUtil.generateToken(request.getUsername());

            // Appel SOAP pour récupérer la situation financière
            GetStudentFinancialStatusResponse financialStatus =
                    billingSoapClient.getStudentFinancialStatus(request.getUsername());

            // Retourner le token et les infos financières
            return ResponseEntity.ok(Map.of(
                    "token", token,
                    "financialStatus", financialStatus  // Spring va convertir l'objet en JSON
            ));
        }

        return ResponseEntity.status(HttpStatus.UNAUTHORIZED)
                             .body(Map.of("message", "Invalid credentials"));
    }
}
