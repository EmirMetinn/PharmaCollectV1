const connection = new signalR.HubConnectionBuilder()
    .withUrl("/bildirimHub")
    .build();

connection.on("YeniBildirim", function (mesaj) {
    alert("📢 Yeni Bildirim: " + mesaj);
});

connection.start().catch(function (err) {
    return console.error(err.toString());
});
