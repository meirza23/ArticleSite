$(function () {

    // --- Yıllık makale grafiği ---
    const chartEl = document.querySelector("#customTotalRevenueChart");

    if (chartEl !== null) {
        $.ajax({
            type: "GET",
            url: app.Urls.yearlyArticlesUrl,
            dataType: "json",
            success: function (counts) {
                renderYearlyArticleChart(chartEl, counts);
            },
            error: function (xhr) {
                console.error("Grafik verisi alınamadı. (" + xhr.status + ")");
            }
        });
    }

    // --- Sayaç kartları ---
    loadCount("#totalArticleCount", app.Urls.totalArticleCountUrl);
    loadCount("#totalCategoryCount", app.Urls.totalCategoryCountUrl);
});

function loadCount(selector, url) {

    const element = document.querySelector(selector);
    if (element === null) return;

    $.ajax({
        type: "GET",
        url: url,
        dataType: "json",
        success: function (count) {
            element.textContent = count;
        },
        error: function () {
            element.textContent = "-";
        }
    });
}

function renderYearlyArticleChart(element, counts) {

    const axisColor = config.colors.axisColor;

    const options = {
        series: [{
            name: "Makale",
            data: counts
        }],

        chart: {
            height: 320,
            type: "bar",
            toolbar: { show: false }
        },

        plotOptions: {
            bar: {
                columnWidth: "45%",
                borderRadius: 8
            }
        },

        colors: [config.colors.primary],

        dataLabels: { enabled: false },

        legend: { show: false },

        grid: {
            borderColor: config.colors.borderColor,
            padding: { left: 10, right: 10 }
        },

        xaxis: {
            categories: ["Oca", "Şub", "Mar", "Nis", "May", "Haz",
                "Tem", "Ağu", "Eyl", "Eki", "Kas", "Ara"],
            labels: {
                style: { fontSize: "12px", colors: axisColor }
            },
            axisTicks: { show: false },
            axisBorder: { show: false }
        },

        yaxis: {
            labels: {
                style: { fontSize: "13px", colors: axisColor }
            }
        },

        responsive: [{
            breakpoint: 768,
            options: {
                plotOptions: { bar: { columnWidth: "55%" } }
            }
        }]
    };

    new ApexCharts(element, options).render();
}