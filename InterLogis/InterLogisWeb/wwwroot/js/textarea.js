
var keywords = []

const getTextArea = () =>
{
    return document.getElementsByClassName("div-textarea")[0];
}

function setKeywords(str){
    console.log(keywords);
    keywords.push(str);
    
}

//document.addEventListener("keydown", onInput);
document.addEventListener("keyup", onKey);
function onBlurInicilized() {
    getTextArea().addEventListener("blur", onBlur);
    getTextArea().addEventListener("focus", onFocus);
}

function onFocus() {
    unremark();
}

function onBlur() {
    remark();
}

function onKey(e) {
    setValue(getTextArea().innerText.replace(/[\s]+/g, " ").trim());
}

//var keywords = ["{ORDER}", "{PRICE}", "{FIRSTNAME}", "{LASTNAME}", "{STORE}"];

// Keyup event
function onInput(e) {

    
    if (e.keyCode == 32) {
        remark();
        trimSpans();
        var child = getTextArea().children;
        var range = document.createRange();
        var sel = window.getSelection();
        range.setStart(child[child.length - 1], 1);
        range.collapse(true);
        sel.removeAllRanges();
        sel.addRange(range);
        getTextArea().focus();
    }
    
};

function setInnerText(str) {

    getTextArea().innerText = str;
    setValue(str);
    remark();
}

function remark() {

    var newHTML = "";
    // Loop through words
    getTextArea().innerText.replace(/[\s]+/g, " ").trim().split(" ").forEach(function (val) {
        // If word is statement
        val.replace("", " ");
        if (keywords.indexOf(val.trim().toUpperCase().replace(",", "").replace(".", "")) > -1)
            newHTML += "<span style='color:#ad1b1b;font-weight: bold;'>" + val + "&nbsp;</span>";
        else
            newHTML += "<span>" + val + "&nbsp;</span>";
    });
    getTextArea().innerHTML = newHTML + "<span>&nbsp;</span>";

    
}

function unremark() {

    var newHTML = "";
    // Loop through words
    getTextArea().innerText.replace(/[\s]+/g, " ").trim().split(" ").forEach(function (val) {
        // If word is statement
        val.replace("", " ");
            newHTML += "<span>" + val + "&nbsp;</span>";
    });
    getTextArea().innerHTML = newHTML;
}

function trimSpans() {

    var child = getTextArea().children;
    for (var i = 0; i < child.length; i++) {
        child[i].innerHTML = child[i].innerHTML.replace("&nbsp; ", '&nbsp;').replace("&nbsp;&nbsp;", '&nbsp;');
    }
}

function setValue(str) {

    getTextArea().dataset.textvalue = str;;
}

function getValue() {
    return document.getElementsByClassName("div-textarea")[0].dataset.textvalue;
}

function addKeyword(str) {
    getTextArea().innerText += str;
    getTextArea().blur();
    remark();
}