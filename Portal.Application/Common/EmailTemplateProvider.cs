public static class EmailTemplateProvider
{
    // OTP Templates
    public static string OtpHtml(string otp) =>
        $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #007bff;'>Your Verification Code</h2>
                    <p>Your OTP is:</p>
                    <div style='font-size: 32px; font-weight: bold; color: #007bff; 
                                background: #f4f4f4; padding: 15px; text-align: center; 
                                border-radius: 8px; letter-spacing: 8px;'>
                        {otp}
                    </div>
                    <p style='color: #666; margin-top: 20px;'>
                        <em>This code expires in 5 minutes.</em>
                    </p>
                    <p style='color: #999; font-size: 12px; margin-top: 30px;'>
                        If you didn't request this code, please ignore this email.
                    </p>
                </div>
            </body>
            </html>
        ";

    public static string OtpText(string otp) =>
        $"Your OTP code is: {otp}\n\nThis code expires in 5 minutes.\n\nIf you didn't request this code, please ignore this email.";


    // Activation Templates
    public static string ActivationHtml(string activationUrl) =>
        $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #007bff;'>Welcome to Our Portal</h2>
                    <p>Thank you for registering! Please click the button below to activate your account and set your password:</p>
                    
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='{activationUrl}' 
                           style='display: inline-block; 
                                  padding: 15px 30px; 
                                  background-color: #007bff; 
                                  color: white; 
                                  text-decoration: none; 
                                  border-radius: 5px;
                                  font-weight: bold;
                                  font-size: 16px;'>
                            Activate Account
                        </a>
                    </div>
                    
                    <p>If the button doesn't work, copy and paste this link into your browser:</p>
                    <p style='background-color: #f4f4f4; 
                              padding: 10px; 
                              word-break: break-all; 
                              border-radius: 5px;
                              font-family: monospace;
                              font-size: 12px;'>
                        {activationUrl}
                    </p>
                    
                    <p style='color: #666; margin-top: 20px;'>
                        <em>This link will expire in 24 hours.</em>
                    </p>
                    
                    <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;' />
                    
                    <p style='color: #999; font-size: 12px;'>
                        If you didn't create an account, please ignore this email.
                    </p>
                </div>
            </body>
            </html>
        ";

    public static string ActivationText(string activationUrl) =>
        $@"Welcome to Our Portal!

Activate your account by opening this link:
{activationUrl}

This link expires in 24 hours.

If you didn't create an account, please ignore this email.";


    // Welcome Email (after activation)
    public static string WelcomeHtml(string userName) =>
        $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #28a745;'>🎉 Welcome to Our Portal!</h2>
                    <p>Hi {userName},</p>
                    <p>Your account has been activated successfully! You can now:</p>
                    <ul style='color: #555;'>
                        <li>Access all features</li>
                        <li>Customize your profile</li>
                        <li>Connect with others</li>
                        <li>Explore our services</li>
                    </ul>
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='https://yourapp.com/login' 
                           style='display: inline-block; 
                                  padding: 15px 30px; 
                                  background-color: #28a745; 
                                  color: white; 
                                  text-decoration: none; 
                                  border-radius: 5px;
                                  font-weight: bold;'>
                            Go to Dashboard
                        </a>
                    </div>
                    <p style='color: #666;'>
                        If you have any questions, feel free to contact our support team.
                    </p>
                    <p style='color: #999; font-size: 12px; margin-top: 30px;'>
                        Thank you for choosing our platform!
                    </p>
                </div>
            </body>
            </html>
        ";

    public static string WelcomeText(string userName) =>
        $@"Welcome to Our Portal!

        Hi {userName},

        Your account has been activated successfully! You can now access all features.

        Login at: https://yourapp.com/login

        If you have any questions, feel free to contact our support team.

        Thank you for choosing our platform!";


    // Password Reset Templates
    public static string PasswordResetHtml(string resetUrl) =>
        $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #dc3545;'>Reset Your Password</h2>
                    <p>We received a request to reset your password. Click the button below to create a new password:</p>
                    
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='{resetUrl}' 
                           style='display: inline-block; 
                                  padding: 15px 30px; 
                                  background-color: #dc3545; 
                                  color: white; 
                                  text-decoration: none; 
                                  border-radius: 5px;
                                  font-weight: bold;'>
                            Reset Password
                        </a>
                    </div>
                    
                    <p>If the button doesn't work, copy and paste this link:</p>
                    <p style='background-color: #f4f4f4; padding: 10px; word-break: break-all;'>
                        {resetUrl}
                    </p>
                    
                    <p style='color: #666;'><em>This link will expire in 1 hour.</em></p>
                    
                    <p style='color: #999; font-size: 12px; margin-top: 30px;'>
                        If you didn't request a password reset, please ignore this email or contact support if you have concerns.
                    </p>
                </div>
            </body>
            </html>
        ";

    public static string PasswordResetText(string resetUrl) =>
        $@"
            Reset Your Password

            We received a request to reset your password.

            Reset your password by opening this link:
            {resetUrl}

            This link expires in 1 hour.

            If you didn't request a password reset, please ignore this email.";


    // Password Changed Confirmation
    public static string PasswordChangedHtml(string userName) =>
        $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #28a745;'>Password Changed Successfully</h2>
                    <p>Hi {userName},</p>
                    <p>Your password has been changed successfully.</p>
                    <p style='color: #666;'>
                        If you didn't make this change, please contact our support team immediately.
                    </p>
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='https://yourapp.com/support' 
                           style='display: inline-block; 
                                  padding: 10px 20px; 
                                  background-color: #6c757d; 
                                  color: white; 
                                  text-decoration: none; 
                                  border-radius: 5px;'>
                            Contact Support
                        </a>
                    </div>
                </div>
            </body>
            </html>
        ";

    public static string PasswordChangedText(string userName) =>
        $@"
            Password Changed Successfully

            Hi {userName},

            Your password has been changed successfully.

            If you didn't make this change, please contact our support team immediately.";
}