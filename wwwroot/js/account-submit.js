$(function () {
    const forms = $("form[data-prevent-double-submit]");

    forms.on("submit", function (event) {
        if (event.isDefaultPrevented()) {
            return;
        }

        const form = $(this);
        if (form.data("submitting")) {
            event.preventDefault();
            return;
        }

        form.data("submitting", true);
        form.find(":submit").prop("disabled", true);
    });

    $(window).on("pageshow", function () {
        forms.removeData("submitting");
        forms.find(":submit").prop("disabled", false);
    });
});
