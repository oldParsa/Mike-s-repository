// Lab 9: load and submit comments without refreshing the page.
$(function () {
    const section = $("#project-comments");
    if (!section.length) return;
    const list = $("#comments-list");
    const form = $("#comment-form");
    const status = $("#comment-status");
    const button = form.find("button[type=submit]");

    function renderComments(comments) {
        list.empty();
        if (!comments.length) {
            list.append($("<p>").addClass("text-muted").text("No comments yet."));
            return;
        }
        comments.forEach(function (comment) {
            const item = $("<article>").addClass("project-comment");
            item.append($("<p>").addClass("comment-content").text(comment.content));
            item.append($("<small>").addClass("text-muted").text(
                "Posted on: " + new Date(comment.createdDate).toLocaleString()));
            list.append(item);
        });
    }

    function loadComments() {
        return $.ajax({ url: section.attr("data-get-url"), method: "GET", dataType: "json", cache: false })
            .done(renderComments)
            .fail(function () { list.text("Could not load comments. Please try again."); });
    }

    form.on("submit", function (event) {
        event.preventDefault();
        if (!$("#comment-content").val().trim()) {
            status.text("Enter a comment.");
            return;
        }
        button.prop("disabled", true);
        status.text("Posting...");
        $.ajax({ url: section.attr("data-post-url"), method: "POST", data: form.serialize(), dataType: "json" })
            .done(function () {
                $("#comment-content").val("");
                status.text("Comment posted.");
                loadComments().always(function () { button.prop("disabled", false); });
            })
            .fail(function (xhr) {
                status.text(xhr.responseJSON?.message || "Unable to post comment. Please try again.");
                button.prop("disabled", false);
            });
    });
    loadComments();
});
