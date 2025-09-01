const CONST_COOKIE = ".AspNetCore.Culture";


function setCookie(name, value) {
    window.document.cookie = name + "=" + value;
}

function setCulture(value) {

    var newCookie = "c%3Des%7Cuic%3D" + value;

    var cookie = getCookie(CONST_COOKIE);
    if (cookie == null || cookie != newCookie) {

        setCookie(CONST_COOKIE, newCookie);
        return true;
    }
    else {
        return false;
    }
}

function emptyCulture() {
    setCookie(CONST_COOKIE, "");
}

function getCookie(name) {

    var cookie = "";
    var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
    if (match)
        cookie = match[2];

    console.log(cookie);

    return cookie;
}