var key = CryptoJS.enc.Utf8.parse('8080808080808080');
var iv = CryptoJS.enc.Utf8.parse('8080808080808080');
function MREncryt(passedparam) {

    var esd = btoa(passedparam);
    var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(esd), key,
        {
            keySize: 128 / 8,
            iv: iv,
            mode: CryptoJS.mode.CBC,
            padding: CryptoJS.pad.Pkcs7
        });

    var replaced = encryptedpassword.toString().replace(' ', '+');
    return replaced;
}