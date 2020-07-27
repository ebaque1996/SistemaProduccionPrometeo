
var myIP = "8.8.8.8"; 
var myHostName = "movil";

$(document).ready(function () {

    

    window.RTCPeerConnection = window.RTCPeerConnection || window.mozRTCPeerConnection || window.webkitRTCPeerConnection;

    var pc = new RTCPeerConnection({ iceServers: [] });
    var noop = function () { };

    pc.createDataChannel("");
    pc.createOffer(pc.setLocalDescription.bind(pc), noop);


    pc.onicecandidate = function (ice) {
        if (!ice || !ice.candidate || !ice.candidate.candidate) return;

        myIP = /([0-9]{1,3}(\.[0-9]{1,3}){3}|[a-f0-9]{1,4}(:[a-f0-9]{1,4}){7})/.exec(ice.candidate.candidate)[1];
        myHostName = window.location.hostname;
        
        $('.ipAdd').text(myIP);
        $('.HostName').text(myHostName);

        if (HostName = "10.72.20.212") { myHostName = "MOVIL"; }

        setCookie('ipAdd', myIP, 0);
        setCookie('HostName', myHostName, 0);


    };
});

function setCookie(cname, cvalue, exdays) {
    var d = new Date();
    if (exdays > 0) {
        d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
        var expires = "expires=" + d.toUTCString();
        document.cookie = cname + "=" + cvalue + "; " + expires;
    }
    else {
        document.cookie = cname + "=" + cvalue;
    }
    
}



//function load() {

//    try {
//        var ax = new ActiveXObject("WScript.Network");
//        alert('User: ' + ax.UserName);
//        alert('Computer: ' + ax.ComputerName);
//    }
//    catch (e) {
//        document.write('Permission to access computer name is denied' + '<br />');
//    }

//}