function setReportHeight() {
    document.querySelector("#reportContainer").style.height = (window).innerHeight - document.querySelector("header").offsetHeight - 50  + "px";
    //document.querySelector("#reportContainer").css("height", ((window).innerHeight - document.querySelector("header").offsetHeight - /*document.querySelector("footer").height*/ 1024 /*- document.querySelector(".menu-hor-body").height - 20*/) + "px");
}

function loadPowerBI(accessToken, embedURL, reportId) {

    console.log(`accessToken:${accessToken}, embedURL: ${embedURL}, reportId ${reportId}`);

    var accessToken = accessToken;

    if (!accessToken || accessToken == "") {
        return;
    }

    var embedUrl = embedURL;
    var reportId = reportId;

    var config = {
        type: 'report',
        accessToken: accessToken,
        embedUrl: embedUrl,
        id: reportId,
        settings: {
            filterPaneEnabled: false,
            navContentPaneEnabled: true
        }
    };

    var reportContainer = document.querySelector("#reportContainer");
    var report = powerbi.embed(reportContainer, config);

    report.on("loaded", function () {
        console.log("Loaded");
        report.off("loaded");
    });

    report.on("rendered", function () {
        console.log("Rendered");
        report.off("rendered");
    });

    setReportHeight();
    $(window).resize(setReportHeight);
    
    document.querySelector("#reportFullScreen").click(function () {
        document.querySelector("#reportContainer").requestFullscreen();
    });
}