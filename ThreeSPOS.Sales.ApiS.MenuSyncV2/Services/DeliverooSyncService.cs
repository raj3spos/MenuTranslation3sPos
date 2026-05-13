using Flurl;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using ThreeSPos.Sales.Apis.MenuSyncV2.Models;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Controllers;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Dtos;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Helpers;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Models;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Models.SyncModels;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Services
{

    public class DeliverooSyncService : BaseIntegrationService
    {

     
        public DeliverooSyncService(ILogger<MenuSyncV2Controller> logger, TokenStore tokenStore) : base(logger, tokenStore)
        {
          
        }
        protected override async Task<object> MapToIntegrationObject(DataType dataType, SyncMenuDto.BranchMenus branchMenus, IntegrationRequestDetails integrationRequestDetails)
        {
            switch (dataType)
            {
                case DataType.DeliverooMenuSnapshot:
                    return await MapMenu(branchMenus, integrationRequestDetails);

                default:
                    throw new NotSupportedException($"Data type {dataType} is not supported for mapping.");
            }
        }

        protected override async Task<DataUploadResponse> PushAsync(object mappedObject, DataType dataType, IntegrationRequestDetails integrationRequestDetails)
        {
            List<DeliverooModel> deliverooModels = mappedObject as List<DeliverooModel>;
            var brand_id = "";
            DataUploadResponse response = new DataUploadResponse { IsSuccess = true, Message = "" };

            var clientId = integrationRequestDetails.ChannelSettings.Where(x => x.Key == "Client_ID").Select(x => x.Value).FirstOrDefault();
            var clientSecret = integrationRequestDetails.ChannelSettings.Where(x => x.Key == "Client_secret").Select(x => x.Value).FirstOrDefault();

            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
            {
                response.IsSuccess = false;
                response.Message = "Client ID or Client Secret is missing in channel settings.";
                return await Task.FromResult(response);
            }

            var token = await GetAuth2TokenDeliveroo(clientId, clientSecret);
            if (token != null && deliverooModels != null)
            {
                string site_id = deliverooModels.FirstOrDefault().Site_ids[0].ToString();
                var brandresponse = await GetDeliverooBrandId(token, site_id);

                if (brandresponse != null)
                {
                    brand_id = brandresponse.ToString();
                }

                if (string.IsNullOrEmpty(brand_id))
                {
                    response.IsSuccess = false;
                    response.Message = "Failed to get Brand id";
                    return response;
                }
            }
            else
            {
                response.IsSuccess = false;
                if (response.Message == "")
                {
                    response.Message = "Token generation failed ";
                }
                return response;
            }

            var groupbySiteIdModels = deliverooModels.GroupBy(model => string.Join(",", model.Site_ids.OrderBy(id => id)));
            long menuID = 0;
            foreach (var individualBranch in groupbySiteIdModels)
            {

                int uploadBranchID = 0;
                int uploadSystemID = 0;
                string uploadThirdPartySiteId = "";

                try
                {
                    uploadBranchID = integrationRequestDetails.LocationId;
                    uploadSystemID = integrationRequestDetails.CompanyId;
                    uploadThirdPartySiteId = integrationRequestDetails.ChannelSettings.Where(k => k.Key == "site_ids").Select(k => k.Value).FirstOrDefault();
                }
                catch (Exception ex) {
                    _logger.LogError($"Error occurred while extracting upload details: {ex.Message}");
                }

                menuID = 0;
                string _uploadMenuid = "";
                string _menuname = "";
                List<string> _site_ids = null;
                int _menuHash = 0;
                DeliverooModel deliverectModelMerged = new DeliverooModel
                {
                    Name = "",
                    Menu = new DeliverooMenu
                    {
                        Categories = new List<DeliverooCategory>(),
                    },
                    Site_ids = new List<string>(),
                    MenusHash = 0
                };
                foreach (var deliverooModel in individualBranch)
                {
                    long lgcyMenuID = long.Parse(deliverooModel.Menu.Mealtimes.FirstOrDefault().Id.Replace("menu-", "").ToString());

                
                    if (menuID > 0)
                    {
                        if (menuID > lgcyMenuID)//checking whether existing menuid is greater than current menu id
                        {
                            menuID = lgcyMenuID;
                        }
                    }
                    else
                    {
                        menuID = lgcyMenuID;
                    }
                    deliverectModelMerged.Menu.Categories = (deliverectModelMerged.Menu.Categories ?? Enumerable.Empty<DeliverooCategory>())
                                                                 .Concat(deliverooModel.Menu.Categories ?? Enumerable.Empty<DeliverooCategory>())
                                                                 .GroupBy(category => category.Id)
                                                                 .Select(group => group.First())
                                                                 .ToList();
                    deliverectModelMerged.Menu.Items = (deliverectModelMerged.Menu.Items ?? Enumerable.Empty<DelverooItem>())
                                                                     .Concat(deliverooModel.Menu.Items ?? Enumerable.Empty<DelverooItem>())
                                                                     .GroupBy(item => item.Id)
                                                                     .Select(group => group.First())
                                                                     .ToList();
                    deliverectModelMerged.Menu.Mealtimes = (deliverectModelMerged.Menu.Mealtimes ?? Enumerable.Empty<DeliverooMealtime>())
                                                          .Concat(deliverooModel.Menu.Mealtimes ?? Enumerable.Empty<DeliverooMealtime>())
                                                          .GroupBy(mealtime => mealtime.Id)
                                                          .Select(group => group.First())
                                                          .ToList();
                    deliverectModelMerged.Menu.Modifiers = (deliverectModelMerged.Menu.Modifiers ?? Enumerable.Empty<DeliverooModifier>())
                                                         .Concat(deliverooModel.Menu.Modifiers ?? Enumerable.Empty<DeliverooModifier>())
                                                         .GroupBy(modifier => modifier.Id)
                                                         .Select(group => group.First())
                                                         .ToList();


                    _menuname = deliverooModel.Name;
                    _site_ids = deliverooModel.Site_ids;
                    _menuHash = deliverooModel.MenusHash;
                }
                deliverectModelMerged.Site_ids = _site_ids;
                deliverectModelMerged.Name = _menuname;
                deliverectModelMerged.MenusHash = _menuHash;
                //as old menu needs to be updated,getting minimum id to maintain backward compatibilty. 
                _uploadMenuid = $"menu-{menuID}";

                var url = new Uri($"https://api.developers.deliveroo.com/menu/v1/brands/{brand_id}/menus/{_uploadMenuid}");


                var thisResponse = await SendRequestAsync("Deliveroo upload menu", url, deliverectModelMerged, HttpMethod.Put, new { Authorization = $"Bearer {token}" }, systemID: uploadSystemID, branchID: uploadBranchID, thirdPartySiteId: uploadThirdPartySiteId);


                if (thisResponse.IsSuccess == false)
                {
                    response.IsSuccess = false;

                    if (response.Message == "")
                    {
                        response.Message = "One or more pushes failed: ";
                    }

                    response.Message += thisResponse.Message + "|";
                }

            }
            return response;

           
        }

        private async Task<List<DeliverooModel>> MapMenu(SyncMenuDto.BranchMenus branchMenus, IntegrationRequestDetails integrationRequestDetails)
        {
            try
            { 
                List<DeliverooModel> deliverooEatsModels = new List<DeliverooModel>();
                foreach (var branchMenu in branchMenus.menus)
                {                 
                       var modifierOptionIds = new HashSet<int>(
                        MenuHelper.GetModifierOptionsList(branchMenu.Categories)
                                  .Where(o => o != null)
                                  .Select(o => o.ID)
                    );
                    var deliverooModel = new DeliverooModel
                    {
                        Name = "menu",
                        Menu = new DeliverooMenu
                        {
                            Categories = branchMenu.Categories.OrderBy(c => c.Position).Select(c => new DeliverooCategory
                            {
                                Id = c.Id + "-Cat",
                                Name = new DeliverooModifierName
                                {
                                    En = c.Name
                                },
                                Description = new DeliverooMealtimeDescription
                                {
                                    En = string.IsNullOrEmpty(c.Description) ? "" : c.Description.Length < 1500 ? c.Description : c.Description.Substring(0, 1500) // Truncate to 1500 characters if necessary
                                },
                                Item_ids = MenuHelper.FlattenCategoryItems(c.Items)
                                .Select(i => i.ID.ToString())
                                .Distinct()
                                .ToList()

                            }).ToList(),
                            Items = branchMenu.Categories.
                             SelectMany(c => MenuHelper.FlattenItems(c.Items))
                            .GroupBy(i => i.ID)
                            .Select(g => g.First())
                            .Select(i => new DelverooItem
                            {
                                Id = i.ID.ToString(),
                                Plu = string.IsNullOrEmpty(i.Plu) ? i.ID.ToString() : i.Plu,
                                Name = new DeliverooModifierName
                                {
                                    En = i.Name ?? ""
                                },
                                Description = new DeliverooMealtimeDescription//deliveroo description has 1500 character limit, truncating description if it exceeds that limit
                                {
                                    En = string.IsNullOrEmpty(i.Description) ? i.Name : i.Description.Length < 1500 ? i.Description : i.Description.Substring(0, 1500),
                                },
                                Operational_name = i.Name ?? "",
                                Modifier_ids = GetDeliverooModifierIds(i),
                                Price_info = new DelverooItemPriceInfo
                                {
                                    Price = (i.Prices != null && i.Prices.Count > 0) ? (int)(i.Prices[0].Price * 100) : 0,
                                },
                                //To do -handle  IsBundle
                                Type = modifierOptionIds.Contains(i.ID) ? "CHOICE" : "ITEM",
                                Nutritional_info = (i.Kcal != null && i.Kcal.HasValue) ? new DeliverooNutritionalInfo
                                {
                                    Energy_kcal = new DeliverooEnergyKcal
                                    {
                                        High = i.Kcal,
                                        Low = i.Kcal
                                    },
                                    number_of_servings = (i.Servings != null) ? i.Servings.Value : 1

                                } : new DeliverooNutritionalInfo(),
                                Image = new DeliverooMealtimeImage
                                {
                                    //Url = (i.Gallery != null && i.Gallery.Count > 0) ? $"{MenuHelper.imageUrlBase.TrimEnd('/')}/{i.Gallery[0].Url}?w=1920&h=1080&sid={Path.GetFileNameWithoutExtension(i.Gallery[0].Url)}" : ""

                                    Url = Url.Combine(MenuHelper.imageUrlBase.TrimEnd('/')
                                 , "", "?w=1920&h=1080&fit=crop&crop=entropy")
                                },//To do- Handle Image Base url hardcoded for now
                                Contains_alcohol = i.IsAlcoholic == null ? false : i.IsAlcoholic,
                                classifications = i.HFSS != null ? i.HFSS ? new List<string> { "less_healthy_foods" } : new List<string>() : new List<string>(),
                            }).ToList(),
                            Mealtimes = new List<DeliverooMealtime> { new DeliverooMealtime
                            {
                                Id=$"menu-{branchMenu.ID}",
                                Name = new DeliverooModifierName
                                {
                                    En = branchMenu.Name
                                },
                                 Description = new DeliverooMealtimeDescription { En = $"Deliveroo {branchMenu.Name}" },
                                 Seo_description=new  DeliverooMealtimeSeoDescription { En = $"Order {branchMenu.Name} from our restaurant on Deliveroo" },//To do need to sales channel sub text
                                 Image =  new DeliverooMealtimeImage { Url = Url.Combine(MenuHelper.imageUrlBase.TrimEnd('/')
                                 ,"", "?w=1920&h=1080&fit=crop&crop=entropy") }, //To do Need sales Channel Information or master table as part of list
                                    Category_ids = branchMenu.Categories.Select(c => c.Id + "-Cat").ToList(),
                                   Schedule = new List<DeliverooSchedule> {
                                    new DeliverooSchedule {
                                        day_of_week=0,
                                        time_periods=branchMenu.MenuAvailabilitiesOnline.Where(a=>a.Monday).Select(a=> new DeliverooTimePeriod {
                                            start=a.StartTime.ToString(@"hh\:mm\:ss"),
                                            end=a.EndTime.ToString(@"hh\:mm\:ss")
                                         }).ToList()
                                    },
                                    new DeliverooSchedule {
                                        day_of_week=1,
                                        time_periods=branchMenu.MenuAvailabilitiesOnline.Where(a=>a.Tuesday).Select(a=> new DeliverooTimePeriod {
                                            start=a.StartTime.ToString(@"hh\:mm\:ss"),
                                            end=a.EndTime.ToString(@"hh\:mm\:ss")
                                         }).ToList()
                                    },
                                    new DeliverooSchedule {
                                        day_of_week=2,
                                        time_periods=branchMenu.MenuAvailabilitiesOnline.Where(a=>a.Wednesday).Select(a=> new DeliverooTimePeriod {
                                            start=a.StartTime.ToString(@"hh\:mm\:ss"),
                                            end=a.EndTime.ToString(@"hh\:mm\:ss")
                                         }).ToList()
                                    },
                                    new DeliverooSchedule {
                                        day_of_week=3,
                                        time_periods=branchMenu.MenuAvailabilitiesOnline.Where(a=>a.Thursday).Select(a=> new DeliverooTimePeriod {
                                            start=a.StartTime.ToString(@"hh\:mm\:ss"),
                                            end=a.EndTime.ToString(@"hh\:mm\:ss")
                                         }).ToList(),
                                    },
                                    new DeliverooSchedule {
                                        day_of_week=4,
                                        time_periods=branchMenu.MenuAvailabilitiesOnline.Where(a=>a.Friday).Select(a=> new DeliverooTimePeriod {
                                            start=a.StartTime.ToString(@"hh\:mm\:ss"),
                                            end=a.EndTime.ToString(@"hh\:mm\:ss")
                                         }).ToList()
                                    },
                                    new DeliverooSchedule {
                                        day_of_week=5,
                                        time_periods=branchMenu.MenuAvailabilitiesOnline.Where(a=>a.Saturday).Select(a=> new DeliverooTimePeriod {
                                            start=a.StartTime.ToString(@"hh\:mm\:ss"),
                                            end=a.EndTime.ToString(@"hh\:mm\:ss")
                                         }).ToList()
                                         },
                                    new DeliverooSchedule {
                                        day_of_week=6,
                                        time_periods=branchMenu.MenuAvailabilitiesOnline.Where(a=>a.Sunday).Select(a=> new DeliverooTimePeriod {
                                            start=a.StartTime.ToString(@"hh\:mm\:ss"),
                                            end=a.EndTime.ToString(@"hh\:mm\:ss")
                                         }).ToList()
                                         }

                            }
                        }
                    }
                        }
                    };
                    var emptyCategoryIDs = deliverooModel.Menu.Categories.Where(c => c.Item_ids.Count() == 0).Select(c => c.Id).ToList();
                    deliverooModel.Menu.Categories.RemoveAll(c => emptyCategoryIDs.Contains(c.Id));
                    deliverooModel.Menu.Mealtimes.First().Category_ids.RemoveAll(c => emptyCategoryIDs.Contains(c));
                    //to do modifiers list
                    deliverooModel.Menu.Modifiers = branchMenu.Categories.SelectMany(c =>MenuHelper.FlattenItems(c.Items)).Where(i => i.Modifiers != null)
                        .SelectMany(i => i.Modifiers.Select(m => new DeliverooModifier
                        {
                            Id = m.ID.ToString() + "-" + i.ID + "-Opt",
                            Name = new DeliverooModifierName
                            {
                                En = m.Name
                            },

                            Type =  "",//To do need modifier type option on source
                            Item_ids = m.Options?.Select(o => o.ID.ToString()).ToList() ?? new List<string>(),
                            Min_selection = m.Pick.Min,
                            Max_selection = m.Pick.Max ?? 200,
                            Repeatable = (m.Options?.Select(o => o.ID.ToString()).Count() < m.Pick.Max) ? true : m.Pick.PickSameOption ? false : m.Pick.PickSameOption ? true : false
                            //As per deliveroo if max selection is greater than available options then it considers it as repeatable. Also if pick same option is true then also its repeatable irrespective of max selection and available options.
                        })).GroupBy(mg => mg.Id).Select(mg => mg.First()).ToList();
                    var menusHash = JsonConvert.SerializeObject(deliverooModel).GetHashCode();
                    deliverooModel.MenusHash = menusHash;
                    deliverooModel.Site_ids = new List<string> { integrationRequestDetails.ChannelSettings.Where(k => k.Key == "site_ids").Select(k => k.Value).FirstOrDefault() };
                    deliverooEatsModels.Add(deliverooModel);
                }
                    foreach (var menu in deliverooEatsModels)
                    {
                        var mealtime = menu.Menu.Mealtimes.First();

                        mealtime.Id += menu.Site_ids.First();
                    }
                    return deliverooEatsModels;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing Deliveroo model: {ex.Message}");
                return null;
            }

        }


        private List<string> GetDeliverooModifierIds(SyncMenuDto.Item item)
        {
            var modifierIds = new List<string>();

            modifierIds.AddRange(item.Modifiers?.OrderBy(x => x.Position).Select(m => m.ID.ToString() + "-" + item.ID + "-Opt") ?? Enumerable.Empty<string>());
         
            return modifierIds;
        }

        public async Task<String> GetDeliverooBrandId(string token, string site_id)
        {

            var brand_id = "";

            var brandurl = new Uri($"https://api.developers.deliveroo.com/site/v1/restaurant_locations/{site_id}");


            var response = await SendRequestAsync("Get Deliveroo BrandID", brandurl, null, HttpMethod.Get, new { Authorization = $"Bearer {token}" }, captureResponse: true);

            if (response.IsSuccess)
            {
                DeliverooBrandId deliverooBrandId = JsonConvert.DeserializeObject<DeliverooBrandId>(response.Message);
                brand_id = deliverooBrandId.brand_id[0];
                return brand_id;
            }
            return "";
        }

    }
}
