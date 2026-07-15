using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace RNCryptor;

public class Encryptor : Cryptor
{
	private Schema defaultSchemaVersion = Schema.V2;

	public string Encrypt(string plaintext, string password)
	{
		return Encrypt(plaintext, password, defaultSchemaVersion);
	}

	public string Encrypt(string plaintext, string password, Schema schemaVersion)
	{
		configureSettings(schemaVersion);
		byte[] bytes = base.TextEncoding.GetBytes(plaintext);
		PayloadComponents payloadComponents = new PayloadComponents
		{
			schema = new byte[1] { (byte)schemaVersion },
			options = new byte[1] { (byte)options },
			salt = generateRandomBytes(8),
			hmacSalt = generateRandomBytes(8),
			iv = generateRandomBytes(16)
		};
		PayloadComponents components = payloadComponents;
		byte[] key = generateKey(components.salt, password);
		switch (aesMode)
		{
		case AesMode.CTR:
			components.ciphertext = encryptAesCtrLittleEndianNoPadding(bytes, key, components.iv);
			break;
		case AesMode.CBC:
			components.ciphertext = encryptAesCbcPkcs7(bytes, key, components.iv);
			break;
		}
		components.hmac = generateHmac(components, password);
		List<byte> list = new List<byte>();
		list.AddRange(assembleHeader(components));
		list.AddRange(components.ciphertext);
		list.AddRange(components.hmac);
		return Convert.ToBase64String(list.ToArray());
	}

	private byte[] encryptAesCbcPkcs7(byte[] plaintext, byte[] key, byte[] iv)
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		ICryptoTransform transform = aes.CreateEncryptor(key, iv);
		using MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
		{
			cryptoStream.Write(plaintext, 0, plaintext.Length);
		}
		return memoryStream.ToArray();
	}

	private byte[] generateRandomBytes(int length)
	{
		byte[] array = new byte[length];
		new RNGCryptoServiceProvider().GetBytes(array);
		return array;
	}
}
