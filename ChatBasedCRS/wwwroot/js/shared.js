var showToastr = function (type, message) {
    toastr.options = {
        closeButton: true,
        progressBar: true,
        positionClass: "toast-top-right",
        timeOut: 3000
    };
    switch (type) {
        case "success":
            toastr.success(message);
            break;
        case "error":
            toastr.error(message);
            break;
        case "warning":
            toastr.warning(message);
            break;
        case "info":
            toastr.info(message);
            break;
        default:
            toastr.info(message);
    }
}

function showMessage(title, message, type) {
    if (!message) return;

    switch (type?.toLowerCase()) {
        case "success":
            toastr.success(message, title || "Success");
            break;

        case "error":
            toastr.error(message, title || "Error");
            break;

        case "warning":
            toastr.warning(message, title || "Warning");
            break;

        case "info":
            toastr.info(message, title || "Info");
            break;

        default:
            toastr.info(message, title || "Message");
            break;
    }
}


