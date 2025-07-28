<%@ Page Title="OTP Verification" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="SignupConfirm.aspx.cs" Inherits="Authentication.SignupConfirm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="modal fade" id="otpModal" tabindex="-1" aria-labelledby="otpModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content text-center">
                <div class="modal-header">
                    <h5 class="modal-title w-100" id="otpModalLabel">OTP Verification</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <p>Your OTP is:</p>
                    <h4 id="otpValue" class="text-danger fw-bold"><%= Session["OTP"] %></h4>
                    <p>Time remaining: <span id="timer" class="text-primary fw-semibold">60</span> seconds</p>
                    <button type="button" class="btn btn-outline-primary mt-2" onclick="prefillOTP()">Autofill OTP</button>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- OTP Verification Form -->
    <div class="form-container">
        <h3 class="text-center text-danger mb-3">OTP Verification</h3>
        <asp:Label ID="lblOtpMessage" runat="server" CssClass="text-warning fw-semibold" />
        <asp:TextBox ID="txtEnteredOtp" runat="server" CssClass="form-control inputbox" placeholder="Enter OTP here" />
        <div class="text-center">
            <asp:Button ID="btnVerify" runat="server" Text="Verify OTP" CssClass="submit-button" OnClick="btnVerify_Click" />
        </div>
    </div>

    <script>
        let otpText = "";

        document.addEventListener("DOMContentLoaded", function () {
            otpText = document.getElementById("otpValue")?.textContent || "";

            // Show Bootstrap modal on load
            const modal = new bootstrap.Modal(document.getElementById("otpModal"));
            modal.show();

            // Countdown Timer
            let timer = 60;
            const interval = setInterval(() => {
                timer--;
                document.getElementById("timer").textContent = timer;
                if (timer <= 0) {
                    clearInterval(interval);
                    alert("OTP expired. Please try again.");
                    window.location.href = "Signup.aspx";
                }
            }, 1000);

            // Show form when modal is closed
            document.getElementById("otpModal").addEventListener("hidden.bs.modal", () => {
                document.querySelector(".form-container").style.display = "block";
            });
        });

        function prefillOTP() {
            const input = document.getElementById('<%= txtEnteredOtp.ClientID %>');
            input.value = otpText;
            input.focus();
        }
    </script>
</asp:Content>
