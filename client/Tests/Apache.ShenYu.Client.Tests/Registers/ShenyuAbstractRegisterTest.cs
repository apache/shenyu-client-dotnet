/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System.Threading.Tasks;
using Apache.ShenYu.Client.Models.DTO;
using Apache.ShenYu.Client.Options;
using Apache.ShenYu.Client.Registers;
using Apache.ShenYu.Client.Utils;
using Xunit;

namespace Apache.ShenYu.Client.Tests.Registers
{
    public class ShenyuAbstractRegisterTest
    {
        [Theory]
        [InlineData("http", "/orders", "/orders/{id}", "orders-orders-{id}")]
        [InlineData("springCloud", "/orders", "/orders/{id}", "orders-orders-{id}")]
        public void BuildMetadataNodeNameUsesContextAndRuleForHttpProtocols(
            string rpcType, string contextPath, string ruleName, string expected)
        {
            var register = new TestRegister();
            var metadata = new MetaDataRegisterDTO
            {
                rpcType = rpcType,
                contextPath = contextPath,
                ruleName = ruleName
            };

            Assert.Equal(expected, register.BuildMetadataName(metadata));
        }

        [Fact]
        public void BuildMetadataNodeNameUsesServiceAndMethodForOtherProtocols()
        {
            var register = new TestRegister();
            var metadata = new MetaDataRegisterDTO
            {
                rpcType = "grpc",
                serviceName = "inventory.InventoryService",
                methodName = "GetItem"
            };

            Assert.Equal("inventory.InventoryService.GetItem", register.BuildMetadataName(metadata));
        }

        [Fact]
        public void BuildUriNodeNameUsesHostAndPort()
        {
            var register = new TestRegister();
            var uri = new URIRegisterDTO
            {
                host = "127.0.0.1",
                port = 8080
            };

            Assert.Equal("127.0.0.1:8080", register.BuildUriName(uri));
        }

        private sealed class TestRegister : ShenyuAbstractRegister
        {
            public string BuildMetadataName(MetaDataRegisterDTO metadata)
            {
                return BuildMetadataNodeName(metadata);
            }

            public string BuildUriName(URIRegisterDTO registerDTO)
            {
                return BuildURINodeName(registerDTO);
            }

            public override Task Init(ShenyuOptions shenyuOptions)
            {
                return Task.CompletedTask;
            }

            public override Task PersistInterface(MetaDataRegisterDTO metadata)
            {
                return Task.CompletedTask;
            }

            public override Task PersistURI(URIRegisterDTO registerDTO)
            {
                return Task.CompletedTask;
            }

            public override Task Close()
            {
                return Task.CompletedTask;
            }
        }
    }
}
