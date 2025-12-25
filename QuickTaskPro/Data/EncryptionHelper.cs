using System;
using System.Security.Cryptography;
using System.Text;

namespace QuickTaskPro.Data
{
    /// <summary>
    /// 使用 Windows DPAPI 进行密码加密和解密
    /// </summary>
    public static class EncryptionHelper
    {
        /// <summary>
        /// 使用 DPAPI 加密明文字符串
        /// </summary>
        /// <param name="plainText">待加密的明文</param>
        /// <returns>Base64 编码的加密字符串</returns>
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            try
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = ProtectedData.Protect(
                    plainBytes,
                    null,
                    DataProtectionScope.CurrentUser
                );
                return Convert.ToBase64String(encryptedBytes);
            }
            catch (Exception ex)
            {
                throw new Exception("加密失败: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// 使用 DPAPI 解密密文字符串
        /// </summary>
        /// <param name="cipherText">Base64 编码的加密字符串</param>
        /// <returns>解密后的明文</returns>
        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return string.Empty;

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(cipherText);
                byte[] plainBytes = ProtectedData.Unprotect(
                    encryptedBytes,
                    null,
                    DataProtectionScope.CurrentUser
                );
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex)
            {
                throw new Exception("解密失败: " + ex.Message, ex);
            }
        }
    }
}
