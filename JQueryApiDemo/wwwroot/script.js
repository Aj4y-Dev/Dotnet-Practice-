$(document).ready(function () {
  // Load users using AJAX GET
  function loadUsers() {
    $.ajax({
      url: "/api/users",
      type: "GET",
      dataType: "json",

      success: function (users) {
        $("#userList").empty();

        if (users.length === 0) {
          $("#userList").text("No users found.");
          return;
        }

        users.forEach(function (user) {
          const card = $("<div>").addClass("user-card");

          $("<h3>").text(user.name).appendTo(card);

          $("<p>")
            .text("Email: " + user.email)
            .appendTo(card);

          $("<p>")
            .text("Phone: " + user.phone)
            .appendTo(card);

          $("#userList").append(card);
        });
      },

      error: function () {
        $("#message").text("Unable to load users.");
      },
    });
  }

  // Button click event
  $("#loadUsers").click(function () {
    loadUsers();
  });

  // Form submission
  $("#userForm").submit(function (event) {
    event.preventDefault();

    // Read input values
    const name = $("#name").val().trim();
    const email = $("#email").val().trim();
    const password = $("#password").val();
    const phone = $("#phone").val().trim();

    // Client-side validation
    if (!name || !email || !password || !phone) {
      $("#message").text("All fields are required.");
      return;
    }

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailPattern.test(email)) {
      $("#message").text("Please enter a valid email.");
      return;
    }

    const passwordPattern = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$/;

    if (!passwordPattern.test(password)) {
      $("#message").text(
        "Password must contain 8 characters, uppercase, lowercase and a number.",
      );
      return;
    }

    const phonePattern = /^\d{10}$/;

    if (!phonePattern.test(phone)) {
      $("#message").text("Phone number must contain 10 digits.");
      return;
    }

    // AJAX POST request
    $.ajax({
      url: "/api/users",
      type: "POST",

      contentType: "application/json",

      data: JSON.stringify({
        name: name,
        email: email,
        password: password,
        phone: phone,
      }),

      success: function (response) {
        $("#message").text("User added successfully!");

        $("#userForm")[0].reset();

        // Refresh displayed users without
        // refreshing the entire page
        loadUsers();
      },

      error: function (xhr) {
        let errorMessage = "Something went wrong.";

        if (xhr.responseJSON && xhr.responseJSON.message) {
          errorMessage = xhr.responseJSON.message;
        } else if (xhr.status === 400) {
          errorMessage = "Please check the submitted information.";
        }

        $("#message").text(errorMessage);
      },
    });
  });

  // Load users automatically when page opens
  loadUsers();
});
