$(document).ready(function () {
    // notification nav
    $('.openRightNav').click(function () {
        var nav_direction;
        var htmlDirection = $('html').attr('dir');
        if(htmlDirection == 'rtl'){
            nav_direction = 'margin-left';
        }else{
            nav_direction = 'margin-right';
        }
        if ($(this).hasClass('isActiveNav')){
            closeNav(nav_direction);
            $(this).removeClass('isActiveNav');
        }else{
            openNav(nav_direction);
            $(this).addClass('isActiveNav');
        }
    });
    function openNav(direction) {
        $("#mySidenav").width('250px');
        $("#main").css(direction, '250px');
    }
    function closeNav(direction) {
        $("#mySidenav").width('0px');
        $("#main").css(direction, '0');
    }
    $('.user-profile').click(function () {
        $('.openRightNav').removeClass('isActiveNav');
        closeNav();
    });
    //////////////////

    // change language on click
    /*$('.changeLang').click(function () {
       var html = $('html');
        var langWord;
        var lang;
        var htmlDir = html.attr('dir');
        if(htmlDir  == 'rtl'){
            if(html.hasClass('rtl')){
                html.removeClass('rtl');
            }
            htmlDir = 'ltr';
            lang = 'en';
            langWord = 'Arabic';
        } else{
            lang = 'ar';
            langWord = 'English';
            html.addClass('rtl');
            htmlDir = 'rtl';
        }
        html.attr('dir', htmlDir);
        html.attr('lang', lang);
        $(this).html(langWord);
    });*/
    /////////////

    // line chart
    if ($('#lineChart').length ){
        var ctx = document.getElementById("lineChart");
        var lineChart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: ["January", "February", "March", "April", "May", "June", "July"],
                datasets: [{
                    label: "My First dataset",
                    backgroundColor: "rgba(38, 185, 154, 0.31)",
                    borderColor: "rgba(38, 185, 154, 0.7)",
                    pointBorderColor: "rgba(38, 185, 154, 0.7)",
                    pointBackgroundColor: "rgba(38, 185, 154, 0.7)",
                    pointHoverBackgroundColor: "#fff",
                    pointHoverBorderColor: "rgba(220,220,220,1)",
                    pointBorderWidth: 1,
                    data: [31, 74, 6, 39, 20, 85, 7]
                }, {
                    label: "My Second dataset",
                    backgroundColor: "rgba(3, 88, 106, 0.3)",
                    borderColor: "rgba(3, 88, 106, 0.70)",
                    pointBorderColor: "rgba(3, 88, 106, 0.70)",
                    pointBackgroundColor: "rgba(3, 88, 106, 0.70)",
                    pointHoverBackgroundColor: "#fff",
                    pointHoverBorderColor: "rgba(151,187,205,1)",
                    pointBorderWidth: 1,
                    data: [82, 23, 66, 9, 99, 4, 2]
                }]
            },
            options: {
                scales: {
                    yAxes:[{
                        id: 'My Second dataset',
                        position: 'right'
                    }]
                }
            }
        });
    }
    //////////////////
});
