const getCoordinatesInput = () => {
    return document.getElementById("Coordinates");
}

getCoordinatesInput().addEventListener("keypress", onPress);
getCoordinatesInput().addEventListener("keyup", onUp);
getCoordinatesInput().addEventListener("input", onChange);

function onPress(e) {
    var theEvent = e || window.event;

    // Handle paste
    if (theEvent.type === 'paste') {
        key = event.clipboardData.getData('text/plain');
    } else {
        // Handle key press
        var key = theEvent.keyCode || theEvent.which;
        key = String.fromCharCode(key);
    }

    //No se permite mas de un espacio
    if (e.keyCode == 32) {
        var count = 0;
        var values = getCoordinatesInput().value.split('')
        values.forEach(function (value) {
            if (value == " ") {
                count++;
            }
        });

        if (count > 0)
            theEvent.preventDefault()
    }

    getCoordinatesInput().value = getCoordinatesInput().value.replaceAll(".", ",")

    var regex = /^[-.,0-9\s]+$/g;
    if (!regex.test(key)) {
        theEvent.returnValue = false;
        if (theEvent.preventDefault) theEvent.preventDefault();

    }

    //var coord = document.getElementById("Coordinates").value.split(' ');
    //var latitud = coord[0];
    //var longitud = coord[1];
    //console.log(latitud.substring(0, 1) + ";" + latitud.toString().substring(1, latitud.length));

    ////latitud = latitud.substring(0, 0) + latitud.toString().substring(1, latitud.length).replaceAll('-', '');

    //document.getElementById("Coordinates").value = latitud;

}

function onUp(e) {


    document.getElementById("Coordinates").value = document.getElementById("Coordinates").value.replaceAll(".", ",")


    var coord = document.getElementById("Coordinates").value.split(' ');
    var latitud = coord[0];
    var longitud = coord[1];
    console.log(latitud.substring(0, 1) + ";" + latitud.toString().substring(1, latitud.length));
    console.log("long " + longitud);
    latitud = latitud.substring(0, 1) + latitud.toString().substring(1, latitud.length).replaceAll('-', '');

    if (longitud != undefined)
        longitud = " " + longitud.substring(0, 1) + longitud.toString().substring(1, longitud.length).replaceAll('-', '');
    else
        longitud = "";

    document.getElementById("Coordinates").value = latitud.toString() + longitud.toString();

}

function onChange(e) {

    console.log("mod");
    document.getElementById("Coordinates").value = document.getElementById("Coordinates").value.replace(/[^\d,.-\s]/g, '');
    

}