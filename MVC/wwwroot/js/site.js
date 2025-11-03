// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.




document.getElementById("changeQuantity").onchange = () => {
    //tıklanan input'un değerini al.
    var inputValue = document.getElementById("changeQuantity").value;
    alert(inputValue)

    //fetch: client tarafından server tarafına bir takım verileri ya da talepleri göndermek isteidğimizde kullandığımız bir fonksiyondur.
    fetch("/Cart/UpdateQuantity/1")
        .then(console.log("işlem tamamlandı!"))

        //todo: yukarıdaki işlem API konusu tamamlandıktan sonra güncellenecek.
}