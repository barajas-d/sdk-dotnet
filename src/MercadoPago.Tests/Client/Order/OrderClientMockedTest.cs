using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using HttpMethodNet = System.Net.Http.HttpMethod;
using MercadoPago.Client.Order;
using MercadoPago.Config;
using MercadoPago.Http;
using MercadoPago.Resource.Order;
using MercadoPago.Serialization;
using MercadoPago.Tests.Http;
using Newtonsoft.Json.Linq;
using Xunit;

namespace MercadoPago.Tests.Client.Order
{
    public class OrderClientMockedTest
    {
        [Fact]
        public void Serialize_CheckoutProOrderRequest_Success()
        {
            var serializer = new DefaultSerializer();
            var request = new OrderCreateRequest
            {
                Type = "online",
                TotalAmount = "500.00",
                ExternalReference = "ext_ref_manual_full_test",
                ProcessingMode = "manual",
                CaptureMode = "automatic",
                MarketplaceFee = "5.00",
                Description = "Travel package SAO-RIO with insurance",
                ExpirationTime = "P1D",
                Payer = new OrderPayerRequest
                {
                    Email = "buyer@mercadopago.com",
                    FirstName = "John",
                    LastName = "Smith",
                    Phone = new OrderPhoneRequest
                    {
                        AreaCode = "11",
                        Number = "999998888"
                    },
                    Identification = new OrderIdentificationRequest
                    {
                        Type = "CPF",
                        Number = "12345678909"
                    },
                    Address = new OrderAddressRequest
                    {
                        ZipCode = "01310-100",
                        StreetName = "Av. Paulista",
                        StreetNumber = "1000",
                        Neighborhood = "Bela Vista",
                        City = "São Paulo"
                    }
                },
                Shipment = new OrderShipmentRequest
                {
                    Mode = "custom",
                    LocalPickup = false,
                    Cost = "15.00",
                    FreeShipping = false,
                    FreeMethods = new List<OrderFreeMethodRequest>
                    {
                        new OrderFreeMethodRequest { Id = 73328 }
                    },
                    Address = new OrderAddressRequest
                    {
                        ZipCode = "01310-100",
                        StreetName = "Av. Paulista",
                        StreetNumber = "1000",
                        Floor = "3",
                        Apartment = "B",
                        Neighborhood = "Bela Vista",
                        City = "São Paulo"
                    }
                },
                Config = new OrderConfigRequest
                {
                    StatementDescriptor = "MYSTORE",
                    DefaultPaymentDueDate = "P1D",
                    Online = new OrderOnlineConfigRequest
                    {
                        AvailableFrom = "2026-01-01T00:00:00Z",
                        AllowedUserType = "account_only",
                        SuccessUrl = "https://example.com/success",
                        FailureUrl = "https://example.com/failure",
                        PendingUrl = "https://example.com/pending",
                        AutoReturn = "approved",
                        Tracks = new List<OrderTrackRequest>
                        {
                            new OrderTrackRequest
                            {
                                Type = "google_ad",
                                Values = new Dictionary<string, string>
                                {
                                    ["conversion_id"] = "21312312312123",
                                    ["conversion_label"] = "TEST"
                                }
                            }
                        }
                    },
                    PaymentMethod = new OrderPaymentMethodConfigRequest
                    {
                        MaxInstallments = 12,
                        NotAllowedIds = new List<string> { "amex" },
                        NotAllowedTypes = new List<string> { "ticket" },
                        Installments = new OrderInstallmentsRequest
                        {
                            InterestFree = new OrderInstallmentsInterestFreeRequest
                            {
                                Type = "range",
                                Values = new List<int> { 2, 6 }
                            }
                        }
                    }
                },
                Items = new List<OrderItemsRequest>
                {
                    new OrderItemsRequest
                    {
                        ExternalCode = "ITEM-001",
                        Title = "Flight SAO-RIO",
                        Description = "Round trip, economy class",
                        CategoryId = "travels",
                        PictureUrl = "https://example.com/img.jpg",
                        Quantity = 1,
                        UnitPrice = "450.00",
                        Type = "travel",
                        EventDate = "2027-01-15T00:00:00.000-03:00"
                    }
                },
                AdditionalInfo = new Dictionary<string, object>
                {
                    ["payer.registration_date"] = "2020-01-15T00:00:00.000-03:00",
                    ["payer.is_prime_user"] = true
                }
            };

            string rawJson = serializer.SerializeToJson(request);
            JObject json;
            using (var reader = new Newtonsoft.Json.JsonTextReader(new System.IO.StringReader(rawJson)))
            {
                reader.DateParseHandling = Newtonsoft.Json.DateParseHandling.None;
                json = JObject.Load(reader);
            }

            Assert.Equal("online", (string)json["type"]);
            Assert.Equal("manual", (string)json["processing_mode"]);
            Assert.Equal("automatic", (string)json["capture_mode"]);
            Assert.Equal("MYSTORE", (string)json["config"]["statement_descriptor"]);
            Assert.Equal("account_only", (string)json["config"]["online"]["allowed_user_type"]);
            Assert.Equal("approved", (string)json["config"]["online"]["auto_return"]);
            Assert.Equal("21312312312123", (string)json["config"]["online"]["tracks"][0]["values"]["conversion_id"]);
            Assert.Equal(12, (int)json["config"]["payment_method"]["max_installments"]);
            Assert.Equal("range", (string)json["config"]["payment_method"]["installments"]["interest_free"]["type"]);
            Assert.Equal("custom", (string)json["shipment"]["mode"]);
            Assert.Equal(73328, (int)json["shipment"]["free_methods"][0]["id"]);
            Assert.Equal("B", (string)json["shipment"]["address"]["apartment"]);
            Assert.Equal("2027-01-15T00:00:00.000-03:00", (string)json["items"][0]["event_date"]);
            Assert.True((bool)json["additional_info"]["payer.is_prime_user"]);
        }

        [Fact]
        public void Deserialize_CheckoutProOrderResponse_Success()
        {
            var serializer = new DefaultSerializer();
            const string response = @"{
                ""id"": ""ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9"",
                ""type"": ""online"",
                ""processing_mode"": ""manual"",
                ""external_reference"": ""parity-PREF-PM-01"",
                ""marketplace_fee"": ""10.00"",
                ""total_amount"": ""100.00"",
                ""checkout_url"": ""https://www.mercadopago.cl/checkout/v1/redirect?order_id=ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9"",
                ""expiration_time"": ""P1D"",
                ""country_code"": ""ARG"",
                ""user_id"": ""1858095454"",
                ""status"": ""created"",
                ""capture_mode"": ""automatic_async"",
                ""client_token"": ""eyJhbGciOiJSUzI1NiIs"",
                ""currency"": ""ARS"",
                ""created_date"": ""2026-05-21T13:10:56.845Z"",
                ""last_updated_date"": ""2026-05-21T13:10:56.845Z"",
                ""config"": {
                    ""online"": {
                        ""callback_url"": ""https://www.mercadopago.com.ar/"",
                        ""success_url"": ""https://www.mercadopago.com.ar/"",
                        ""pending_url"": ""https://www.mercadopago.com.ar/"",
                        ""failure_url"": ""https://www.mercadopago.com.ar/"",
                        ""available_from"": ""2026-05-16T18:32:00Z"",
                        ""auto_return"": ""approved"",
                        ""retries"": { ""allowed"": false }
                    },
                    ""payment_method"": {
                        ""max_installments"": 12,
                        ""not_allowed_ids"": [""amex""],
                        ""not_allowed_types"": [""ticket""],
                        ""installments"": {
                            ""interest_free"": { ""type"": ""range"", ""values"": [2, 6] }
                        }
                    }
                },
                ""shipment"": {
                    ""mode"": ""custom"",
                    ""local_pickup"": false,
                    ""cost"": ""15.00"",
                    ""free_shipping"": false,
                    ""free_methods"": [{ ""id"": 73328 }],
                    ""address"": { ""floor"": ""3"", ""apartment"": ""B"" }
                }
            }";

            MercadoPago.Resource.Order.Order order = serializer.DeserializeFromJson<MercadoPago.Resource.Order.Order>(response);

            Assert.Equal("ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9", order.Id);
            Assert.Equal("https://www.mercadopago.cl/checkout/v1/redirect?order_id=ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9", order.CheckoutUrl);
            Assert.Equal("eyJhbGciOiJSUzI1NiIs", order.ClientToken);
            Assert.Equal("approved", order.Config.Online.AutoReturn);
            Assert.False(order.Config.Online.Retries.Allowed.Value);
            Assert.Equal(12, order.Config.PaymentMethod.MaxInstallments.Value);
            Assert.Equal("amex", order.Config.PaymentMethod.NotAllowedIds[0]);
            Assert.Equal("range", order.Config.PaymentMethod.Installments.InterestFree.Type);
            Assert.Equal("custom", order.Shipment.Mode);
            Assert.Equal(73328, order.Shipment.FreeMethods[0].Id.Value);
            Assert.Equal("B", order.Shipment.Address.Apartment);
        }

        [Fact]
        public async Task Refund_CheckoutProUserId_Mocked()
        {
            var bodies = new List<JObject>();
            var keys = new List<string>();
            var client = RefundMockClient(bodies, keys);
            var request = new OrderRefundPaymentRequest { UserId = 1858095454L };

            Assert.Equal("refund-test", client.Refund("refund-test", request, RefundOptions("pro-sync")).Id);
            Assert.Equal("refund-test", (await client.RefundAsync("refund-test", request, RefundOptions("pro-async"))).Id);
            Assert.Equal("refund-test", client.Refund("refund-test", new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest { Id = "payment-1", Amount = "10.00" }
                }
            }, RefundOptions("pro-legacy")).Id);

            Assert.Equal(3, bodies.Count);
            Assert.Equal(new[] { "pro-sync", "pro-async", "pro-legacy" }, keys);
            for (int i = 0; i < 2; i++)
            {
                Assert.Equal(1858095454L, (long)bodies[i]["user_id"]);
                Assert.Single(bodies[i].Properties());
            }
            Assert.Null(bodies[2]["user_id"]);
            Assert.Null(bodies[2]["receiver_id"]);
            Assert.Equal("payment-1", (string)bodies[2]["transactions"][0]["id"]);
        }

        [Fact]
        public async Task Refund_SplitReceiverId_Mocked()
        {
            var bodies = new List<JObject>();
            var keys = new List<string>();
            var client = RefundMockClient(bodies, keys);
            var request = new OrderRefundPaymentRequest { ReceiverId = "550e8400-e29b-41d4-a716-446655440001" };

            Assert.Equal("refund-test", client.Refund("refund-test", request, RefundOptions("split-sync")).Id);
            Assert.Equal("refund-test", (await client.RefundAsync("refund-test", request, RefundOptions("split-async"))).Id);
            Assert.Equal("refund-test", (await client.RefundAsync("refund-test", new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest { Id = "payment-2", Amount = "20.00" }
                }
            }, RefundOptions("split-legacy"))).Id);

            Assert.Equal(3, bodies.Count);
            Assert.Equal(new[] { "split-sync", "split-async", "split-legacy" }, keys);
            for (int i = 0; i < 2; i++)
            {
                Assert.Equal("550e8400-e29b-41d4-a716-446655440001", (string)bodies[i]["receiver_id"]);
                Assert.Single(bodies[i].Properties());
            }
            Assert.Null(bodies[2]["receiver_id"]);
            Assert.Null(bodies[2]["user_id"]);
            Assert.Equal("payment-2", (string)bodies[2]["transactions"][0]["id"]);
        }

        [Fact]
        public async Task Refund_PointQrQrCashOutAndWalletConnect_TransportPayloads()
        {
            var bodies = new List<JObject>();
            var keys = new List<string>();
            var client = RefundMockClient(bodies, keys);
            var point = new OrderRefundPaymentRequest { UserId = 1858095454L };
            var qr = new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest { Id = "qr-payment", Amount = "10.00" }
                }
            };
            var cashOut = new OrderRefundPaymentRequest();
            var wallet = new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest
                    {
                        Id = "wallet-payment", Amount = "20.00",
                        ReceiverId = "550e8400-e29b-41d4-a716-446655440001"
                    }
                }
            };
            var variants = new[] { point, qr, cashOut, wallet };
            var names = new[] { "point", "qr", "qr-ca", "wallet" };

            for (int i = 0; i < variants.Length; i++)
            {
                var sync = client.Refund("refund-test", variants[i], RefundOptions(names[i] + "-sync"));
                Assert.Equal("refund-test", sync.Id);
                Assert.Equal("refunded", sync.Status);
                var asyncResult = await client.RefundAsync(
                    "refund-test", variants[i], RefundOptions(names[i] + "-async"));
                Assert.Equal("refund-test", asyncResult.Id);
                Assert.Equal("refunded", asyncResult.Status);
            }

            Assert.Equal(new[]
            {
                "point-sync", "point-async", "qr-sync", "qr-async",
                "qr-ca-sync", "qr-ca-async", "wallet-sync", "wallet-async"
            }, keys);
            Assert.Equal(8, bodies.Count);
            for (int i = 0; i < 8; i += 2)
            {
                Assert.True(JToken.DeepEquals(bodies[i], bodies[i + 1]));
            }
            Assert.Equal(1858095454L, (long)bodies[0]["user_id"]);
            Assert.Single(bodies[0].Properties());
            Assert.Equal("qr-payment", (string)bodies[2]["transactions"][0]["id"]);
            Assert.Equal("10.00", (string)bodies[2]["transactions"][0]["amount"]);
            Assert.Equal(2, ((JObject)bodies[2]["transactions"][0]).Properties().Count());
            Assert.Single(bodies[2].Properties());
            Assert.Empty(bodies[4].Properties());
            Assert.Equal("wallet-payment", (string)bodies[6]["transactions"][0]["id"]);
            Assert.Equal("20.00", (string)bodies[6]["transactions"][0]["amount"]);
            Assert.Equal("550e8400-e29b-41d4-a716-446655440001",
                (string)bodies[6]["transactions"][0]["receiver_id"]);
            Assert.Equal(3, ((JObject)bodies[6]["transactions"][0]).Properties().Count());
            Assert.Single(bodies[6].Properties());
        }

        private static RequestOptions RefundOptions(string key)
        {
            var options = new RequestOptions
            {
                AccessToken = "mock-token",
                RetryStrategy = new DefaultRetryStrategy(0)
            };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, key);
            return options;
        }

        private static OrderClient RefundMockClient(List<JObject> bodies, List<string> keys)
        {
            var handler = new Moq.Mock<HttpMessageHandler>();
            Moq.Protected.ProtectedExtension.Protected(handler)
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((request, token) =>
                {
                    Assert.Equal(HttpMethodNet.Post, request.Method);
                    Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/refund-test/refund"), request.RequestUri);
                    keys.Add(Assert.Single(request.Headers.GetValues(Headers.IDEMPOTENCY_KEY)));
                    bodies.Add(JObject.Parse(request.Content.ReadAsStringAsync().GetAwaiter().GetResult()));
                })
                .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.Created)
                {
                    Content = new StringContent("{\"id\":\"refund-test\",\"status\":\"refunded\"}")
                });
            return new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());
        }

        [Fact]
        public void CreateEvent_Empty204_SendsStatusAndPerCallHeader()
        {
            var calls = new List<JObject>();
            var headers = new List<string>();
            var client = EventMockClient((request, token) =>
            {
                Assert.Equal(HttpMethodNet.Post, request.Method);
                Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/event-test/events"), request.RequestUri);
                headers.Add(Assert.Single(request.Headers.GetValues(Headers.IDEMPOTENCY_KEY)));
                calls.Add(JObject.Parse(request.Content.ReadAsStringAsync().GetAwaiter().GetResult()));
            });

            client.CreateEvent("event-test", new OrderEventRequest
            {
                Status = "processed",
                PaymentMethodId = "visa",
                PaymentMethodType = "credit_card",
                StatusDetail = "accredited"
            }, RefundOptions("event-sync"));

            Assert.Equal("event-sync", Assert.Single(headers));
            var body = Assert.Single(calls);
            Assert.Equal("processed", (string)body["status"]);
            Assert.Equal("visa", (string)body["payment_method_id"]);
            Assert.Equal("credit_card", (string)body["payment_method_type"]);
            Assert.Equal("accredited", (string)body["status_detail"]);
            Assert.Equal(4, body.Properties().Count());
        }

        [Fact]
        public async Task CreateEventAsync_Empty204_ForwardsCancellationAndOptions()
        {
            var calls = new List<JObject>();
            var headers = new List<string>();
            var tokens = new List<System.Threading.CancellationToken>();
            var client = EventMockClient((request, token) =>
            {
                Assert.Equal(HttpMethodNet.Post, request.Method);
                Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/event-test/events"), request.RequestUri);
                headers.Add(Assert.Single(request.Headers.GetValues(Headers.IDEMPOTENCY_KEY)));
                calls.Add(JObject.Parse(request.Content.ReadAsStringAsync().GetAwaiter().GetResult()));
                tokens.Add(token);
            });
            using (var cancellation = new System.Threading.CancellationTokenSource())
            {
                await client.CreateEventAsync("event-test", new OrderEventRequest
                {
                    Status = "failed",
                    PaymentMethodId = "master",
                    PaymentMethodType = "debit_card",
                    StatusDetail = "high_risk"
                }, RefundOptions("event-async"), cancellation.Token);
                Assert.Equal(cancellation.Token, Assert.Single(tokens));
            }

            Assert.Equal("event-async", Assert.Single(headers));
            var body = Assert.Single(calls);
            Assert.Equal("failed", (string)body["status"]);
            Assert.Equal("master", (string)body["payment_method_id"]);
            Assert.Equal("debit_card", (string)body["payment_method_type"]);
            Assert.Equal("high_risk", (string)body["status_detail"]);
            Assert.Equal(4, body.Properties().Count());
        }

        [Fact]
        public void CreateEvent_NullRequests_NeverReachTransport()
        {
            var handler = new Moq.Mock<HttpMessageHandler>(Moq.MockBehavior.Strict);
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());
            Assert.Throws<System.ArgumentNullException>(() => client.CreateEvent("event-test", null, RefundOptions("null-sync")));
            Assert.Throws<System.ArgumentNullException>(() => client.CreateEventAsync("event-test", null, RefundOptions("null-async")));
            handler.Protected().Verify("SendAsync", Moq.Times.Never(),
                Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>());
        }

        [Fact]
        public async Task CreateEventAsync_ApiFailure_PreservesStatus()
        {
            var calls = new List<JObject>();
            var client = EventMockClient((request, token) =>
            {
                Assert.Equal(HttpMethodNet.Post, request.Method);
                Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/event-test/events"), request.RequestUri);
                calls.Add(JObject.Parse(request.Content.ReadAsStringAsync().GetAwaiter().GetResult()));
            }, System.Net.HttpStatusCode.BadRequest);

            var error = await Assert.ThrowsAsync<MercadoPago.Error.MercadoPagoApiException>(() =>
                client.CreateEventAsync("event-test", new OrderEventRequest { Status = "expired" }, RefundOptions("event-error")));
            Assert.Equal(400, error.ApiResponse.StatusCode);
            Assert.Equal("expired", (string)Assert.Single(calls)["status"]);
        }

        private static OrderClient EventMockClient(
            System.Action<HttpRequestMessage, System.Threading.CancellationToken> capture,
            System.Net.HttpStatusCode status = System.Net.HttpStatusCode.NoContent)
        {
            var handler = new Moq.Mock<HttpMessageHandler>();
            Moq.Protected.ProtectedExtension.Protected(handler)
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((request, token) => capture(request, token))
                .ReturnsAsync(() => new HttpResponseMessage(status) { Content = new StringContent(string.Empty) });
            return new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());
        }

        [Fact]
        public async Task Create_QrAndQrCashOut_TransportJson_SyncAndAsync()
        {
            var bodies = new List<JObject>();
            var keys = new List<string>();
            var handler = new Moq.Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((message, token) =>
                {
                    Assert.Equal(HttpMethodNet.Post, message.Method);
                    Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), message.RequestUri);
                    keys.Add(Assert.Single(message.Headers.GetValues(Headers.IDEMPOTENCY_KEY)));
                    var raw = message.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using (var reader = new Newtonsoft.Json.JsonTextReader(new System.IO.StringReader(raw)))
                    {
                        reader.DateParseHandling = Newtonsoft.Json.DateParseHandling.None;
                        bodies.Add(JObject.Load(reader, new Newtonsoft.Json.Linq.JsonLoadSettings
                        {
                            DuplicatePropertyNameHandling = Newtonsoft.Json.Linq.DuplicatePropertyNameHandling.Error
                        }));
                    }
                })
                .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.Created)
                {
                    Content = new StringContent("{\"id\":\"qr-created\",\"type\":\"qr\"}")
                });
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());
            var qr = new OrderCreateRequest
            {
                Type = "qr", TotalAmount = "100.00", ExternalReference = "qr-test",
                Config = new OrderConfigRequest { Qr = new OrderQrConfigRequest { ExternalPosId = "POS-1", Mode = "dynamic" } },
                Discounts = new OrderDiscountsRequest
                {
                    PaymentMethods = new List<OrderDiscountPaymentMethodRequest>
                    {
                        new OrderDiscountPaymentMethodRequest { Type = "account_money", NewTotalAmount = "90.00" }
                    }
                },
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest> { new OrderPaymentRequest { Amount = "100.00" } }
                }
            };
            var cashOut = new OrderCreateRequest
            {
                Type = "qr", TotalAmount = "150.00", ExternalReference = "cash-out-test",
                Config = new OrderConfigRequest { Qr = new OrderQrConfigRequest { ExternalPosId = "POS-2", Mode = "hybrid" } },
                Discounts = new OrderDiscountsRequest
                {
                    PaymentMethods = new List<OrderDiscountPaymentMethodRequest>
                    {
                        new OrderDiscountPaymentMethodRequest { Type = "debit_card", NewTotalAmount = "140.00" }
                    }
                },
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest> { new OrderPaymentRequest { Amount = "100.00" } },
                    CashOuts = new List<OrderCashOutRequest>
                    {
                        new OrderCashOutRequest
                        {
                            Amount = "50.00",
                            AdditionalInfo = new OrderCashOutAdditionalInfoRequest
                            {
                                AgencyType = "AGTEC", BankServiceCode = "abc123", ExternalCashierId = 123445,
                                FixedAmount = true
                            }
                        }
                    }
                }
            };
            var online = new OrderCreateRequest
            {
                Type = "online", TotalAmount = "10.00", ExternalReference = "legacy-test",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest> { new OrderPaymentRequest { Amount = "10.00" } }
                }
            };

            Assert.Equal("qr-created", client.Create(qr, RefundOptions("qr-sync")).Id);
            Assert.Equal("qr-created", (await client.CreateAsync(qr, RefundOptions("qr-async"))).Id);
            Assert.Equal("qr-created", client.Create(cashOut, RefundOptions("cash-sync")).Id);
            Assert.Equal("qr-created", (await client.CreateAsync(cashOut, RefundOptions("cash-async"))).Id);
            Assert.Equal("qr-created", client.Create(online, RefundOptions("legacy-sync")).Id);
            Assert.Equal("qr-created", (await client.CreateAsync(online, RefundOptions("legacy-async"))).Id);
            Assert.Equal(new[] { "qr-sync", "qr-async", "cash-sync", "cash-async", "legacy-sync", "legacy-async" }, keys);
            Assert.Equal(6, bodies.Count);
            for (int i = 0; i < 4; i++)
            {
                Assert.Equal("qr", (string)bodies[i]["type"]);
                Assert.Equal(i < 2 ? "POS-1" : "POS-2", (string)bodies[i]["config"]["qr"]["external_pos_id"]);
                Assert.Equal(i < 2 ? "dynamic" : "hybrid", (string)bodies[i]["config"]["qr"]["mode"]);
                var discounts = Assert.IsType<JArray>(bodies[i]["discounts"]["payment_methods"]);
                var discount = Assert.IsType<JObject>(Assert.Single(discounts));
                Assert.Equal(i < 2 ? "account_money" : "debit_card", (string)discount["type"]);
                Assert.Equal(i < 2 ? "90.00" : "140.00", (string)discount["new_total_amount"]);
                Assert.Equal(2, discount.Properties().Count());
                Assert.Equal("100.00", (string)bodies[i]["transactions"]["payments"][0]["amount"]);
            }
            for (int i = 0; i < 2; i++)
            {
                Assert.Null(bodies[i]["transactions"]["cash_outs"]);
            }
            for (int i = 2; i < 4; i++)
            {
                var transactions = Assert.IsType<JObject>(bodies[i]["transactions"]);
                Assert.Single(transactions.Properties().Where(property => property.Name == "cash_outs"));
                var cashOuts = Assert.IsType<JArray>(transactions["cash_outs"]);
                var item = Assert.IsType<JObject>(Assert.Single(cashOuts));
                Assert.Equal("50.00", (string)item["amount"]);
                Assert.Equal(2, item.Properties().Count());
                Assert.Equal("AGTEC", (string)item["additional_info"]["agency_type"]);
                Assert.Equal("abc123", (string)item["additional_info"]["bank_service_code"]);
                Assert.Equal(123445L, (long)item["additional_info"]["external_cashier_id"]);
                Assert.True((bool)item["additional_info"]["fixed_amount"]);
                Assert.Equal(4, ((JObject)item["additional_info"]).Properties().Count());
            }
            for (int i = 4; i < 6; i++)
            {
                Assert.Equal("online", (string)bodies[i]["type"]);
                Assert.Null(bodies[i]["config"]);
                Assert.Null(bodies[i]["discounts"]);
                Assert.Null(bodies[i]["transactions"]["cash_outs"]);
                Assert.Equal("10.00", (string)bodies[i]["transactions"]["payments"][0]["amount"]);
            }
        }

        [Fact]
        public void Deserialize_QrGetOrderResponse_MapsQrConfigAndPayment()
        {
            const string response = @"{
                ""id"": ""qr-order"", ""type"": ""qr"", ""status"": ""processed"",
                ""config"": { ""qr"": { ""external_pos_id"": ""POS-1"", ""mode"": ""dynamic"" } },
                ""transactions"": { ""payments"": [{
                    ""id"": ""qr-payment"", ""reference_id"": ""qr-ref"",
                    ""status"": ""processed"", ""status_detail"": ""accredited"",
                    ""amount"": ""100.00"", ""paid_amount"": ""90.00""
                }] }
            }";

            var order = new DefaultSerializer().DeserializeFromJson<MercadoPago.Resource.Order.Order>(response);

            Assert.Equal("qr-order", order.Id);
            Assert.Equal("qr", order.Type);
            Assert.Equal("processed", order.Status);
            Assert.Equal("POS-1", order.Config.Qr.ExternalPosId);
            Assert.Equal("dynamic", order.Config.Qr.Mode);
            var payment = Assert.Single(order.Transactions.Payments);
            Assert.Equal("qr-payment", payment.Id);
            Assert.Equal("qr-ref", payment.ReferenceId);
            Assert.Equal("processed", payment.Status);
            Assert.Equal("accredited", payment.StatusDetail);
            Assert.Equal("100.00", payment.Amount);
            Assert.Equal("90.00", payment.PaidAmount);
        }

        [Fact]
        public void Deserialize_QrCashOutGetOrderResponse_MapsQrConfigAndPayment()
        {
            const string response = @"{
                ""id"": ""qr-cash-out-order"", ""type"": ""qr"", ""status"": ""processed"",
                ""config"": { ""qr"": { ""external_pos_id"": ""POS-2"", ""mode"": ""hybrid"" } },
                ""transactions"": { ""payments"": [{
                    ""id"": ""cash-out-payment"", ""reference_id"": ""cash-out-ref"",
                    ""status"": ""processed"", ""status_detail"": ""accredited"",
                    ""amount"": ""150.00"", ""paid_amount"": ""140.00""
                }] }
            }";

            var order = new DefaultSerializer().DeserializeFromJson<MercadoPago.Resource.Order.Order>(response);

            Assert.Equal("qr-cash-out-order", order.Id);
            Assert.Equal("qr", order.Type);
            Assert.Equal("processed", order.Status);
            Assert.Equal("POS-2", order.Config.Qr.ExternalPosId);
            Assert.Equal("hybrid", order.Config.Qr.Mode);
            var payment = Assert.Single(order.Transactions.Payments);
            Assert.Equal("cash-out-payment", payment.Id);
            Assert.Equal("cash-out-ref", payment.ReferenceId);
            Assert.Equal("processed", payment.Status);
            Assert.Equal("accredited", payment.StatusDetail);
            Assert.Equal("150.00", payment.Amount);
            Assert.Equal("140.00", payment.PaidAmount);
        }

        [Fact]
        public async Task Get_QrAndQrCashOut_DeserializesResponseThroughTransport()
        {
            var routes = new List<System.Uri>();
            var handler = new Moq.Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((message, token) =>
                {
                    Assert.Equal(HttpMethodNet.Get, message.Method);
                    Assert.Null(message.Content);
                    routes.Add(message.RequestUri);
                })
                .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent(@"{
                        ""id"": ""qr-get"", ""type"": ""qr"", ""status"": ""processed"",
                        ""config"": { ""qr"": { ""external_pos_id"": ""POS-3"", ""mode"": ""dynamic"" } },
                        ""transactions"": { ""payments"": [{
                            ""id"": ""payment-get"", ""status"": ""processed"",
                            ""amount"": ""20.00"", ""paid_amount"": ""20.00""
                        }] }
                    }")
                });
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());

            var qr = client.Get("qr-one", RefundOptions("qr-get-sync"));
            var qrCashOut = await client.GetAsync("qr-ca-one", RefundOptions("qr-get-async"));

            Assert.Equal(new[]
            {
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/qr-one"),
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/qr-ca-one")
            }, routes);
            foreach (var order in new[] { qr, qrCashOut })
            {
                Assert.Equal("qr-get", order.Id);
                Assert.Equal("qr", order.Type);
                Assert.Equal("processed", order.Status);
                Assert.Equal("POS-3", order.Config.Qr.ExternalPosId);
                Assert.Equal("dynamic", order.Config.Qr.Mode);
                var payment = Assert.Single(order.Transactions.Payments);
                Assert.Equal("payment-get", payment.Id);
                Assert.Equal("processed", payment.Status);
                Assert.Equal("20.00", payment.Amount);
                Assert.Equal("20.00", payment.PaidAmount);
            }
        }

        [Fact]
        public void Deserialize_QrGetOrderResponse_MapsPaymentMethodIdIndependentlyOfRequest()
        {
            const string response = @"{
                ""id"": ""qr-response-only"", ""type"": ""qr"", ""total_amount"": ""25.00"",
                ""config"": { ""qr"": { ""external_pos_id"": ""QR-POS"", ""mode"": ""dynamic"" } },
                ""transactions"": { ""payments"": [{
                    ""id"": ""qr-payment-response"", ""amount"": ""25.00"",
                    ""payment_method_id"": ""account_money"", ""paid_amount"": ""23.00""
                }] }
            }";

            var order = new DefaultSerializer().DeserializeFromJson<MercadoPago.Resource.Order.Order>(response);

            Assert.Equal("qr-response-only", order.Id);
            Assert.Equal("qr", order.Type);
            Assert.Equal("25.00", order.TotalAmount);
            Assert.Equal("QR-POS", order.Config.Qr.ExternalPosId);
            Assert.Equal("dynamic", order.Config.Qr.Mode);
            var payment = Assert.Single(order.Transactions.Payments);
            Assert.Equal("qr-payment-response", payment.Id);
            Assert.Equal("25.00", payment.Amount);
            Assert.Equal("23.00", payment.PaidAmount);
            Assert.Equal("account_money", payment.PaymentMethodId);
        }

        [Fact]
        public void Deserialize_QrCashOutGetOrderResponse_MapsPaymentMethodIdIndependentlyOfRequest()
        {
            const string response = @"{
                ""id"": ""qr-ca-response-only"", ""type"": ""qr"", ""total_amount"": ""75.00"",
                ""config"": { ""qr"": { ""external_pos_id"": ""CA-POS"", ""mode"": ""hybrid"" } },
                ""transactions"": { ""payments"": [{
                    ""id"": ""ca-payment-response"", ""amount"": ""50.00"",
                    ""payment_method_id"": ""debit_card"", ""paid_amount"": ""48.00""
                }] }
            }";

            var order = new DefaultSerializer().DeserializeFromJson<MercadoPago.Resource.Order.Order>(response);

            Assert.Equal("qr-ca-response-only", order.Id);
            Assert.Equal("qr", order.Type);
            Assert.Equal("75.00", order.TotalAmount);
            Assert.Equal("CA-POS", order.Config.Qr.ExternalPosId);
            Assert.Equal("hybrid", order.Config.Qr.Mode);
            var payment = Assert.Single(order.Transactions.Payments);
            Assert.Equal("ca-payment-response", payment.Id);
            Assert.Equal("50.00", payment.Amount);
            Assert.Equal("48.00", payment.PaidAmount);
            Assert.Equal("debit_card", payment.PaymentMethodId);
        }

        [Fact]
        public async Task WalletConnect_CreateAndCreateAsync_StatementDescriptorInPaymentMethod()
        {
            var bodies = new List<JObject>();
            var headers = new List<string>();
            var handler = new Moq.Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((message, token) =>
                {
                    Assert.Equal(HttpMethodNet.Post, message.Method);
                    Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), message.RequestUri);
                    headers.Add(Assert.Single(message.Headers.GetValues(Headers.IDEMPOTENCY_KEY)));
                    bodies.Add(JObject.Parse(message.Content.ReadAsStringAsync().GetAwaiter().GetResult()));
                })
                .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.Created)
                {
                    Content = new StringContent("{\"id\":\"wallet-created\",\"type\":\"online\"}")
                });
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());
            var request = new OrderCreateRequest
            {
                Type = "online", TotalAmount = "100.00", ExternalReference = "wallet-test",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest>
                    {
                        new OrderPaymentRequest
                        {
                            Amount = "100.00",
                            PaymentMethod = new OrderPaymentMethodRequest
                            {
                                Id = "wallet", Type = "wallet",
                                Token = "123abc123abc123abc123abc123abc12",
                                StatementDescriptor = "My Store"
                            }
                        }
                    }
                }
            };

            Assert.Equal("wallet-created", client.Create(request, RefundOptions("wallet-create-sync")).Id);
            Assert.Equal("wallet-created", (await client.CreateAsync(request, RefundOptions("wallet-create-async"))).Id);
            Assert.Equal(new[] { "wallet-create-sync", "wallet-create-async" }, headers);
            Assert.Equal(2, bodies.Count);
            foreach (var body in bodies)
            {
                Assert.Equal("online", (string)body["type"]);
                Assert.Equal("100.00", (string)body["total_amount"]);
                Assert.Null(body["config"]);
                var payment = Assert.IsType<JObject>(Assert.Single((JArray)body["transactions"]["payments"]));
                Assert.Equal("100.00", (string)payment["amount"]);
                var method = Assert.IsType<JObject>(payment["payment_method"]);
                Assert.Equal("wallet", (string)method["id"]);
                Assert.Equal("wallet", (string)method["type"]);
                Assert.Equal("123abc123abc123abc123abc123abc12", (string)method["token"]);
                Assert.Equal("My Store", (string)method["statement_descriptor"]);
            }
        }

        [Fact]
        public async Task WalletConnect_GetAndGetAsync_MapsPaymentMethodStatementDescriptor()
        {
            var routes = new List<System.Uri>();
            var handler = new Moq.Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((message, token) =>
                {
                    Assert.Equal(HttpMethodNet.Get, message.Method);
                    Assert.Null(message.Content);
                    routes.Add(message.RequestUri);
                })
                .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent(@"{
                        ""id"": ""wallet-get"", ""type"": ""online"", ""status"": ""processed"",
                        ""transactions"": { ""payments"": [{
                            ""id"": ""wallet-payment"", ""amount"": ""100.00"",
                            ""payment_method"": {
                                ""id"": ""wallet"", ""type"": ""wallet"",
                                ""installments"": 1, ""statement_descriptor"": ""Descriptor""
                            }
                        }] }
                    }")
                });
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());

            var sync = client.Get("wallet-one", RefundOptions("wallet-get-sync"));
            var asyncResult = await client.GetAsync("wallet-two", RefundOptions("wallet-get-async"));
            Assert.Equal(new[]
            {
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/wallet-one"),
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/wallet-two")
            }, routes);
            foreach (var order in new[] { sync, asyncResult })
            {
                Assert.Equal("wallet-get", order.Id);
                Assert.Equal("processed", order.Status);
                var method = Assert.Single(order.Transactions.Payments).PaymentMethod;
                Assert.Equal("wallet", method.Id);
                Assert.Equal("wallet", method.Type);
                Assert.Equal(1, method.Installments);
                Assert.Equal("Descriptor", method.StatementDescriptor);
            }
        }

        [Fact]
        public async Task WalletConnect_TransportSeparatesCreateAndGetPaymentMethodContracts()
        {
            var requests = new List<JObject>();
            var routes = new List<System.Uri>();
            var keys = new List<string>();
            var handler = new Moq.Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((message, token) =>
                {
                    routes.Add(message.RequestUri);
                    if (message.Method == HttpMethodNet.Post)
                    {
                        keys.Add(Assert.Single(message.Headers.GetValues(Headers.IDEMPOTENCY_KEY)));
                        requests.Add(JObject.Parse(message.Content.ReadAsStringAsync().GetAwaiter().GetResult()));
                    }
                    else
                    {
                        Assert.Equal(HttpMethodNet.Get, message.Method);
                        Assert.Null(message.Content);
                    }
                })
                .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent(@"{
                        ""id"": ""wallet-order"", ""type"": ""online"",
                        ""transactions"": { ""payments"": [{
                            ""id"": ""wallet-payment"", ""amount"": ""20.00"",
                            ""payment_method"": { ""id"": ""wallet"", ""type"": ""wallet"",
                                ""installments"": 1, ""statement_descriptor"": ""GET Descriptor"" }
                        }] }
                    }")
                });
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());
            var create = new OrderCreateRequest
            {
                Type = "online", TotalAmount = "20.00", ExternalReference = "wallet-separate",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest>
                    {
                        new OrderPaymentRequest
                        {
                            Amount = "20.00",
                            PaymentMethod = new OrderPaymentMethodRequest
                            {
                                Id = "wallet", Type = "wallet", Token = "123abc123abc123abc123abc123abc12",
                                StatementDescriptor = "POST Descriptor"
                            }
                        }
                    }
                }
            };

            Assert.Equal("wallet-order", client.Create(create, RefundOptions("wallet-post-sync")).Id);
            Assert.Equal("wallet-order", (await client.CreateAsync(create, RefundOptions("wallet-post-async"))).Id);
            var found = client.Get("wallet-one", RefundOptions("wallet-get-sync"));
            var foundAsync = await client.GetAsync("wallet-two", RefundOptions("wallet-get-async"));

            Assert.Equal(new[]
            {
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"),
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"),
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/wallet-one"),
                new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/wallet-two")
            }, routes);
            Assert.Equal(new[] { "wallet-post-sync", "wallet-post-async" }, keys);
            Assert.Equal(2, requests.Count);
            foreach (var body in requests)
            {
                Assert.Null(body["config"]);
                Assert.Equal("online", (string)body["type"]);
                Assert.Equal("20.00", (string)body["total_amount"]);
                var payment = Assert.Single((JArray)body["transactions"]["payments"]);
                Assert.Equal("20.00", (string)payment["amount"]);
                Assert.Equal("wallet", (string)payment["payment_method"]["id"]);
                Assert.Equal("wallet", (string)payment["payment_method"]["type"]);
                Assert.Equal("123abc123abc123abc123abc123abc12", (string)payment["payment_method"]["token"]);
                Assert.Equal("POST Descriptor", (string)payment["payment_method"]["statement_descriptor"]);
            }
            foreach (var order in new[] { found, foundAsync })
            {
                Assert.Equal("wallet-order", order.Id);
                var method = Assert.Single(order.Transactions.Payments).PaymentMethod;
                Assert.Equal("wallet", method.Id);
                Assert.Equal("wallet", method.Type);
                Assert.Equal(1, method.Installments);
                Assert.Equal("GET Descriptor", method.StatementDescriptor);
            }
        }

        [Fact]
        public async Task WalletConnect_OptionalStatementDescriptor_DoesNotChangeExistingPaymentMethodJson()
        {
            var bodies = new List<JObject>();
            var keys = new List<string>();
            var handler = new Moq.Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    Moq.Protected.ItExpr.IsAny<HttpRequestMessage>(),
                    Moq.Protected.ItExpr.IsAny<System.Threading.CancellationToken>())
                .Callback<HttpRequestMessage, System.Threading.CancellationToken>((message, token) =>
                {
                    Assert.Equal(HttpMethodNet.Post, message.Method);
                    Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), message.RequestUri);
                    keys.Add(Assert.Single(message.Headers.GetValues(Headers.IDEMPOTENCY_KEY)));
                    bodies.Add(JObject.Parse(message.Content.ReadAsStringAsync().GetAwaiter().GetResult()));
                })
                .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.Created)
                {
                    Content = new StringContent("{\"id\":\"wallet-optional\",\"type\":\"online\"}")
                });
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(handler.Object)), new DefaultSerializer());
            var request = new OrderCreateRequest
            {
                Type = "online", TotalAmount = "25.00", ExternalReference = "wallet-optional",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest>
                    {
                        new OrderPaymentRequest
                        {
                            Amount = "25.00",
                            PaymentMethod = new OrderPaymentMethodRequest
                            {
                                Id = "wallet", Type = "wallet", Token = "123abc123abc123abc123abc123abc12"
                            }
                        }
                    }
                }
            };

            Assert.Equal("wallet-optional", client.Create(request, RefundOptions("wallet-optional-sync")).Id);
            Assert.Equal("wallet-optional", (await client.CreateAsync(request, RefundOptions("wallet-optional-async"))).Id);
            Assert.Equal(new[] { "wallet-optional-sync", "wallet-optional-async" }, keys);
            Assert.Equal(2, bodies.Count);
            foreach (var body in bodies)
            {
                Assert.Equal("online", (string)body["type"]);
                Assert.Null(body["config"]);
                var payment = Assert.Single((JArray)body["transactions"]["payments"]);
                Assert.Equal("25.00", (string)payment["amount"]);
                var method = Assert.IsType<JObject>(payment["payment_method"]);
                Assert.Equal("wallet", (string)method["id"]);
                Assert.Equal("wallet", (string)method["type"]);
                Assert.Equal("123abc123abc123abc123abc123abc12", (string)method["token"]);
                Assert.Null(method["statement_descriptor"]);
            }
        }

        [Fact(Skip = "Not running in CI.")]
        public void Create_WithBoletoAndAdditionalInfo_PureMock_Success()
        {
            // Arrange
            var httpMock = new HttpClientMock();
            var serializer = new DefaultSerializer();
            var httpClient = new DefaultHttpClient(httpMock.HttpClient);
            var client = new OrderClient(httpClient, serializer);

            var createUrl = $"{MercadoPagoConfig.BaseUrl}/v1/orders";
            var httpResponse = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent("{\"id\":\"ord_123\",\"status\":\"processed\"}")
            };
            httpMock.MockRequest(createUrl, HttpMethodNet.Post, httpResponse);

            var request = new OrderCreateRequest
            {
                Type = "online",
                TotalAmount = "1000.00",
                ExternalReference = "ext_ref_1234",
                CaptureMode = "automatic_async",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest>
                    {
                        new OrderPaymentRequest
                        {
                            Amount = "1000.00",
                            PaymentMethod = new OrderPaymentMethodRequest { Id = "boleto", Type = "ticket" }
                        }
                    }
                },
                Payer = new OrderPayerRequest { Email = "test_user@example.com" },
                AdditionalInfo = new Dictionary<string, object>
                {
                    ["payer"] = new Dictionary<string, object> { ["authentication_type"] = "senha" },
                    ["shipment"] = new Dictionary<string, object> { ["express"] = true }
                }
            };

            // Act
            MercadoPago.Resource.Order.Order order = client.Create(request);

            // Assert
            Assert.NotNull(order);
            Assert.Equal("ord_123", order.Id);
            httpMock.VerifySended(HttpMethodNet.Post, new System.Uri(createUrl), Moq.Times.Once());
        }
    }
}
