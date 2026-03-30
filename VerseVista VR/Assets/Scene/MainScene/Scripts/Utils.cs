using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class Utils : MonoBehaviour
{
    public static string ExtractAndDecodeFieldFromJson(string jsonResponse, string field)
    {
        // 使用正则表达式匹配指定字段的内容
        string pattern = $"\"{field}\":\\s*\"((?:\\\\\"|[^\"])*)\"";
        Regex regex = new Regex(pattern);
        Match match = regex.Match(jsonResponse);

        if (match.Success)
        {
            // 获取匹配到的字段内容，并将Unicode转义序列转换为字符
            string textWithEscapes = match.Groups[1].Value;
            string decodedText = DecodeUnicodeEscapeSequences(textWithEscapes);
            return decodedText;
        }
        else
        {
            throw new Exception($"No '{field}' field found in JSON response.");
        }
    }

    // 将字符串中的Unicode转义序列转换为字符
    private static string DecodeUnicodeEscapeSequences(string input)
    {
        return Regex.Replace(input, @"\\u([0-9A-Fa-f]{4})", match =>
        {
            return ((char)int.Parse(match.Groups[1].Value, System.Globalization.NumberStyles.HexNumber)).ToString();
        });
    }

}
