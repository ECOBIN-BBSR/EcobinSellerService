using System;
using System.Net;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Infrastructure.Email.Templates;

public static class UserStatusEmailTemplate
{
    public static string Generate(
        string userName,
        UserStatus previousStatus,
        UserStatus newStatus)
    {
        return $@"
            <!DOCTYPE html>
            <html>
            <body style='
                font-family: Arial, sans-serif;
                color: #333;
                background-color: #f5f7f5;
                padding: 20px;
            '>

                <div style='
                    max-width: 600px;
                    margin: auto;
                    background-color: #ffffff;
                    padding: 30px;
                    border-radius: 10px;
                '>

                    <h2 style='color: #16a34a;'>
                        Ecobin Account Update
                    </h2>

                    <p>
                        Hello {WebUtility.HtmlEncode(userName)},
                    </p>

                    <p>
                        Your Ecobin account status has been updated.
                    </p>

                    <div style='
                        background-color: #f0fdf4;
                        padding: 15px;
                        border-radius: 8px;
                        margin: 20px 0;
                    '>

                        <p>
                            <strong>Previous Status:</strong>
                            {previousStatus}
                        </p>

                        <p>
                            <strong>New Status:</strong>
                            {newStatus}
                        </p>

                    </div>

                    <p>
                        If you have any questions, please contact our support team.
                    </p>

                    <p>
                        Regards,<br/>
                        <strong>Ecobin Team</strong>
                    </p>

                </div>

            </body>
            </html>";
    }
}
