public static class EmailTemplateProvider
{
    // OTP Templates
    public static string OtpHtml(string otp) =>
        $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>Verification Code</title>
                <style>
                    body {{
                        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                        margin: 0;
                        padding: 20px;
                        color: #334155;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 0 auto;
                        background-color: #ffffff;
                        border-radius: 16px;
                        overflow: hidden;
                        box-shadow: 0 10px 25px rgba(0,0,0,0.1);
                    }}
                    .header {{
                        background: linear-gradient(135deg, #4F46E5 0%, #7C3AED 100%);
                        color: white;
                        padding: 30px 20px;
                        text-align: center;
                    }}
                    .header h2 {{
                        margin: 0;
                        font-size: 24px;
                        font-weight: 600;
                    }}
                    .content {{
                        padding: 40px 30px;
                        text-align: center;
                    }}
                    .otp-display {{
                        font-size: 48px;
                        font-weight: bold;
                        color: #4F46E5;
                        background: linear-gradient(135deg, #f1f5f9 0%, #e2e8f0 100%);
                        padding: 25px;
                        border-radius: 12px;
                        letter-spacing: 8px;
                        margin: 30px 0;
                        border: 2px solid #e2e8f0;
                        box-shadow: inset 0 2px 4px rgba(0,0,0,0.05);
                    }}
                    .expiry {{
                        color: #dc2626;
                        font-weight: 500;
                        margin: 20px 0;
                    }}
                    .footer {{
                        background-color: #f8fafc;
                        padding: 20px 30px;
                        text-align: center;
                        color: #64748b;
                        font-size: 14px;
                        border-top: 1px solid #e2e8f0;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h2>🔐 Your Verification Code</h2>
                    </div>
                    <div class='content'>
                        <p style='font-size: 18px; margin-bottom: 10px;'>Hello!</p>
                        <p style='margin-bottom: 30px;'>Use the code below to verify your account:</p>
                        <div class='otp-display'>{otp}</div>
                        <p class='expiry'>⏰ This code expires in 5 minutes</p>
                        <p style='color: #64748b; margin-top: 30px;'>If you didn't request this code, please ignore this email.</p>
                    </div>
                    <div class='footer'>
                        <p>Secure & Protected • Your Company Name</p>
                    </div>
                </div>
            </body>
            </html>
        ";

    public static string OtpText(string otp) =>
        $"🔐 Your OTP code is: {otp}\n\n⏰ This code expires in 5 minutes.\n\nIf you didn't request this code, please ignore this email.";


    // Activation Templates
    public static string ActivationHtml(string activationUrl) =>
        $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>Welcome to Our Portal</title>
                <style>
                    body {{
                        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                        margin: 0;
                        padding: 20px;
                        color: #334155;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 0 auto;
                        background-color: #ffffff;
                        border-radius: 16px;
                        overflow: hidden;
                        box-shadow: 0 10px 25px rgba(0,0,0,0.1);
                    }}
                    .header {{
                        background: linear-gradient(135deg, #10B981 0%, #059669 100%);
                        color: white;
                        padding: 30px 20px;
                        text-align: center;
                    }}
                    .header h2 {{
                        margin: 0;
                        font-size: 24px;
                        font-weight: 600;
                    }}
                    .content {{
                        padding: 40px 30px;
                    }}
                    .cta-button {{
                        display: inline-block;
                        padding: 16px 32px;
                        background: linear-gradient(135deg, #4F46E5 0%, #7C3AED 100%);
                        color: white;
                        text-decoration: none;
                        border-radius: 8px;
                        font-weight: 600;
                        font-size: 16px;
                        text-align: center;
                        margin: 30px 0;
                        box-shadow: 0 4px 12px rgba(79, 70, 229, 0.3);
                        transition: all 0.3s ease;
                    }}
                    .url-display {{
                        background-color: #f8fafc;
                        padding: 15px;
                        border-radius: 8px;
                        border: 1px solid #e2e8f0;
                        font-family: 'Courier New', monospace;
                        font-size: 14px;
                        word-break: break-all;
                        margin: 20px 0;
                    }}
                    .expiry {{
                        color: #dc2626;
                        font-weight: 500;
                        margin: 20px 0;
                    }}
                    .footer {{
                        background-color: #f8fafc;
                        padding: 20px 30px;
                        text-align: center;
                        color: #64748b;
                        font-size: 14px;
                        border-top: 1px solid #e2e8f0;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h2>🎉 Welcome to Our Portal</h2>
                    </div>
                    <div class='content'>
                        <p style='font-size: 18px; margin-bottom: 20px;'>Thank you for registering!</p>
                        <p>Complete your account setup by activating your account and setting your password:</p>
                        
                        <div style='text-align: center;'>
                            <a href='{activationUrl}' class='cta-button'>🚀 Activate Account</a>
                        </div>
                        
                        <p>If the button doesn't work, copy and paste this link into your browser:</p>
                        <div class='url-display'>{activationUrl}</div>
                        
                        <p class='expiry'>⏰ This link will expire in 24 hours</p>
                    </div>
                    <div class='footer'>
                        <p>If you didn't create an account, please ignore this email.</p>
                        <p>Secure & Protected • Your Company Name</p>
                    </div>
                </div>
            </body>
            </html>
        ";

    public static string ActivationText(string activationUrl) =>
        $@"🎉 Welcome to Our Portal!

Thank you for registering! Activate your account by opening this link:
{activationUrl}

⏰ This link expires in 24 hours.

If you didn't create an account, please ignore this email.";


    // Welcome Email (after activation)
    public static string WelcomeHtml(string userName) =>
        $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>Welcome to Our Portal</title>
                <style>
                    body {{
                        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                        margin: 0;
                        padding: 20px;
                        color: #334155;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 0 auto;
                        background-color: #ffffff;
                        border-radius: 16px;
                        overflow: hidden;
                        box-shadow: 0 10px 25px rgba(0,0,0,0.1);
                    }}
                    .header {{
                        background: linear-gradient(135deg, #10B981 0%, #059669 100%);
                        color: white;
                        padding: 30px 20px;
                        text-align: center;
                    }}
                    .header h2 {{
                        margin: 0;
                        font-size: 24px;
                        font-weight: 600;
                    }}
                    .content {{
                        padding: 40px 30px;
                    }}
                    .features {{
                        background-color: #f8fafc;
                        padding: 20px;
                        border-radius: 8px;
                        margin: 20px 0;
                        border-left: 4px solid #10B981;
                    }}
                    .features ul {{
                        margin: 0;
                        padding-left: 20px;
                    }}
                    .features li {{
                        margin-bottom: 8px;
                        color: #475569;
                    }}
                    .cta-button {{
                        display: inline-block;
                        padding: 16px 32px;
                        background: linear-gradient(135deg, #10B981 0%, #059669 100%);
                        color: white;
                        text-decoration: none;
                        border-radius: 8px;
                        font-weight: 600;
                        font-size: 16px;
                        text-align: center;
                        margin: 30px 0;
                        box-shadow: 0 4px 12px rgba(16, 185, 129, 0.3);
                    }}
                    .footer {{
                        background-color: #f8fafc;
                        padding: 20px 30px;
                        text-align: center;
                        color: #64748b;
                        font-size: 14px;
                        border-top: 1px solid #e2e8f0;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h2>🎉 Welcome to Our Portal, {userName}!</h2>
                    </div>
                    <div class='content'>
                        <p style='font-size: 18px; margin-bottom: 20px;'>Your account has been activated successfully!</p>
                        <p>You can now enjoy full access to our platform:</p>
                        
                        <div class='features'>
                            <ul>
                                <li>🔑 Access all premium features</li>
                                <li>👤 Customize your profile</li>
                                <li>🤝 Connect with others</li>
                                <li>🌟 Explore our services</li>
                            </ul>
                        </div>
                        
                        <div style='text-align: center;'>
                            <a href='https://yourapp.com/login' class='cta-button'>🚀 Go to Dashboard</a>
                        </div>
                        
                        <p style='color: #64748b; margin-top: 30px;'>If you have any questions, feel free to contact our support team.</p>
                    </div>
                    <div class='footer'>
                        <p>Thank you for choosing our platform! 🌟</p>
                        <p>Your Company Name • Secure & Reliable</p>
                    </div>
                </div>
            </body>
            </html>
        ";

    public static string WelcomeText(string userName) =>
        $@"🎉 Welcome to Our Portal!

Hi {userName},

Your account has been activated successfully! You can now:
🔑 Access all features
👤 Customize your profile
🤝 Connect with others
🌟 Explore our services

Login at: https://yourapp.com/login

If you have any questions, feel free to contact our support team.

Thank you for choosing our platform!";


    // Password Reset Templates
    public static string PasswordResetHtml(string resetUrl) =>
        $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>Reset Your Password</title>
                <style>
                    body {{
                        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                        margin: 0;
                        padding: 20px;
                        color: #334155;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 0 auto;
                        background-color: #ffffff;
                        border-radius: 16px;
                        overflow: hidden;
                        box-shadow: 0 10px 25px rgba(0,0,0,0.1);
                    }}
                    .header {{
                        background: linear-gradient(135deg, #DC2626 0%, #B91C1C 100%);
                        color: white;
                        padding: 30px 20px;
                        text-align: center;
                    }}
                    .header h2 {{
                        margin: 0;
                        font-size: 24px;
                        font-weight: 600;
                    }}
                    .content {{
                        padding: 40px 30px;
                    }}
                    .cta-button {{
                        display: inline-block;
                        padding: 16px 32px;
                        background: linear-gradient(135deg, #DC2626 0%, #B91C1C 100%);
                        color: white;
                        text-decoration: none;
                        border-radius: 8px;
                        font-weight: 600;
                        font-size: 16px;
                        text-align: center;
                        margin: 30px 0;
                        box-shadow: 0 4px 12px rgba(220, 38, 38, 0.3);
                    }}
                    .url-display {{
                        background-color: #f8fafc;
                        padding: 15px;
                        border-radius: 8px;
                        border: 1px solid #e2e8f0;
                        font-family: 'Courier New', monospace;
                        font-size: 14px;
                        word-break: break-all;
                        margin: 20px 0;
                    }}
                    .expiry {{
                        color: #dc2626;
                        font-weight: 500;
                        margin: 20px 0;
                    }}
                    .footer {{
                        background-color: #f8fafc;
                        padding: 20px 30px;
                        text-align: center;
                        color: #64748b;
                        font-size: 14px;
                        border-top: 1px solid #e2e8f0;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h2>🔒 Reset Your Password</h2>
                    </div>
                    <div class='content'>
                        <p style='font-size: 18px; margin-bottom: 20px;'>We received a request to reset your password.</p>
                        <p>Click the button below to create a new password:</p>
                        
                        <div style='text-align: center;'>
                            <a href='{resetUrl}' class='cta-button'>🔑 Reset Password</a>
                        </div>
                        
                        <p>If the button doesn't work, copy and paste this link:</p>
                        <div class='url-display'>{resetUrl}</div>
                        
                        <p class='expiry'>⏰ This link will expire in 1 hour</p>
                    </div>
                    <div class='footer'>
                        <p>If you didn't request a password reset, please ignore this email or contact support if you have concerns.</p>
                        <p>Secure & Protected • Your Company Name</p>
                    </div>
                </div>
            </body>
            </html>
        ";

    public static string PasswordResetText(string resetUrl) =>
        $@"
🔒 Reset Your Password

We received a request to reset your password.

Reset your password by opening this link:
{resetUrl}

⏰ This link expires in 1 hour.

If you didn't request a password reset, please ignore this email.";


    // Password Changed Confirmation
    public static string PasswordChangedHtml(string userName) =>
        $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>Password Changed Successfully</title>
                <style>
                    body {{
                        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                        margin: 0;
                        padding: 20px;
                        color: #334155;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 0 auto;
                        background-color: #ffffff;
                        border-radius: 16px;
                        overflow: hidden;
                        box-shadow: 0 10px 25px rgba(0,0,0,0.1);
                    }}
                    .header {{
                        background: linear-gradient(135deg, #10B981 0%, #059669 100%);
                        color: white;
                        padding: 30px 20px;
                        text-align: center;
                    }}
                    .header h2 {{
                        margin: 0;
                        font-size: 24px;
                        font-weight: 600;
                    }}
                    .content {{
                        padding: 40px 30px;
                        text-align: center;
                    }}
                    .success-icon {{
                        font-size: 48px;
                        margin-bottom: 20px;
                    }}
                    .warning {{
                        color: #dc2626;
                        font-weight: 500;
                        margin: 20px 0;
                    }}
                    .cta-button {{
                        display: inline-block;
                        padding: 12px 24px;
                        background: linear-gradient(135deg, #6B7280 0%, #4B5563 100%);
                        color: white;
                        text-decoration: none;
                        border-radius: 8px;
                        font-weight: 600;
                        font-size: 14px;
                        margin: 30px 0;
                        box-shadow: 0 4px 12px rgba(107, 114, 128, 0.3);
                    }}
                    .footer {{
                        background-color: #f8fafc;
                        padding: 20px 30px;
                        text-align: center;
                        color: #64748b;
                        font-size: 14px;
                        border-top: 1px solid #e2e8f0;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h2>✅ Password Changed Successfully</h2>
                    </div>
                    <div class='content'>
                        <div class='success-icon'>🔒</div>
                        <p style='font-size: 18px; margin-bottom: 20px;'>Hi {userName},</p>
                        <p>Your password has been changed successfully.</p>
                        <p class='warning'>If you didn't make this change, please contact our support team immediately.</p>
                        
                        <a href='https://yourapp.com/support' class='cta-button'>📞 Contact Support</a>
                    </div>
                    <div class='footer'>
                        <p>Secure & Protected • Your Company Name</p>
                    </div>
                </div>
            </body>
            </html>
        ";

    public static string PasswordChangedText(string userName) =>
        $@"
✅ Password Changed Successfully

Hi {userName},

Your password has been changed successfully.

If you didn't make this change, please contact our support team immediately.";
}