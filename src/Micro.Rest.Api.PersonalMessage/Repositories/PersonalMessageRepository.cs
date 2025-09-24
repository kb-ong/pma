using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using Dapper;
using Micro.Rest.Api.PersonalMessage.ExternalAPI;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.MemberNotification;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;
using Micro.Rest.Api.PersonalMessage.Utilities;
using Micro.Service.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NLog;
using Action = Micro.Rest.Api.PersonalMessage.Models.ActionPersonalMessage;
using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;

namespace Micro.Rest.Api.PersonalMessage.Repositories
{
    /// <summary>
    /// The repository dealing with <see cref="PersonalMessage"/>.
    /// </summary>
    public class PersonalMessageRepository
    {
        #region Properties
        private static readonly Logger _logger = LogManager.GetLogger("PersonalMessageLog");
        private static AzureHelper _azureHelper;
        private static RedisRepository _redisRepository;
        private static MemberProfileAPI _memberProfileAPI;
        private readonly string _buCode;
        private readonly string _dbConnection;
        private readonly string _dbLinkedServerConnection;
        private readonly string _dbCmsDBP2Connection;
        private readonly string _dbNotificationConnection;
        private readonly string _dbNotificationSecondaryConnection;
        private readonly string _dbAnnouncementConnection;
        private readonly string _dbAnnouncementSecondaryConnection;
        private readonly string _blobContainerPersonalMesssage;
        private readonly string _blobContainerPersonalMesssageLang;
        private static int _DefaultPageSize = ConfigurationManager.AppSettings["DefaultPageSize"] != null ? Convert.ToInt32(ConfigurationManager.AppSettings["DefaultPageSize"].ToString()) : 10;
        private static int _DefaultMemberCodeLimit = ConfigurationManager.AppSettings["DefaultMemberCodeLimit"] != null ? Convert.ToInt32(ConfigurationManager.AppSettings["DefaultMemberCodeLimit"].ToString()) : 1000;
        private List<MessageRecipient> _PersonalMessageContent = new List<MessageRecipient>();
        private List<PersonalMessageMemberTextContent> _PersonalMessageMemberTextContent = new List<PersonalMessageMemberTextContent>();
        private List<string> _MemberCodes = new List<string>();
        private int? _BonusID = null, _PromotionID = null, _UsedTemplateID = null, _CurrentSendToOption = null;
        private int _DbListContentSuccessStatus = 0, _DbListContentSavingSuccessStatus = 0, _DbListContentMemberSuccessStatus = 0, _TotalRecordsinList = 0, _TotalTransactionRecordsInList = 0, _TotalInboxMessagesInList = 0, _TotalUnreadMessagesInList = 0;
        private int _TotalUnreadDepositWithdrawalCount = 0, _TotalUnreadBonusCount = 0;
        private const int DOC_TYPE_MESSAGE_PMA = 1;
        private readonly bool isTargetedBrands = false;
        private readonly string contentKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RedisContentCachekey"]) ? "pma_content_{0}_{1}_{2}" : ConfigurationManager.AppSettings["RedisContentCachekey"];
        private readonly string appContentKey = string.IsNullOrEmpty(ConfigurationManager.AppSettings["RedisAppContentCachekey"]) ? "pma_appcontent_{0}_{1}_{2}" : ConfigurationManager.AppSettings["RedisAppContentCachekey"];      
        #endregion

        #region Constructor
        /// <summary>
        /// Initialize a new instance of <see cref="PersonalMessageRepository"/>.
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="linkedServerConnection"></param>
        /// <param name="buCode"></param>
        public PersonalMessageRepository(string connection, string linkedServerConnection, string buCode, string DBCmsDBP2Connection, string notificationConnection, string announcementConnection, string announcementSecondaryConnection, string notificationSecondaryConnection)
        {
            _dbConnection = connection.ToString();
            _dbLinkedServerConnection = linkedServerConnection.ToString();
            _buCode = buCode;
            _dbCmsDBP2Connection = DBCmsDBP2Connection;
            _dbNotificationConnection = notificationConnection;
            _dbNotificationSecondaryConnection = notificationSecondaryConnection;
            _dbAnnouncementConnection = announcementConnection;
            _dbAnnouncementSecondaryConnection = announcementSecondaryConnection;
            _azureHelper = new AzureHelper(buCode);
            _blobContainerPersonalMesssage = ConfigurationManager.AppSettings[buCode.ToUpper() + "AzureBlobContainer_tblPersonalMessage"];
            _blobContainerPersonalMesssageLang = ConfigurationManager.AppSettings[buCode.ToUpper() + "AzureBlobContainer_tblPersonalMessageLang"];
            string[] enableBrands = ConfigurationManager.AppSettings["BlobStorageEnableBrandConfig"].Split(',');
            isTargetedBrands = enableBrands.Any(i => i.Equals(buCode, StringComparison.OrdinalIgnoreCase));
            _redisRepository = new RedisRepository(buCode);
            _memberProfileAPI = new MemberProfileAPI(ConfigurationManager.AppSettings["MemberProfileAPI"]);
        }

        #endregion

        #region Methods
        /// <summary>
        /// Return The instance of <see cref="PersonalMessageTemplateResponse"/> for Personal Message Templates
        /// </summary>
        /// <returns>List of <see cref="PersonalMessageItem"/>.</returns>
        internal PersonalMessageTemplateResponse PersonalMessageTemplateListing(PersonalMessageTemplateRequest _request)
        {
            _logger.Info($"PersonalMessageRepository | PersonalMessageTemplateListing | TemplateID {_request.TemplateID}");
            PersonalMessageTemplateResponse _response = new PersonalMessageTemplateResponse();
            List<PersonalMessageTemplate> _list = new List<PersonalMessageTemplate>();
            try
            {
                var _filter = new PersonalMessageFilter
                {
                    MessageID = _request.TemplateID,
                    MessageTypeID = _request.TemplateTypeID,
                    MessageTypeOptionID = _request.TemplateTypeOptionID,
                    PageIndex = _request.PageIndex,
                    PageSize = _request.PageSize,
                    UpdatedDateFrom = _request.UpdatedDateFrom,
                    UpdatedDateTo = _request.UpdatedDateTo,
                    Headline = _request.Headline

                };
                int _documentTypeID = (PersonalMessageDocumentTypeList().Where(x => x.Name.ToUpper() == "TEMPLATE").Select(x => x.ID).FirstOrDefault());

                _list = DBListTemplate(_filter, _documentTypeID);
                _logger.Info($"PersonalMessageRepository | PersonalMessageTemplateListing | Total Record In DBListTemplate {_list.Count}");

                _response = new PersonalMessageTemplateResponse
                {
                    PersonalMessageTemplateList = _list,
                    GrandTotalRecordCount = _TotalRecordsinList
                };

            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | PersonalMessageTemplateListing Error: {ex} | Error message: {ex.Message}");
                _response = new PersonalMessageTemplateResponse
                {
                    PersonalMessageTemplateList = _list,
                    ErrorMessage = ex.Message,
                    GrandTotalRecordCount = _list.Count()
                };

            }
            return _response;
        }

        /// <summary>
        /// Return The instance of <see cref="PersonalMessageResponse"/> for Personal Message 
        /// </summary>
        /// <returns>List of <see cref="PersonalMessageItem"/>.</returns>
        internal PersonalMessageResponse PersonalMessageListing(PersonalMessageRequest _request)
        {
            PersonalMessageResponse _response = new PersonalMessageResponse();
            List<PersonalMessageClass> _list = new List<PersonalMessageClass>();
            try
            {

                if (_request.MemberCode != null && _request.MemberCode.Any() && _request.MemberCode.Count() > _DefaultMemberCodeLimit)
                {
                    throw new System.ArgumentException("Member code limit exceeded. Limit = " + _DefaultMemberCodeLimit.ToString() + ".", "PersonalMessageListing");
                }
                var _filter = new PersonalMessageFilter
                {
                    MessageID = _request.MessageID,
                    MessageTypeID = _request.MessageTypeID,
                    MessageTypeOptionID = _request.MessageTypeOptionID,
                    MessageStatusID = _request.MessageStatusID,
                    PageIndex = _request.PageIndex,
                    PageSize = _request.PageSize,
                    UpdatedDateFrom = _request.UpdatedDateFrom,
                    UpdatedDateTo = _request.UpdatedDateTo,
                    UsedTemplateID = _request.TemplateID,
                    MemberCode = _request.MemberCode,
                    Headline = _request.Headline,
                    DeliveryStateID = _request.DeliveryStateID,
                    Title= _request.Title,
                    SortBy = _request.SortBy,
                    SortOrder = _request.SortOrder,
                    LanguageCode=_request.LanguageCode,
                    isPredefined = _request.isPredefined
                };
                int _documentTypeID = (PersonalMessageDocumentTypeList().Where(x => x.Name.ToUpper() == "MESSAGE").Select(x => x.ID).FirstOrDefault());

                _list = DBList(_filter, _documentTypeID);


                _response = new PersonalMessageResponse
                {
                    PersonalMessageList = _list,
                    GrandTotalRecordCount = _TotalRecordsinList
                };

            }
            catch (Exception ex)
            {
                _response = new PersonalMessageResponse
                {
                    PersonalMessageList = _list,
                    ErrorMessage = ex.Message.ToString(),
                    GrandTotalRecordCount = 0
                };

            }
            return _response;
        }

        /// <summary>
        /// Inserts Personal Message using Template ID 
        /// </summary>
        /// <returns>TransactionID, MessageID, Result flag</returns>
        internal PersonalMessageCreationResponse PersonalMessageUsingTemplate(PersonalMessageCreationRequest _request)
        {
            PersonalMessageCreationResponse _response = new PersonalMessageCreationResponse();

            try
            {
                if ((_request.IsSendToAll == false) && (_request.MemberCode == null))
                    throw new System.ArgumentException("Send To All flag is set to false. Member code/s required.", "PersonalMessageUsingTemplate");

                if (_request.MemberCode != null && _request.MemberCode.Any() && _request.MemberCode.Count() > _DefaultMemberCodeLimit)
                {
                    throw new System.ArgumentException("Member code limit exceeded. Limit = " + _DefaultMemberCodeLimit.ToString() + ".", "PersonalMessageUsingTemplate");
                }

                if (DBPersonalMessageContentValidation(_request.TemplateID))
                {
                    DataTable _dtMemberCode = new DataTable();
                    if (_request.MemberCode != null && _request.MemberCode.Any())
                        _dtMemberCode = UserDefineTables(_request.MemberCode, "MemberCode");

                    _response.MessageID = DBPersonalMessageInsertion(_request, _dtMemberCode);
                    var _transactiondata = DBListMessage(_request, _response.MessageID);
                    _response.TransactionID = DBPersonalMessageTransactionInsertion(_transactiondata);

                    _response.Result = (_response.MessageID > 0 && _response.TransactionID > 0);


                    //PushToHangFire(_response.MessageID);

                }
                else
                {
                    _response.MessageID = _response.TransactionID = 0;
                    _response.Result = false;
                    _response.ErrorMessage = "Invalid template content.";
                }

            }
            catch (Exception ex)
            {
                _response = new PersonalMessageCreationResponse
                {
                    Result = false,
                    ErrorMessage = ex.Message
                };

            }
            return _response;
        }

        /// <summary>
        /// Return The instance of <see cref="PersonalMessageTransactionResponse"/> for Personal Message Content/Delivery State
        /// </summary>
        /// <returns>List of <see cref="PersonalMessageTransactionResponse"/>.</returns>
        internal PersonalMessageTransactionResponse PersonalMessageTransaction(PersonalMessageTransactionRequest _request)
        {
            _DbListContentSuccessStatus = 0;
            PersonalMessageTransactionResponse _response = new PersonalMessageTransactionResponse
            {
                PersonalMessageTransaction = new PersonalMessageTransaction
                {
                    IndividualRecipientMessage = new List<IndividualRecipientMessage>()
                },
            };

            try
            {

                if (_request.MemberCode != null && _request.MemberCode.Any() && _request.MemberCode.Count() > _DefaultMemberCodeLimit)
                {
                    throw new System.ArgumentException("Member code limit exceeded. Limit = " + _DefaultMemberCodeLimit.ToString() + ".", "PersonalMessageTransaction");
                }

                if (_request.MessageID == 0)
                {
                    throw new System.ArgumentException("Message ID required.", "PersonalMessageTransaction");
                }


                DataTable _dtMemberCode = new DataTable();

                if (_request.MemberCode != null && _request.MemberCode.Count > 0)
                    _dtMemberCode = UserDefineTables(_request.MemberCode, "MemberCode");

                //CheckIndividualContent(_request, _dtMemberCode);

                ValidateIndividualContent(_request, _dtMemberCode);
                if (_DbListContentSuccessStatus == 1)//directly get from individual content
                {
                    PersonalMessageTransaction _transaction = DBPersonalMessageTextContent(_request, _dtMemberCode);

                    _response.PersonalMessageTransaction = _transaction;
                    _response.PersonalMessageTransaction.TotalRecords = _TotalTransactionRecordsInList;
                }
                else if (_DbListContentSuccessStatus == -1)//create the individual content
                {
                    var dtTextContent = _PersonalMessageMemberTextContent != null && _PersonalMessageMemberTextContent.Any() && _PersonalMessageMemberTextContent.FirstOrDefault().MemberCode != null ?
                        Helper.ToDataTable(_PersonalMessageMemberTextContent) : Helper.ToDataTable(new List<PersonalMessageMemberTextContent>());
                    var dtPredefinedMembers = UserDefineTables(_MemberCodes, "MemberCode");


                    GetMemberList(_request, dtTextContent, dtPredefinedMembers, _dtMemberCode);
                    //Call Custom Variable Replace Helper, Insert content and Retrieve data
                    var _newContentList = DBPersonalMessageContentCreation(_PersonalMessageContent, _request.MessageID, false);
                    bool _contentError = _newContentList.AsEnumerable().Where(c => c.Field<string>("MemberCode").Equals("0")).Count() > 0;
                    if (!_contentError)
                    {
                        PersonalMessageTransaction _transactionContentSaving = DBPersonalMessageTextContentSaving(_request, _dtMemberCode, _newContentList);
                        if (_DbListContentSavingSuccessStatus == 1)
                        {
                            _response.PersonalMessageTransaction = _transactionContentSaving;
                            _response.PersonalMessageTransaction.TotalRecords = _TotalTransactionRecordsInList;
                        }
                        else if (_DbListContentSavingSuccessStatus == -1)
                            _response = new PersonalMessageTransactionResponse
                            {
                                ErrorMessage = "Unable to retrieve data. Content is missing on some member."
                            };
                        else
                        {
                            _response = new PersonalMessageTransactionResponse
                            {
                                ErrorMessage = "Unable to retrieve data."
                            };
                        }

                    }
                    else
                    {
                        _response = new PersonalMessageTransactionResponse
                        {
                            ErrorMessage = "Unable to create personal messages for some member. Template content is invalid."
                        };
                    }

                }
                else
                {
                    _response = new PersonalMessageTransactionResponse
                    {
                        ErrorMessage = "Unable to retrieve data."
                    };
                }

            }
            catch (Exception ex)
            {
                _response = new PersonalMessageTransactionResponse
                {
                    ErrorMessage = ex.Message.ToString()
                };

            }
            return _response;
        }

        /// <summary>
        /// Return The instance of <see cref="PersonalMessageTransactionResponse"/> for Personal Message Content/Delivery State
        /// </summary>
        /// <param name="request"></param>
        /// <returns>List of <see cref="PersonalMessageTransactionResponse"/>.</returns>
        internal PersonalMessageTransactionResponse PersonalMessageTransactionForBlobStorage(PersonalMessageTransactionRequest request)
        {
            if (request.MemberCode != null && request.MemberCode.Count() > _DefaultMemberCodeLimit)
                throw new ArgumentException("Member code limit exceeded. Limit = " + _DefaultMemberCodeLimit.ToString() + ".", "PersonalMessageTransaction");

            if (request.MessageID == 0)
                throw new ArgumentException("Message ID required.", "PersonalMessageTransaction");

            DataTable dtMemberCode = new DataTable();
            PersonalMessageTransactionResponse pmTransactionResponse = new PersonalMessageTransactionResponse
            {
                PersonalMessageTransaction = new PersonalMessageTransaction
                {
                    IndividualRecipientMessage = new List<IndividualRecipientMessage>()
                },
            };

            try
            {
                PersonalMessageTransactionDetailsResponse response = DBPersonalMessageDetailsRetrieval(request.MessageID);

                if (response.PersonalMessageTransaction != null)
                {
                    response.PersonalMessageTransaction.Content = WebUtility.UrlEncode(GetContentForAzureBlob(request.MessageID, response.PersonalMessageTransaction.CreationDate, 0));
                    response.PersonalMessageTransaction.AppContent = WebUtility.UrlEncode(GetAppContentForAzureBlob(request.MessageID, response.PersonalMessageTransaction.CreationDate, 0));
                }

                if (response.MessageContentLang?.Count > 0)
                {
                    response.MessageContentLang.ForEach(item =>
                    {
                        item.Content = WebUtility.UrlEncode(GetContentForAzureBlob(0, response.PersonalMessageTransaction.CreationDate, item.MessageContentLangId));
                        item.AppContent = WebUtility.UrlEncode(GetAppContentForAzureBlob(0, response.PersonalMessageTransaction.CreationDate, item.MessageContentLangId));
                    });
                }

                dtMemberCode = MemberCodeDefineTables(request, response);
                List<IndividualRecipientMessage> recipientMessages = DBListPersonalMessageDeliveryStateRetrieval(request, dtMemberCode);

                switch (response.PersonalMessageTransaction.SendToOption)
                {
                    case (int)Enums.SendToOption.TargetedSegment:
                    case (int)Enums.SendToOption.Individual:
                        {
                            _PersonalMessageContent?.ForEach(messageRecipent =>
                            {
                                if (response.PersonalMessageTransaction.LanguageCode == messageRecipent.MemberLanguage)
                                    MapContentAndAppContent(recipientMessages, messageRecipent, isEmptyContentOrAppContent: false, response.PersonalMessageTransaction.Content, response.PersonalMessageTransaction.AppContent);

                                HydraMessageContentLang msgContentLang = response.MessageContentLang.FirstOrDefault(c => c.LanguageCode == messageRecipent.MemberLanguage);

                                if (msgContentLang != null)
                                    MapContentAndAppContent(recipientMessages, messageRecipent, isEmptyContentOrAppContent: false, msgContentLang.Content, msgContentLang.AppContent);
                            });

                            if (recipientMessages.Any(c => string.IsNullOrEmpty(c.Content) || string.IsNullOrEmpty(c.AppContent)))
                                MapContentAndAppContent(recipientMessages, null, isEmptyContentOrAppContent: true, response.PersonalMessageTransaction.Content, response.PersonalMessageTransaction.AppContent);

                            response.PersonalMessageTransaction.TotalRecords = response.PersonalMessagePreDefinedMember.Count;
                            pmTransactionResponse.PersonalMessageTransaction = response.PersonalMessageTransaction;
                            pmTransactionResponse.PersonalMessageTransaction.IndividualRecipientMessage = recipientMessages;

                            break;
                        }
                    case (int)Enums.SendToOption.All:
                        {
                            _PersonalMessageContent?.ForEach(messageRecipent =>
                            {
                                if (response.PersonalMessageTransaction.LanguageCode == messageRecipent.MemberLanguage)
                                    MapContentAndAppContent(recipientMessages, messageRecipent, isEmptyContentOrAppContent: false, response.PersonalMessageTransaction.Content, response.PersonalMessageTransaction.AppContent);

                                HydraMessageContentLang msgContentLang = response.MessageContentLang.FirstOrDefault(c => c.LanguageCode == messageRecipent.MemberLanguage);

                                if (msgContentLang != null)
                                    MapContentAndAppContent(recipientMessages, messageRecipent, isEmptyContentOrAppContent: false, msgContentLang.Content, msgContentLang.AppContent);
                            });

                            if (recipientMessages.Any(c => string.IsNullOrEmpty(c.Content) || string.IsNullOrEmpty(c.AppContent)))
                                MapContentAndAppContent(recipientMessages, null, isEmptyContentOrAppContent: true, response.PersonalMessageTransaction.Content, response.PersonalMessageTransaction.AppContent);

                            response.PersonalMessageTransaction.TotalRecords = _TotalTransactionRecordsInList;
                            pmTransactionResponse.PersonalMessageTransaction = response.PersonalMessageTransaction;
                            pmTransactionResponse.PersonalMessageTransaction.IndividualRecipientMessage = recipientMessages;

                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | PersonalMessageTransactionForBlobStorage | Error {ex}");
                pmTransactionResponse = new PersonalMessageTransactionResponse
                {
                    ErrorMessage = ex.Message.ToString()
                };
            }
            return pmTransactionResponse;
        }

        /// <summary>
        /// Return The instance of <see cref="PersonalMessageRecordResponse"/> for Personal Message 
        /// </summary>
        /// <returns>List of <see cref="PersonalMessageRecordResponse"/>.</returns>
        internal PersonalMessageRecordResponse PersonalMessageRecordListing(PersonalMessageRecordRequest _request)
        {
            PersonalMessageRecordResponse _response = new PersonalMessageRecordResponse();

            try
            {
                _response.PersonalMessage = DBListByMessageID(_request).FirstOrDefault();
                var pm = _response.PersonalMessage;
                if (pm != null)
                {
                    PersonalMessageClass _item = new PersonalMessageClass
                    {
                        MessageID = _request.MessageID,
                        LanguageCode = pm.LanguageCode,
                        Title = pm.Title,
                        Content = pm.Content,
                        AppTitle = pm.AppTitle,
                        ApplyAppLinkURL = pm.ApplyAppLinkURL,
                        AppLinkURL = pm.AppLinkURL,
                        AppContent = pm.AppContent,
                        CreationDate = pm.CreationDate,
                        UpdatedDate = pm.UpdatedDate
                    };
                    _response.PersonaMessageLangList = PersonalMessageLangList(_item);
                }

                _logger.Trace("PersonalMessageRecordListing | PersonalMessageRecordRequest request : {0} | response: {1} ", JsonConvert.SerializeObject(_request), JsonConvert.SerializeObject(_response));
            }
            catch (Exception ex)
            {
                _response = new PersonalMessageRecordResponse { PersonalMessage = null, ErrorMessage = ex.Message.ToString() };
            }
            return _response;
        }

        /// <summary>
        /// Return The instance of <see cref="InboxMessagesResponse"/> for Personal Message 
        /// </summary>
        /// <returns>List of <see cref="InboxMessagesListItem"/>.</returns>
        internal InboxMessagesResponse InboxMessages(BusinessUnit businessUnit, InboxMessagesRequest _request, string platform, string culture)
        {
            bool isBetway = businessUnit == BusinessUnit.BETWAY;
            int totalUnreadPersonalMessages = 0;
            InboxMessagesResponse _response = new InboxMessagesResponse();
            List<InboxMessagesListItem> list = new List<InboxMessagesListItem>();
            List<InboxMessagesListItem> listInbox = new List<InboxMessagesListItem>();

            PersonalMessageFilter _filter = new PersonalMessageFilter
            {
                MessageTypeID = _request.MessageTypeID,
                MessageTypeOptionID = _request.MessageTypeOptionID,
                MessageTypeOptionIDList = _request.MessageTypeOptionIDList == null ? "0" : string.Join(",", _request.MessageTypeOptionIDList),
                PageIndex = _request.PageIndex,
                PageSize = _request.PageSize,
                IndMemberCode = _request.MemberCode
            };

            try
            {
                if (_request.MessageTypeID == (int)Enums.PersonalMessageType.Personal)
                {
                    /*Retrieve valid MessageIDs from Announcement DB filtered by Language and Applicable Site*/
                    int language = GetMemberLanguageID(_request, culture);

                    if (isBetway)
                    {
                        listInbox = DBInboxMessageListBetway(businessUnit, _filter, GetPMApplicateSiteID(platform), language);
                        totalUnreadPersonalMessages = _TotalUnreadMessagesInList;
                    }
                    else
                    {
                        listInbox = DBInboxMessageList(businessUnit, _filter, GetPMApplicateSiteID(platform), language);
                        totalUnreadPersonalMessages = _TotalUnreadMessagesInList;
                    }

                    /*Get MessageIDs (NEW) and Records under KYC Categories (OLD) in MemberNotification */
                    DataTable dtMessageIDTable = MessageIDUserDefineTable(listInbox, "MessageID");
                    List<InboxMessagesListItem> listTransactions = new List<InboxMessagesListItem>();

                    if (isBetway)
                    {
                        DataTable dtPesonalMessageTable = PesonalMessageUserDefineTable(listInbox);
                        listTransactions = DBInboxMessageListNewTransactionBetway(businessUnit, _filter, dtPesonalMessageTable);
                    }
                    else
                        listTransactions = DBInboxMessageListNewTransaction(businessUnit, _filter, dtMessageIDTable);

                    /*Retrieve valid MessageIDs from Announcement DB*/
                    if (listTransactions.Where(x => x.MessageID != 0).Any())
                    {
                        int countUnread = RemapPMInboxMessagesListItem(listInbox, listTransactions);
                        _TotalUnreadMessagesInList += countUnread;
                    }

                    list = listTransactions;
                }
                else if (_request.MessageTypeID == (int)Enums.PersonalMessageType.Transaction)
                {
                    if (isBetway)
                        list = DBInboxMessageListTransactionBetway(businessUnit, _filter);
                    else
                        list = DBInboxMessageListTransaction(businessUnit, _filter);
                }
                else if (_request.MessageTypeID == (int)Enums.PersonalMessageType.All)
                {
                    /*Retrieve valid MessageIDs from Announcement DB filtered by Language and Applicable Site*/
                    List<InboxMessagesListItem> listTransactions = new List<InboxMessagesListItem>();
                    int language = GetMemberLanguageID(_request, culture);

                    if (isBetway)
                        listInbox = DBInboxMessageListBetway(businessUnit, _filter, GetPMApplicateSiteID(platform), language);
                    else
                        listInbox = DBInboxMessageList(businessUnit, _filter, GetPMApplicateSiteID(platform), language);
                    totalUnreadPersonalMessages = _TotalUnreadMessagesInList;

                    /*Get MessageIDs (NEW) and Records under KYC/Deposit/Withrawal/Bonus/Transfer Categories (OLD) in MemberNotification */
                    DataTable dtMessageIDTable = MessageIDUserDefineTable(listInbox, "MessageID");

                    if (isBetway)
                    {
                        DataTable dtPesonalMessageTable = PesonalMessageUserDefineTable(listInbox);
                        listTransactions = DBInboxMessageListPersonalTransactionBetway(businessUnit, _filter, dtPesonalMessageTable);
                        listTransactions = ConvertDateTimetoUTCforKYCCategory(listTransactions);
                    }
                    else
                    {
                        listTransactions = DBInboxMessageListPersonalTransaction(businessUnit, _filter, dtMessageIDTable);
                    }

                    /*Retrieve valid MessageIDs from Announcement DB*/
                    if (listTransactions.Where(x => x.MessageID != 0).Any())
                    {
                        int countUnread = RemapPMInboxMessagesListItem(listInbox, listTransactions);
                        _TotalUnreadMessagesInList += countUnread;
                    }
                    list = listTransactions;
                }

                _response = new InboxMessagesResponse
                {
                    InboxMessagesListItem = list,
                    TotalGrandRecordCount = _TotalInboxMessagesInList,
                    TotalUnreadCount = _TotalUnreadMessagesInList,
                    TotalUnreadCountClassification = new TotalUnreadCountClassificationPersonalMessage
                    {
                        TotalUnreadPersonalMessage = totalUnreadPersonalMessages,
                        TotalUnreadDepositWithdrawalCount = _TotalUnreadDepositWithdrawalCount,
                        TotalUnreadBonusCount = _TotalUnreadBonusCount
                    }
                };
            }
            catch (Exception ex)
            {
                _response = new InboxMessagesResponse
                {
                    InboxMessagesListItem = list,
                    ErrorMessage = ex.Message.ToString(),
                    TotalGrandRecordCount = 0,
                    TotalUnreadCount = 0,
                    TotalUnreadCountClassification = new TotalUnreadCountClassificationPersonalMessage { TotalUnreadBonusCount = 0, TotalUnreadDepositWithdrawalCount = 0, TotalUnreadPersonalMessage = 0 }
                };
            }
            return _response;
        }

        /// <summary>
        /// Return The instance of <see cref="InboxMessagesResponse"/> for Personal Message 
        /// </summary>
        /// <returns>List of <see cref="InboxMessagesListItem"/>.</returns>
        internal InboxMessagesIndividualDetailResponse InboxMessageIndividualDetail(InboxMessagesIndividualDetailRequest _request)
        {
            InboxMessagesIndividualDetailResponse _response = new InboxMessagesIndividualDetailResponse();
            InboxMessagesDetail _item = new InboxMessagesDetail();

            try
            {
                PersonalMessageFilter pmFilter = new PersonalMessageFilter
                {
                    IndMemberCode = _request.MemberCode,
                    MessageID = _request.MessageID,
                    LanguageID = _request.LanguageID
                };

                _item = DBInboxMessageDetails(pmFilter, null);
                _logger.Trace($"InboxMessageIndividualDetail | PersonalMessageFilter request : {JsonConvert.SerializeObject(_request)} | PersonalMessageFilter result: {JsonConvert.SerializeObject(_item)} ");

                List<MessageRecipient> _messageRecipients = new List<MessageRecipient>
                    {
                        new MessageRecipient {
                            MemberCode = _request.MemberCode,
                            MemberLanguage = _request.LanguageID
                        }
                };

                //Content not exists
                if (_item != null && (_item.Content == String.Empty || string.IsNullOrEmpty(_item.Content)))
                {
                    _UsedTemplateID = _item.UsedTemplateID;

                    //Call Custom Variable Replace Helper, Insert content and Retrieve data
                    List<string> _MemberCode = new List<string>
                    {
                        _request.MemberCode
                    };

                    DataTable _newContentList = DBPersonalMessageContentCreation(_messageRecipients, _request.MessageID, false);
                    bool _contentError = _newContentList.AsEnumerable().Where(c => c.Field<string>("MemberCode").Equals("0")).Count() > 0;

                    _logger.Trace($"InboxMessageIndividualDetail | InboxMessagesIndividualDetailResponse _newContentList : {JsonConvert.SerializeObject(_newContentList)} |InboxMessagesIndividualDetailResponse  _contentError: {JsonConvert.SerializeObject(_contentError)} ");

                    if (!_contentError)
                    {
                        _item = DBInboxMessageDetails(pmFilter, _newContentList);

                        _response = new InboxMessagesIndividualDetailResponse
                        {
                            PersonalMessage = _item
                        };

                    }
                    else
                    {
                        _response = new InboxMessagesIndividualDetailResponse
                        {
                            ErrorMessage = "Unable to retrieve data."
                        };
                    }
                }
                else
                {
                    if (isTargetedBrands)
                        _item = ReplaceCustomVariableForAzureBlobContentAndAppContent(_item, _messageRecipients, false);

                    _response = new InboxMessagesIndividualDetailResponse
                    {
                        PersonalMessage = _item
                    };
                    _logger.Trace($"InboxMessageIndividualDetail | InboxMessagesIndividualDetailResponse _item : {JsonConvert.SerializeObject(_response)}");
                }
            }
            catch (Exception ex)
            {
                _response = new InboxMessagesIndividualDetailResponse
                {
                    PersonalMessage = null,
                    ErrorMessage = ex.Message.ToString(),
                };

            }
            return _response;
        }

        /// <summary>
        /// Update the personal message activity – read, open -- made available for BFF
        /// </summary>
        /// <returns>Result flag</returns>  
        internal InboxMessageUpdateResponse ActionOnInboxMessage(InboxMessageUpdateRequest _request)
        {
            InboxMessageUpdateResponse _response = new InboxMessageUpdateResponse();

            try
            {
                DataTable _dt = new DataTable();
                string memberNotificationIDs = string.Empty;
                if (_request.PersonalMessageUpdateItem != null && _request.PersonalMessageUpdateItem.Any())
                {


                    _dt.Columns.Add("MessageID", typeof(int));
                    _dt.Columns.Add("MemberCode", typeof(string));
                    _dt.Columns.Add("IsOpen", typeof(bool));
                    _dt.Columns.Add("IsRead", typeof(bool));
                    //Message IDs
                    var list = _request.PersonalMessageUpdateItem.Where(x => x.MessageID > 0).ToList();

                    if (list != null)
                    {

                        foreach (var rec in list)
                        {

                            DataRow dr = _dt.NewRow();
                            dr["MessageID"] = rec.MessageID;
                            dr["MemberCode"] = _request.MemberCode;
                            dr["IsOpen"] = rec.IsOpen == null ? false : rec.IsOpen;
                            dr["IsRead"] = rec.IsRead == null ? false : rec.IsRead;
                            _dt.Rows.Add(dr);

                        }
                    }
                    var listMemberNotification = _request.PersonalMessageUpdateItem.Where(x => x.MessageID == 0 && (x.IsOpen == true || x.IsRead == true)).ToList();
                    if (listMemberNotification != null && listMemberNotification.Any())
                        memberNotificationIDs = string.Join(",", listMemberNotification.Select(x => x.MemberNotificationID));
                }

                DBActivityUpdate(_request, _dt);
                if (memberNotificationIDs != "")
                    DBNotificationUpdate(memberNotificationIDs, _request.MemberCode);

                _response = new InboxMessageUpdateResponse
                {
                    Result = true,
                    ErrorMessage = string.Empty
                };
            }
            catch (Exception ex)
            {
                _response = new InboxMessageUpdateResponse
                {
                    Result = false,
                    ErrorMessage = ex.Message.ToString()
                };

            }
            return _response;
        }

        /// <summary>
        /// Get Unread Notification Count
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Unread notification count</returns>
        internal async Task<int> GetUnreadNotificationCountAsync(string membercode)
        {
            using (SqlConnection notificationConn = new SqlConnection(_dbNotificationConnection))
            {
                string sql = @"SELECT [MemberCode],
                                   [Category], 
                                   [Message], 
                                   [Status], 
                                   [CreatedDate]
                            FROM   [dbo].[MemberNotification] WITH (NOLOCK)
                            Where  [CreatedDate] >= DATEADD(DAY, -3, GETDATE()) AND [MemberCode] = @MemberCode AND [Status] = 0";
                try
                {
                    await notificationConn.OpenAsync();
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add(name: "@MemberCode", value: membercode, dbType: DbType.AnsiString, size: 50);
                    IEnumerable<MemberNotification> returnValue = await notificationConn.QueryAsync<MemberNotification>(sql, dynamicParameters);
                    int count = returnValue.Count();
                    return count;
                }
                catch (Exception ex)
                {
                    _logger.Error($"{nameof(GetUnreadNotificationCountAsync)} - Error : {ex}");
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Get All Member Private Notifications By All
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>List of member notification</returns>
        internal async Task<IEnumerable<MemberNotification>> GetAllMemberPrivateNotificationsByAllAsync(string membercode)
        {
            using (SqlConnection notificationConn = new SqlConnection(_dbNotificationConnection))
            {
                string sql = string.Empty;
                try
                {
                    sql = @"SELECT   ID, MemberCode, Category, Message, Status, CreatedDate
                                    FROM     [dbo].[MemberNotification] WITH (NOLOCK) 
                                    WHERE    [CreatedDate] >= DATEADD(DAY, -90, GETDATE()) AND [MemberCode] = @ParamMemberCode 
                                    ORDER BY [CreatedDate] DESC;";

                    await notificationConn.OpenAsync();
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add(name: "@ParamMemberCode", value: membercode, dbType: DbType.AnsiString, size: 50);

                    return await notificationConn.QueryAsync<MemberNotification>(sql, dynamicParameters);
                }
                catch (Exception ex)
                {
                    _logger.Error($"{nameof(GetAllMemberPrivateNotificationsByAllAsync)} - Error : {ex}");
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Get All Member Private Notifications By Past Week
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>List of member notification</returns>
        internal async Task<IEnumerable<MemberNotification>> GetAllMemberPrivateNotificationsByPastWeekAsync(string membercode)
        {
            using (SqlConnection notificationConn = new SqlConnection(_dbNotificationConnection))
            {
                string sql = string.Empty;
                try
                {
                    sql = @"SELECT TOP 3 ID, MemberCode, Category, Message, Status, CreatedDate
                                    FROM         [dbo].[MemberNotification] WITH (NOLOCK) 
                                    WHERE        [CreatedDate] >= DATEADD(DAY, -7, GETDATE()) AND [MemberCode] = @ParamMemberCode 
                                    ORDER BY     [CreatedDate] DESC;";

                    await notificationConn.OpenAsync();
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add(name: "@ParamMemberCode", value: membercode, dbType: DbType.AnsiString, size: 50);

                    return await notificationConn.QueryAsync<MemberNotification>(sql, dynamicParameters);
                }
                catch (Exception ex)
                {
                    _logger.Error($"{nameof(GetAllMemberPrivateNotificationsByPastWeekAsync)} - Error : {ex}");
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Get All Member Private Notifications By This Month
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>List of member notification</returns>
        internal async Task<IEnumerable<MemberNotification>> GetAllMemberPrivateNotificationsByThisMonthAsync(string membercode)
        {
            using (SqlConnection notificationConn = new SqlConnection(_dbNotificationConnection))
            {
                string sql = string.Empty;
                try
                {
                    sql = @"SELECT TOP 3 ID, MemberCode, Category, Message, Status, CreatedDate
                                    FROM         [dbo].[MemberNotification] WITH (NOLOCK)
                                    WHERE        [CreatedDate] >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0) AND [CreatedDate] < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE())+1, 0) AND [MemberCode] = @ParamMemberCode 
                                    ORDER BY     [CreatedDate] DESC;";

                    await notificationConn.OpenAsync();
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add(name: "@ParamMemberCode", value: membercode, dbType: DbType.AnsiString, size: 50);

                    return await notificationConn.QueryAsync<MemberNotification>(sql, dynamicParameters);
                }
                catch (Exception ex)
                {
                    _logger.Error($"{nameof(GetAllMemberPrivateNotificationsByThisMonthAsync)} - Error : {ex}");
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Get Last Read Datetime By Member
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Last Read Datetime By Member</returns>
        internal async Task<DateTime?> GetLastReadByMemberAsync(string membercode)
        {
            using (SqlConnection notificationConn = new SqlConnection(_dbNotificationConnection))
            {
                try
                {
                    await notificationConn.OpenAsync();
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add("@MemberCode", membercode);
                    var notiCmd = await notificationConn.ExecuteScalarAsync(@"GetLastReadDateTimeByMember", dynamicParameters, commandType: CommandType.StoredProcedure);
                    if (notiCmd == null)
                        return null;
                    else
                        return Convert.ToDateTime(notiCmd);
                }
                catch (Exception ex)
                {
                    _logger.Error($"{nameof(GetLastReadByMemberAsync)} - Error : {ex}");
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Set Member Notification To Read
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Number of affected rows</returns>
        internal async Task<int> SetNotificationToReadAsync(string membercode)
        {
            using (SqlConnection notificationConn = new SqlConnection(_dbNotificationConnection))
            {
                try
                {
                    await notificationConn.OpenAsync();
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add("@MemberCode", membercode);
                    dynamicParameters.Add("@CurrentDate", DateTime.Now);
                    dynamicParameters.Add("@return_value", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                    await notificationConn.ExecuteAsync("SetNotificationToRead", dynamicParameters, commandType: CommandType.StoredProcedure);
                    int count = dynamicParameters.Get<int>("return_value");
                    return count;
                }
                catch (Exception ex)
                {
                    _logger.Error($"{nameof(SetNotificationToReadAsync)} - Error : {ex}");
                    throw ex;
                }
            }
        }
        #endregion

        #region Internal Method

        /// <summary>
        /// To remap the records to InboxMessagesListItem class object
        /// </summary>
        /// <param name="listInboxMessage"></param>
        /// <param name="listTransactions"></param>
        /// <returns>Unread Count</returns>
        private int RemapPMInboxMessagesListItem(List<InboxMessagesListItem> listInboxMessage, List<InboxMessagesListItem> listTransactions)
        {
            int countUnread = 0;
            foreach (InboxMessagesListItem trans in listTransactions)
            {
                if (trans.MessageID != null && trans.MessageID != 0)
                {
                    InboxMessagesListItem _rec = listInboxMessage.Where(x => x.MessageID == trans.MessageID).FirstOrDefault();
                    if (_rec != null)
                    {
                        trans.LanguageCode = _rec.LanguageCode;
                        trans.Title = _rec.Title;
                        trans.Content = isTargetedBrands ? string.Empty : _rec.Content;
                        trans.AppTitle = _rec.AppTitle;
                        trans.ApplyAppLinkURL = _rec.ApplyAppLinkURL;
                        trans.AppLinkURL = _rec.AppLinkURL;
                        trans.AppContent = isTargetedBrands ? string.Empty : _rec.AppContent;
                        trans.MessageTypeID = _rec.MessageTypeID;
                        trans.MessageTypeName = _rec.MessageTypeName;
                        trans.MessageTypeOptionID = _rec.MessageTypeOptionID;
                        trans.MessageTypeOptionName = _rec.MessageTypeOptionName;
                        trans.MessageStatusID = _rec.MessageStatusID;
                        trans.MessageStatusName = _rec.MessageStatusName;
                        trans.CreationDate = _rec.CreationDate;
                        trans.UpdatedDate = _rec.UpdatedDate;
                        trans.SendOn = _rec.SendOn;
                        trans.ExpireDate = _rec.ExpireDate;
                        trans.IsOpen = _rec.IsOpen;
                        trans.IsRead = _rec.IsRead;
                        countUnread = (_rec.IsRead == false) ? countUnread++ : countUnread;
                    }
                }
            }

            return countUnread;
        }

        /// <summary>
        /// Get the Content for Azure Blob storage 
        /// </summary>
        /// <param name="messageID"></param>
        /// <param name="creationDate"></param>
        /// <returns>Message of Content</returns>
        private string GetContentForAzureBlob(int messageID, DateTime creationDate, int messageContentLangId, string memberCode = null, int languageId = 0)
        {
            try
            {
                string webContent = string.Empty;
                string languageCode = StringHelper.GetLanguageCode(languageId);
                if (messageContentLangId != 0)
                {
                    webContent = GetDataFromRedis(messageContentLangId, memberCode, languageCode, false);
                    if (string.IsNullOrEmpty(webContent))
                    {
                        webContent = _azureHelper.DownloadFileFromStorage(
                                       _azureHelper.GetBlobFolderPathOfContent(messageContentLangId, creationDate.ToString("yyyyMMdd"))
                                       , _blobContainerPersonalMesssageLang).Result;
                        SetUpdateDataToRedis(messageContentLangId, memberCode, webContent, languageCode, false);
                    }
                    return webContent;
                }
                else
                {
                    if (messageID != 0)
                    {
                        webContent = GetDataFromRedis(messageID, memberCode, languageCode, false);
                        if (string.IsNullOrEmpty(webContent))
                        {
                            webContent = _azureHelper.DownloadFileFromStorage(
                                    _azureHelper.GetBlobFolderPathOfContent(messageID, creationDate.ToString("yyyyMMdd"))
                                    , _blobContainerPersonalMesssage).Result;
                            SetUpdateDataToRedis(messageID, memberCode, webContent, languageCode, false);
                        }
                        return webContent;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | GetContentForAzureBlob | Error {ex}");
            }
            return string.Empty;
        }

        /// <summary>
        /// Get the App Content for Azure Blob storage 
        /// </summary>
        /// <param name="messageID"></param>
        /// <param name="creationDate"></param>
        /// <returns>Message of App Content</returns>
        private string GetAppContentForAzureBlob(int messageID, DateTime creationDate, int messageContentLangId, string memberCode = null, int languageId = 0)
        {
            try
            {
                string appContent = string.Empty;
                string languageCode = StringHelper.GetLanguageCode(languageId);

                if (messageContentLangId != 0)
                {
                    appContent = GetDataFromRedis(messageContentLangId, memberCode, languageCode, true);
                    if (string.IsNullOrEmpty(appContent))
                    {
                        appContent = _azureHelper.DownloadFileFromStorage(
                                    _azureHelper.GetBlobFolderPathOfAppContent(messageContentLangId, creationDate.ToString("yyyyMMdd"))
                                    , _blobContainerPersonalMesssageLang).Result;

                        SetUpdateDataToRedis(messageContentLangId, memberCode, appContent, languageCode, true);
                    }
                    return appContent;
                }
                else
                {
                    if (messageID != 0)
                    {
                        appContent = GetDataFromRedis(messageID, memberCode, languageCode, true);
                        if (string.IsNullOrEmpty(appContent))
                        {
                            appContent = _azureHelper.DownloadFileFromStorage(
                                            _azureHelper.GetBlobFolderPathOfAppContent(messageID, creationDate.ToString("yyyyMMdd"))
                                            , _blobContainerPersonalMesssage).Result;
                            SetUpdateDataToRedis(messageID, memberCode, appContent, languageCode, true);
                        }
                        return appContent;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | GetAppContentForAzureBlob | Error {ex}");
            }
            return string.Empty;
        }

        /// <summary>
        /// To Get ApplicateSite ID
        /// </summary>
        /// <param name="platform"></param>
        /// <returns></returns>
        private string GetPMApplicateSiteID(string platform)
        {
            string applicateSite = null;
            if (!string.IsNullOrEmpty(platform))
            {
                switch (platform.Trim().ToLower())
                {
                    case "desktop":
                        applicateSite = "1";
                        break;
                    case "mobile":
                    case "android":
                    case "ios":
                        applicateSite = "2";
                        break;
                    case "skynet":
                        applicateSite = "3";
                        break;
                    case "sportbook2.0":
                        applicateSite = "4";
                        break;
                }
            }
            return applicateSite;
        }

        /// <summary>
        /// To Get Member Langauge Id
        /// </summary>
        /// <param name="_request"></param>
        /// <param name="culture"></param>
        /// <returns>Return Member Language Id</returns>
        private int GetMemberLanguageID(InboxMessagesRequest _request, string culture)
        {
            try
            {
                int language = GetLanguageID(culture);
                if (language == 0)
                {
                    List<string> memberCode = new List<string>() { _request.MemberCode };

                    List<MessageRecipient> _messageRecipients = GetMessageRecipients(memberCode);

                    language = _messageRecipients.FirstOrDefault().MemberLanguage;
                }

                return language;
            }
            catch (Exception ex)
            {
                _logger.Trace($"GetMemberLanguageID | MemeberCode : {_request.MemberCode} |Fail to get member LanguageID | Error : {ex}");
                return 0;
            }
        }

        /// <summary>
        ///  To replace customer variable 
        /// </summary>
        /// <param name="inboxMessagesDetail"></param>
        /// <param name="messageRecipients"></param>
        /// <param name="filterByLang"></param>
        /// <returns>return InboxMessagesDetail object</returns>
        private InboxMessagesDetail ReplaceCustomVariableForAzureBlobContentAndAppContent(InboxMessagesDetail inboxMessagesDetail, List<MessageRecipient> messageRecipients, bool filterByLang)
        {
            bool isValid = false;
            try
            {
                CustomVariableHelper cvHelper = new CustomVariableHelper(_buCode);
                List<MessageTemplate> messageTemplates = new List<MessageTemplate>() {
                    new MessageTemplate()
                    {
                        Content = WebUtility.UrlDecode(inboxMessagesDetail.Content),
                        AppContent = WebUtility.UrlDecode(inboxMessagesDetail.AppContent),
                        LanguageId = inboxMessagesDetail.LanguageCode.GetValueOrDefault(1),
                        IsDefault = inboxMessagesDetail.MessageContentLangId == 0
                    }
                };

                isValid = cvHelper.IsTemplateMessageOK(messageTemplates);

                if (isValid)
                {
                    List<MessageItem> newContentList = cvHelper.ReplaceCustomVariables(messageTemplates, messageRecipients, _BonusID, _PromotionID, filterByLang);
                    _logger.Trace($"PersonalMessageRepository | ReplaceCustomVariableForAzureBlobContentAndAppcContent | newContentList {JsonConvert.SerializeObject(newContentList)}");

                    newContentList.ForEach(item =>
                    {
                        inboxMessagesDetail.Content = WebUtility.UrlEncode(item.MessageContent);
                        inboxMessagesDetail.AppContent = WebUtility.UrlEncode(item.MessageAppContent);
                    });
                }
                else
                {
                    throw new System.ArgumentException("PersonalMessageRepository | ReplaceCustomVariableForAzureBlobContentAndAppcContent | Unable to create message for selected members. Invalid template content.", "DBPersonalMessageContentCreation");
                }
                return inboxMessagesDetail;
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | ReplaceCustomVariableForAzureBlobContentAndAppcContent | Error {ex}");
                throw ex;
            }
        }

        /// <summary>
        /// Get Content and app content for Azure Blob storage 
        /// </summary>
        /// <param name="personalMessageRecords"></param>
        /// <returns>list of PersonalMessageRecord</returns>
        private List<PersonalMessageRecord> GetContentAndAppContentForAzureBlob(List<PersonalMessageRecord> personalMessageRecords)
        {
            try
            {
                List<int> messageIDs = personalMessageRecords.Select(i => i.MessageID.GetValueOrDefault(0)).Distinct().ToList();

                if (messageIDs != null && messageIDs.Count > 0)
                {
                    foreach (int messageId in messageIDs)
                    {
                        if (messageId != 0)
                        {
                            DateTime creationDate = personalMessageRecords.FirstOrDefault(i => i.MessageID == messageId).CreationDate;
                            string contentByMessageId = GetContentForAzureBlob(messageId, creationDate, 0);
                            string appContentByMessageId = GetAppContentForAzureBlob(messageId, creationDate, 0);

                            personalMessageRecords.Where(i => i.MessageID == messageId).ToList().ForEach(item =>
                            {
                                item.Content = WebUtility.UrlEncode(contentByMessageId);
                                item.AppContent = WebUtility.UrlEncode(appContentByMessageId);
                            });

                            List<int> messageContentLangIds = personalMessageRecords
                                                            .Where(i => i.PersonalMessageLangParentMessageID == messageId)
                                                            .Select(item => item.PersonalMessageLangMessageID.GetValueOrDefault())
                                                            .ToList();

                            if (messageContentLangIds != null && messageContentLangIds.Count > 0)
                            {
                                foreach (int messageContentLangId in messageContentLangIds)
                                {
                                    if (messageContentLangId != 0)
                                    {
                                        personalMessageRecords.Where(i => i.PersonalMessageLangMessageID == messageContentLangId).ToList().ForEach(item =>
                                        {
                                            item.PersonalMessageLangContent = WebUtility.UrlEncode(GetContentForAzureBlob(0, creationDate, messageContentLangId));

                                            item.PersonalMessageLangAppContent = WebUtility.UrlEncode(GetAppContentForAzureBlob(0, creationDate, messageContentLangId));
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | GetContentAndAppContentForAzureBlob | Error {ex}");
            }
            return personalMessageRecords;
        }

        /// <summary>
        /// Get language Id from DB
        /// </summary>
        /// <param name="culture"></param>
        /// <returns>language id</returns>
        public int GetLanguageID(string culture)
        {
            try
            {
                string sql = "SELECT ID FROM LANGUAGE WITH(NOLOCK) WHERE LanguageCode = @culture";
                int result = 0;
                using (SqlConnection connection = new SqlConnection(_dbLinkedServerConnection))
                {
                    connection.Open();
                    var dynamicParameter = new DynamicParameters();
                    dynamicParameter.Add("@culture", culture);
                    result = connection.Query<int>(sql, dynamicParameter).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.Trace($"GetLanguageID | Fail to get Language Id from database | Error {ex}");
                return 0;
            }
        }

        /// <summary>
        /// add the data to redis
        /// </summary>
        /// <param name="messageID"></param>
        /// <param name="memberCode"></param>
        /// <param name="value"></param>
        /// <param name="languageCode"></param>
        /// <param name="isAppContent"></param>
        /// <returns>return boolean after insert to redis</returns>
        private bool SetUpdateDataToRedis(int messageID, string memberCode, string value, string languageCode, bool isAppContent)
        {
            try
            {
                if (string.IsNullOrEmpty(memberCode))
                    return false;
                if (isAppContent)
                    return _redisRepository.SetUpdateCacheDateFor(string.Format(appContentKey, _buCode, languageCode, memberCode, messageID), value);
                else
                    return _redisRepository.SetUpdateCacheDateFor(string.Format(contentKey, _buCode, languageCode, memberCode, messageID), value);
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | CreateContentInRedis | Error {ex}");
            }
            return false;
        }

        /// <summary>
        /// To retrive the data from redis
        /// </summary>
        /// <param name="messageID"></param>
        /// <param name="memberCode"></param>
        /// <param name="languageCode"></param>
        /// <param name="isAppContent"></param>
        /// <returns> return string of data</returns>
        private string GetDataFromRedis(int messageID, string memberCode, string languageCode, bool isAppContent)
        {
            try
            {
                if (string.IsNullOrEmpty(memberCode) && messageID != 0)
                    return string.Empty;

                if (isAppContent)
                    return _redisRepository.GetCacheDataFor<string>(string.Format(appContentKey, _buCode, languageCode, memberCode, messageID));
                else
                    return _redisRepository.GetCacheDataFor<string>(string.Format(contentKey, _buCode, languageCode, memberCode, messageID));
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | GetContentFromRedis | Error {ex}");
            }
            return string.Empty;
        }


        #region Lookup Data

        /// <summary>
        /// Connects to DB and retrieves BackOfficeDB.tblLookupPersonalMessageDocType data
        /// </summary>
        /// <returns>List of PersonalMessageDocumentType</returns>
        private List<PersonalMessageDocumentType> PersonalMessageDocumentTypeList()
        {
            List<PersonalMessageDocumentType> _list = new List<PersonalMessageDocumentType>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_LookupPersonalMessageDocType";
                        command.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _list.Add(new PersonalMessageDocumentType
                                {
                                    ID = StringHelper.GetInt(reader["PersonalMessageDocTypeID"]),
                                    Name = StringHelper.GetString(reader["PersonalMessageDocTypeName"]),
                                    IsActive = StringHelper.GetBoolean(reader["IsActive"]),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    CreatedBy = StringHelper.GetString(reader["CreateBy"].ToString())
                                });

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves BackOfficeDB.tblLookupPersonalMessageDeliveryState data
        private List<PersonalMessageDeliveryState> PersonalMessageDeliveryState()
        {
            List<PersonalMessageDeliveryState> _list = new List<PersonalMessageDeliveryState>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_LookupPersonalMessageDeliveryState";
                        command.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _list.Add(new PersonalMessageDeliveryState
                                {
                                    ID = StringHelper.GetInt(reader["PersonalMessageDeliveryStateID"]),
                                    Name = StringHelper.GetString(reader["PersonalMessageDeliveryStateName"]),
                                    IsActive = StringHelper.GetBoolean(reader["IsActive"]),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    CreatedBy = StringHelper.GetString(reader["CreateBy"].ToString())
                                });

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves BackOfficeDB.tblLookupMessageTypeOption data
        internal PersonalMessageTypeOptionResponse PersonalMessageTypeOption(int messageTypeID = 0)
        {
            PersonalMessageTypeOptionResponse response = new PersonalMessageTypeOptionResponse();
            List<PersonalMessageTypeOption> _list = new List<PersonalMessageTypeOption>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_LookupPersonalMessageTypeOption";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageTypeID", SqlDbType.Int) { Value = messageTypeID });
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _list.Add(new PersonalMessageTypeOption
                                {
                                    ID = StringHelper.GetInt(reader["MessageTypeOptionID"]),
                                    Name = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                    IsActive = StringHelper.GetBoolean(reader["IsActive"])
                                });

                            }
                        }

                        response.PersonalMessageTypeOptions = _list;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("PersonalMessageRepository | PersonalMessageTypeOption Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                response = new PersonalMessageTypeOptionResponse
                {
                    PersonalMessageTypeOptions = null,
                    ErrorMessage = ex.Message.ToString()
                };
                return response;
            }


            return response;
        }
        #endregion

        #region Personal Message Listing

        /// <summary>
        /// Connects to DB and retrieves BackOfficeDB.tblPersonalMessage data with DocumentTypeID = 2 [Template], 
        /// Filter tblPersonalMessage.MessageID
        /// </summary>
        /// <param name="_filter"></param>
        /// <param name="_documentTypeID"></param>
        /// <returns>Lisst of PersonalMessageTemplate</returns>
        private List<PersonalMessageTemplate> DBListTemplate(PersonalMessageFilter _filter, int _documentTypeID = 0)
        {
            _logger.Info($"PersonalMessageRepository | DBListTemplate | PersonalMessageFilter request : {JsonConvert.SerializeObject(_filter)}");

            _TotalRecordsinList = 0;

            List<PersonalMessageTemplate> _list = new List<PersonalMessageTemplate>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection)) //
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageRetrievalByMemberCode_V1"
                                              : "dbo.sp_PersonalMessageRetrievalByMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@UsedTemplateID", SqlDbType.Int) { Value = _filter.UsedTemplateID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DocTypeID", SqlDbType.Int) { Value = _documentTypeID });
                        command.Parameters.Add(new SqlParameter("@MessageTypeID", SqlDbType.Int) { Value = _filter.MessageTypeID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageStatusID", SqlDbType.Int) { Value = _filter.MessageStatusID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DeliveryStateID", SqlDbType.Int) { Value = _filter.DeliveryStateID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@Headline", SqlDbType.NVarChar) { Value = _filter.Headline });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.MemberCode });

                        if (_filter.UpdatedDateFrom != null)
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", _filter.UpdatedDateFrom?.ToString("yyyy-MM-dd")));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", SqlDbType.DateTime) { Value = DBNull.Value });
                        }

                        if (_filter.UpdatedDateTo != null)
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", _filter.UpdatedDateTo?.ToString("yyyy-MM-dd")));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", SqlDbType.DateTime) { Value = DBNull.Value });
                        }


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                PersonalMessageTemplate _item = new PersonalMessageTemplate
                                {
                                    MessageID = StringHelper.GetInt(reader["MessageID"]),
                                    ApplicableSite = StringHelper.GetString(reader["ApplicableSite"]),
                                    LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                    Content = isTargetedBrands
                                              ? WebUtility.UrlEncode(GetContentForAzureBlob(Convert.ToInt32(reader["MessageID"]), StringHelper.GetDate(reader["CreationDate"]), 0))
                                              : WebUtility.UrlEncode(StringHelper.GetString(reader["Content"])),
                                    Headline = StringHelper.GetString(reader["Headline"]),
                                    PushNotification = StringHelper.GetString(reader["PushNotification"]),
                                    MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                    MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                    MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                    MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                    ApplyAppLinkURL = StringHelper.GetBoolean(reader["ApplyAppLinkURL"]),
                                    AppLinkURL = StringHelper.GetString(reader["AppLinkURL"]),
                                    AppContent = isTargetedBrands
                                                 ? WebUtility.UrlEncode(GetAppContentForAzureBlob(Convert.ToInt32(reader["MessageID"]), StringHelper.GetDate(reader["CreationDate"]), 0))
                                                 : WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                    MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                    MessageStatusName = StringHelper.GetString(reader["MessageStatusName"]),
                                    DeliveryStateID = StringHelper.GetNullableInt(reader["DeliveryStateID"]),
                                    DeliveryStateName = StringHelper.GetString(reader["DeliveryStateName"]),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"])
                                };

                                _TotalRecordsinList = StringHelper.GetInt(reader["TotalRecords"]);

                                _item.PersonalMessageTemplateLang = PersonalMessageTemplateLangList(_item);

                                _list.Add(_item);

                            }
                            _logger.Info($"PersonalMessageRepository | DBListTemplate | Number of records sp_PersonalMessageRetrievalByMemberCode {_TotalRecordsinList}");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | DBListTemplate Error: {ex} | Error message: {ex.Message}");
                throw ex;
            }
            return _list;
        }


        private List<PersonalMessageTemplate> DBListTemplateV1(PersonalMessageFilter _filter, int _documentTypeID = 0)
        {
            _logger.Info($"PersonalMessageRepository | DBListTemplateV1 | PersonalMessageFilter request : {JsonConvert.SerializeObject(_filter)}");
            _TotalRecordsinList = 0;

            List<PersonalMessageTemplate> _list = new List<PersonalMessageTemplate>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection)) 
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageRetrievalByMemberCode_V1"
                                              : "dbo.sp_PersonalMessageRetrievalByMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@UsedTemplateID", SqlDbType.Int) { Value = _filter.UsedTemplateID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DocTypeID", SqlDbType.Int) { Value = _documentTypeID });
                        command.Parameters.Add(new SqlParameter("@MessageTypeID", SqlDbType.Int) { Value = _filter.MessageTypeID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageStatusID", SqlDbType.Int) { Value = _filter.MessageStatusID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DeliveryStateID", SqlDbType.Int) { Value = _filter.DeliveryStateID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@Headline", SqlDbType.NVarChar) { Value = _filter.Headline });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.MemberCode });

                        if (_filter.UpdatedDateFrom != null)
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", _filter.UpdatedDateFrom?.ToString("yyyy-MM-dd")));
                        else
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", SqlDbType.DateTime) { Value = DBNull.Value });

                        if (_filter.UpdatedDateTo != null)
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", _filter.UpdatedDateTo?.ToString("yyyy-MM-dd")));
                        else
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", SqlDbType.DateTime) { Value = DBNull.Value });


                        using (SqlDataReader reader = command.ExecuteReader())
                        { 
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    if (_list.Count < 1)
                                    {
                                        PersonalMessageTemplate _item = new PersonalMessageTemplate
                                        {
                                            MessageID = StringHelper.GetInt(reader["MessageID"]),
                                            ApplicableSite = StringHelper.GetString(reader["ApplicableSite"]),
                                            LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                            Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                            Content = isTargetedBrands
                                                      ? WebUtility.UrlEncode(GetContentForAzureBlob(Convert.ToInt32(reader["MessageID"]), StringHelper.GetDate(reader["CreationDate"]), 0))
                                                      : WebUtility.UrlEncode(StringHelper.GetString(reader["Content"])),
                                            Headline = StringHelper.GetString(reader["Headline"]),
                                            PushNotification = StringHelper.GetString(reader["PushNotification"]),
                                            MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                            MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                            MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                            MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                            AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                            ApplyAppLinkURL = StringHelper.GetBoolean(reader["ApplyAppLinkURL"]),
                                            AppLinkURL = StringHelper.GetString(reader["AppLinkURL"]),
                                            AppContent = isTargetedBrands
                                                         ? WebUtility.UrlEncode(GetAppContentForAzureBlob(Convert.ToInt32(reader["MessageID"]), StringHelper.GetDate(reader["CreationDate"]), 0))
                                                         : WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                            MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                            MessageStatusName = StringHelper.GetString(reader["MessageStatusName"]),
                                            DeliveryStateID = StringHelper.GetNullableInt(reader["DeliveryStateID"]),
                                            DeliveryStateName = StringHelper.GetString(reader["DeliveryStateName"]),
                                            CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                            UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"])
                                        };

                                        _TotalRecordsinList = StringHelper.GetInt(reader["TotalRecords"]);

                                        _item.PersonalMessageTemplateLang = PersonalMessageTemplateLangList(_item);

                                        _list.Add(_item);
                                        break;
                                    }
                                }
                                _logger.Info($"PersonalMessageRepository | DBListTemplateV1 | Number of records sp_PersonalMessageRetrievalByMemberCode {_TotalRecordsinList}");
                            }
                            else
                            {
                                _logger.Error($"PersonalMessageRepository | DBListTemplateV1 | No records found");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | DBListTemplateV1 Error: {ex} | Error message: {ex.Message}");
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves BackOfficeDB.tblPersonalMessage data with DocumentTypeID = 1 [Message], Filter tblPersonalMessageActivity.PersonalMessageID

        /// <summary>
        /// Connects to DB and retrieves BackOfficeDB.tblPersonalMessage data with DocumentTypeID = 1 [Message], 
        /// Filter tblPersonalMessageActivity.PersonalMessageID
        /// </summary>
        /// <param name="_filter"></param>
        /// <param name="_documentTypeID"></param>
        /// <returns> List of PersonalMessageClass </returns>
        private List<PersonalMessageClass> DBList(PersonalMessageFilter _filter, int _documentTypeID = 0)
        {
            _TotalRecordsinList = 0;

            List<PersonalMessageClass> _list = new List<PersonalMessageClass>();
            try
            {    

                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();

                    using (SqlCommand command = connection.CreateCommand())
                    {  
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageRetrievalByMemberCode_V1"
                                              : "dbo.sp_PersonalMessageRetrievalByMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@LanguageCode", SqlDbType.Int) { Value = _filter.LanguageCode ?? 0 });
                        command.Parameters.Add(new SqlParameter("@isPredefined", SqlDbType.Int){ Value = _filter.isPredefined??0});
                        command.Parameters.Add(new SqlParameter("@UsedTemplateID", SqlDbType.Int) { Value = _filter.UsedTemplateID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DocTypeID", SqlDbType.Int) { Value = _documentTypeID });
                        command.Parameters.Add(new SqlParameter("@MessageTypeID", SqlDbType.Int) { Value = _filter.MessageTypeID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageStatusID", SqlDbType.Int) { Value = _filter.MessageStatusID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DeliveryStateID", SqlDbType.Int) { Value = _filter.DeliveryStateID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@SortBy", SqlDbType.NVarChar) { Value = _filter.SortBy });
                        command.Parameters.Add(new SqlParameter("@SortOrder", SqlDbType.Bit) { Value = _filter.SortOrder  });
                        command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar) { Value = _filter.Title });
                        command.Parameters.Add(new SqlParameter("@Headline", SqlDbType.NVarChar) { Value = _filter.Headline });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = (_filter.MemberCode != null && _filter.MemberCode.Count > 0) ? string.Join(",", _filter.MemberCode) : string.Empty });
                        if (_filter.UpdatedDateFrom != null)
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", _filter.UpdatedDateFrom));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", SqlDbType.DateTime) { Value = DBNull.Value });
                        }
                        if (_filter.UpdatedDateTo != null)
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", _filter.UpdatedDateTo));
                            //command.Parameters.Add(new SqlParameter("@UpdatedDateTo", _filter.UpdatedDateTo?.ToString("yyyy-MM-dd")));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", SqlDbType.DateTime) { Value = DBNull.Value });
                        }


                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {                             
                                PersonalMessageClass _item = new PersonalMessageClass
                                {
                                    MessageID = StringHelper.GetInt(reader["MessageID"]),
                                    ApplicableSite = StringHelper.GetString(reader["ApplicableSite"]),
                                    ApplicableSiteName = StringHelper.GetString(reader["ApplicableSiteName"]),
                                    LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                    Headline = StringHelper.GetString(reader["Headline"]),
                                    PushNotification = StringHelper.GetString(reader["PushNotification"]),
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                    Content = isTargetedBrands
                                              ? WebUtility.UrlEncode(GetContentForAzureBlob(Convert.ToInt32(reader["MessageID"]), StringHelper.GetDate(reader["CreationDate"]), 0))
                                              : WebUtility.UrlEncode(StringHelper.GetString(reader["Content"])),
                                    MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                    MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                    MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                    MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                    ApplyAppLinkURL = StringHelper.GetBoolean(reader["ApplyAppLinkURL"]),
                                    AppLinkURL = StringHelper.GetString(reader["AppLinkURL"]),
                                    AppContent = isTargetedBrands
                                                 ? WebUtility.UrlEncode(GetAppContentForAzureBlob(Convert.ToInt32(reader["MessageID"]), StringHelper.GetDate(reader["CreationDate"]), 0))
                                                 : WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                    MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                    MessageStatusName = StringHelper.GetString(reader["MessageStatusName"]),
                                    DeliveryStateID = StringHelper.GetNullableInt(reader["DeliveryStateID"]),
                                    DeliveryStateName = StringHelper.GetString(reader["DeliveryStateName"]),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                    CreateBy= StringHelper.GetString(reader["CreateBy"]),
                                    UpdatedBy= StringHelper.GetString(reader["ModifiedBy"]),
                                    TotalReadCount = StringHelper.GetInt(reader["TotalReadCount"]),
                                    TotalOpenCount = StringHelper.GetInt(reader["TotalOpenCount"]),
                                    SendOn = StringHelper.GetNullableDate(reader["SendDate"]),
                                    ExpireDate = StringHelper.GetNullableDate(reader["ExpireDate"]),
                                    SendTo = StringHelper.GetString(reader["SendTo"]),
                                    ExpireAfterDays= StringHelper.GetInt(reader["ExpireAfterDays"]),
                                    ExpireOnOption= StringHelper.GetInt(reader["ExpireOnOption"]),
                                    SendToOption = StringHelper.GetInt(reader["SendToOption"]),
                               
                            };
                                _TotalRecordsinList = StringHelper.GetInt(reader["TotalRecords"]);

                                _item.PersonalMessageLang = PersonalMessageLangList(_item);

                                _list.Add(_item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | DBList Error: {ex} | Error message: {ex.Message}");
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves BackOfficeDB.tblPersonalMessage/tblPersonalMessageLang/Pre-DefinedMembers
        // Returns serialized data for DBPersonalMessageTransactionInsertion
        internal PersonalMessageTransactionItem DBListMessage(PersonalMessageCreationRequest _filter, int _newmessageID)
        {
            PersonalMessageTransactionItem _trans = new PersonalMessageTransactionItem();

            PersonalMessageTransactionClass _cls = new PersonalMessageTransactionClass
            {
                PersonalMessage = new PersonalMessageSingle(),
                PersonalMessageLang = new List<PersonalMessageLangSingle>(),
                PersonalMessagePreDefinedMember = new List<PersonalMessagePreDefinedMemberSingle>()
            };

            PersonalMessageSingle _item = new PersonalMessageSingle();
            List<PersonalMessageLangSingle> _itemLang = new List<PersonalMessageLangSingle>();
            List<PersonalMessagePreDefinedMemberSingle> _itemMember = new List<PersonalMessagePreDefinedMemberSingle>();

            try
            {
                DataTable _dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageAnnouncementRetrieveByMessageID_V1"
                                              : "dbo.sp_PersonalMessageAnnouncementRetrieveByMessageID";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.TemplateID });
                        command.Parameters.Add(new SqlParameter("@IsAnnouncement", SqlDbType.Bit) { Value = 0 });
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            _dataTable = new DataTable();
                            _dataTable.Load(reader);
                        }

                        if (_dataTable != null && _dataTable.Rows.Count > 0)
                        {
                            var row = _dataTable.Rows[0];

                            //Construct PersonalMessage 
                            _item = new PersonalMessageSingle
                            {
                                MessageID = StringHelper.GetInt(row["MessageID"]),
                                ApplicableSite = StringHelper.GetString(row["ApplicableSite"]),
                                LanguageCode = StringHelper.GetInt(row["LanguageCode"]),
                                Headline = StringHelper.GetString(row["Headline"]),
                                PushNotification = StringHelper.GetString(row["PushNotification"]),
                                Title = StringHelper.GetString(row["Title"]),
                                Content = isTargetedBrands
                                          ? GetContentForAzureBlob(Convert.ToInt32(row["MessageID"]), StringHelper.GetDate(row["CreationDate"]), 0)
                                          : StringHelper.GetString(row["Content"]),
                                IsShow = StringHelper.GetBoolean(row["IsShow"]),
                                IsDeleted = StringHelper.GetBoolean(row["IsDeleted"]),
                                DocTypeID = StringHelper.GetNullableInt(row["DocTypeID"]),
                                MessageTypeID = StringHelper.GetNullableInt(row["MessageTypeID"]),
                                MessageTypeOptionID = StringHelper.GetNullableInt(row["MessageTypeOptionID"]),
                                AppTitle = StringHelper.GetString(row["AppTitle"]),
                                ApplyAppLinkURL = StringHelper.GetBoolean(row["ApplyAppLinkURL"]),
                                AppLinkURL = StringHelper.GetString(row["AppLinkURL"]),
                                AppContent = isTargetedBrands
                                             ? GetAppContentForAzureBlob(Convert.ToInt32(row["MessageID"]), StringHelper.GetDate(row["CreationDate"]), 0)
                                             : StringHelper.GetString(row["AppContent"]),
                                MessageStatusID = StringHelper.GetNullableInt(row["MessageStatusID"]),
                                DeliveryStateID = StringHelper.GetNullableInt(row["DeliveryStateID"]),
                                CreationDate = StringHelper.GetDate(row["CreationDate"]),
                                CreateBy = StringHelper.GetString(row["CreateBy"]),
                                UpdatedDate = StringHelper.GetNullableDate(row["ModifiedDate"]),
                                UpdatedBy = StringHelper.GetString(row["ModifiedBy"]),
                            };

                            //Construct PersonalMessageLang


                            _itemLang = (from DataRow rowLang in _dataTable.Rows
                                         where rowLang["PersonalMessageLangID"] != null
                                         select new PersonalMessageLangSingle
                                         {
                                             MessageID = StringHelper.GetNullableInt(rowLang["PersonalMessageLangID"]),
                                             ParentMessageID = StringHelper.GetNullableInt(rowLang["PersonalMessageLangParentMessageID"]),
                                             LanguageCode = StringHelper.GetNullableInt(rowLang["PersonalMessageLangLanguageCode"]),
                                             Title = StringHelper.GetString(rowLang["PersonalMessageLangTitle"]),
                                             Content = isTargetedBrands
                                                       ? GetContentForAzureBlob(0, StringHelper.GetDate(rowLang["CreationDate"]), Convert.ToInt32(rowLang["PersonalMessageLangID"]))
                                                       : StringHelper.GetString(rowLang["PersonalMessageLangContent"]),
                                             AppTitle = StringHelper.GetString(rowLang["PersonalMessageLangAppTitle"]),
                                             ApplyAppLinkURL = StringHelper.GetBoolean(rowLang["PersonalMessageLangApplyAppLinkURL"]),
                                             AppLinkURL = StringHelper.GetString(rowLang["PersonalMessageLangAppLinkURL"]),
                                             AppContent = isTargetedBrands
                                                          ? GetAppContentForAzureBlob(0, StringHelper.GetDate(row["CreationDate"]), Convert.ToInt32(rowLang["PersonalMessageLangID"]))
                                                          : StringHelper.GetString(rowLang["PersonalMessageLangAppContent"]),
                                             CreationDate = StringHelper.GetNullableDate(rowLang["PersonalMessageLangCreationDate"]),
                                             UpdatedDate = StringHelper.GetNullableDate(rowLang["PersonalMessageLangModifiedDate"]),
                                             CreateBy = StringHelper.GetString(rowLang["PersonalMessageLangCreateBy"]),
                                             UpdatedBy = StringHelper.GetString(rowLang["PersonalMessageLangModifiedBy"]),

                                         }).ToList();

                            //Construct Pre-Defined Member
                            if (row["PreDefinedMembers"] != null)
                            {
                                _itemMember = (from _rowMember in row["PreDefinedMembers"].ToString().Split(',')
                                               select new PersonalMessagePreDefinedMemberSingle
                                               {
                                                   MessageID = StringHelper.GetInt(row["MessageID"]),
                                                   MemberCode = StringHelper.GetString(_rowMember)
                                               }).ToList();
                            }


                            //Construct PersonalMessageTransactionItem object
                            _trans.MessageID = _newmessageID;
                            _trans.UsedTemplateID = _filter.TemplateID;
                            _trans.Request = JsonConvert.SerializeObject(_filter);
                        }
                        else
                        {
                            throw new ArgumentException("Unable to retrieve message", "DBListMessage");
                        }
                    }
                }

                _cls = new PersonalMessageTransactionClass
                {
                    PersonalMessage = _item,
                    PersonalMessageLang = _itemLang,
                    PersonalMessagePreDefinedMember = _itemMember
                };

                _trans.MessageJSON = JsonConvert.SerializeObject(_cls);
                _trans.MessageActionTypeID = (int)Enums.MessageTransactionType.Create;
                _trans.RequesterIP = HttpContext.Current.Request.UserHostAddress;

            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | DBListMessage Error: {ex} | Error message: {ex.Message}");
                throw ex;
            }
            return _trans;
        }

        // Connects to DB and retrieves BackOfficeDB.tblPersonalMessage/tblPersonalMessageLang/Pre-DefinedMembers
        // Filters by Message ID and IsAnnouncement flag
        private List<PersonalMessageRecord> DBListByMessageID(PersonalMessageRecordRequest _filter)
        {
            List<PersonalMessageRecord> _list = new List<PersonalMessageRecord>();

            try
            {
                DataTable _dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageAnnouncementRetrieveByMessageID_V1"
                                              : "dbo.sp_PersonalMessageAnnouncementRetrieveByMessageID";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID });
                        command.Parameters.Add(new SqlParameter("@IsAnnouncement", SqlDbType.Bit) { Value = false });
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            _dataTable = new DataTable();
                            _dataTable.Load(reader);
                        }

                        //Construct PersonalMessageRecord
                        _list = (from DataRow row in _dataTable.Rows
                                 select new PersonalMessageRecord
                                 {
                                     MessageID = StringHelper.GetInt(row["MessageID"]),
                                     ApplicableSite = StringHelper.GetString(row["ApplicableSite"]),
                                     LanguageCode = StringHelper.GetInt(row["LanguageCode"]),
                                     Headline = StringHelper.GetString(row["Headline"]),
                                     PushNotification = StringHelper.GetString(row["PushNotification"]),
                                     Title = WebUtility.UrlEncode(StringHelper.GetString(row["Title"])),
                                     Content = isTargetedBrands
                                               ? string.Empty
                                               : WebUtility.UrlEncode(StringHelper.GetString(row["Content"])),
                                     IsShow = StringHelper.GetBoolean(row["IsShow"]),
                                     IsDeleted = StringHelper.GetBoolean(row["IsDeleted"]),
                                     DocTypeID = StringHelper.GetNullableInt(row["DocTypeID"]),
                                     MessageTypeID = StringHelper.GetNullableInt(row["MessageTypeID"]),
                                     MessageTypeOptionID = StringHelper.GetNullableInt(row["MessageTypeOptionID"]),
                                     AppTitle = WebUtility.UrlEncode(StringHelper.GetString(row["AppTitle"])),
                                     ApplyAppLinkURL = StringHelper.GetBoolean(row["ApplyAppLinkURL"]),
                                     AppLinkURL = StringHelper.GetString(row["AppLinkURL"]),
                                     AppContent = isTargetedBrands
                                                  ? string.Empty
                                                  : WebUtility.UrlEncode(StringHelper.GetString(row["AppContent"])),
                                     MessageStatusID = StringHelper.GetNullableInt(row["MessageStatusID"]),
                                     DeliveryStateID = StringHelper.GetNullableInt(row["DeliveryStateID"]),
                                     CreationDate = StringHelper.GetDate(row["CreationDate"]),
                                     CreateBy = StringHelper.GetString(row["CreateBy"]),
                                     UpdatedDate = StringHelper.GetNullableDate(row["ModifiedDate"]),
                                     UpdatedBy = StringHelper.GetString(row["ModifiedBy"]),
                                     SendOn = StringHelper.GetNullableDate(row["SendDate"]),
                                     SendOnOption = StringHelper.GetNullableInt(row["SendOnOption"]),
                                     ExpireDate = StringHelper.GetNullableDate(row["ExpireDate"]),
                                     ExpireOnOption = StringHelper.GetNullableInt(row["ExpireOnOption"]),
                                     ExpireAfterDays = StringHelper.GetNullableInt(row["ExpireAfterDays"]),
                                     PersonalMessageLangMessageID = StringHelper.GetNullableInt(row["PersonalMessageLangID"]),
                                     PersonalMessageLangParentMessageID = StringHelper.GetNullableInt(row["PersonalMessageLangParentMessageID"]),
                                     PersonalMessageLangLanguageCode = StringHelper.GetNullableInt(row["PersonalMessageLangLanguageCode"]),
                                     PersonalMessageLangTitle = WebUtility.UrlEncode(StringHelper.GetString(row["PersonalMessageLangTitle"])),
                                     PersonalMessageLangContent = isTargetedBrands
                                                                  ? string.Empty
                                                                  : WebUtility.UrlEncode(StringHelper.GetString(row["PersonalMessageLangContent"])),
                                     PersonalMessageLangAppTitle = WebUtility.UrlEncode(StringHelper.GetString(row["PersonalMessageLangAppTitle"])),
                                     PersonalMessageLangApplyAppLinkURL = StringHelper.GetBoolean(row["PersonalMessageLangApplyAppLinkURL"]),
                                     PersonalMessageLangAppLinkURL = StringHelper.GetString(row["PersonalMessageLangAppLinkURL"]),
                                     PersonalMessageLangAppContent = isTargetedBrands
                                                                      ? string.Empty
                                                                      : WebUtility.UrlEncode(StringHelper.GetString(row["PersonalMessageLangAppContent"])),
                                     PersonalMessageLangCreationDate = StringHelper.GetNullableDate(row["PersonalMessageLangCreationDate"]),
                                     PersonalMessageLangUpdatedDate = StringHelper.GetNullableDate(row["PersonalMessageLangModifiedDate"]),
                                     PersonalMessageLangCreateBy = StringHelper.GetString(row["PersonalMessageLangCreateBy"]),
                                     PersonalMessageLangUpdatedBy = StringHelper.GetString(row["PersonalMessageLangModifiedBy"]),
                                     PreDefinedMembers = StringHelper.GetString(row["PredefinedMembers"]),
                                     SendToOption = StringHelper.GetNullableInt(row["SendToOption"]),
                                     SalesForceRefID = StringHelper.GetString(row["SalesForceRefID"]),
                                     CreationChannelID = StringHelper.GetInt(row["CreationChannelID"])
                                 }).ToList();

                    }
                }

                if (isTargetedBrands)
                    _list = GetContentAndAppContentForAzureBlob(_list);

                _logger.Trace("PersonalMessageRepository | DBListByMessageID | DBAnnouncementSecondaryConnection {0} | request {1} | list {2}", JsonConvert.SerializeObject(_filter), _dbAnnouncementSecondaryConnection, JsonConvert.SerializeObject(_list));

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("PersonalMessageRepository | DBListByMessageID Error: {0} | Error message: {1}, Stack Trace {2} | DBAnnouncementSecondaryConnection {3} | request {4} ", ex, ex.Message, ex.StackTrace.ToString(), JsonConvert.SerializeObject(_filter), _dbAnnouncementSecondaryConnection));
                throw ex;
            }
            return _list;
        }
        #endregion

        // Connects to DB and retrieves BackOfficeDB.tblPersonalMessage list and tblPersonalMessageActivity
        #region Inbox Message Listing
        private List<InboxMessagesListItem> DBInboxMessageList(BusinessUnit businessUnit, PersonalMessageFilter _filter, string platform, int languageCode = 0)
        {
            var totalUnread = 0;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageListRetrievalBySingleMemberCode_V1"
                                              : "dbo.sp_PersonalMessageListRetrievalBySingleMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@MessageTypeID", SqlDbType.Int) { Value = _filter.MessageTypeID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@ApplicableSite", SqlDbType.VarChar) { Value = platform });
                        command.Parameters.Add(new SqlParameter("@LanguageCode", SqlDbType.Int) { Value = languageCode });

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MessageID = StringHelper.GetInt(reader["MessageID"]),
                                    LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                    Content = isTargetedBrands
                                              ? string.Empty
                                              : WebUtility.UrlEncode(StringHelper.GetString(reader["Content"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                    ApplyAppLinkURL = StringHelper.GetBoolean(reader["ApplyAppLinkURL"]),
                                    AppLinkURL = StringHelper.GetString(reader["AppLinkURL"]),
                                    AppContent = isTargetedBrands
                                                 ? string.Empty
                                                 : WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                    MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                    MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                    MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                    MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                    MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                    MessageStatusName = StringHelper.GetString(reader["PersonalMessageStatusName"]),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                    SendOn = StringHelper.GetNullableDate(reader["SendDate"]),
                                    ExpireDate = StringHelper.GetNullableDate(reader["ExpireDate"]),
                                    IsOpen = StringHelper.GetBoolean(reader["IsOpen"]),
                                    IsRead = StringHelper.GetBoolean(reader["IsRead"]),
                                    MessageContentLangId = isTargetedBrands ? StringHelper.GetInt(reader["MessageContentLangId"]) : 0
                                };

                                totalUnread = StringHelper.GetInt(reader["TotalUnreadRecords"]);

                                _list.Add(_item);
                            }
                        }
                    }
                }

                _TotalUnreadMessagesInList = _TotalUnreadMessagesInList + totalUnread;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves NotificationDB.MemberNotification list of New Implementation
        private List<InboxMessagesListItem> DBInboxMessageListNewTransaction(BusinessUnit businessUnit, PersonalMessageFilter _filter, DataTable messageIDTable)
        {
            _TotalInboxMessagesInList = 0;
            var totalUnread = 0;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbNotificationConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        bool isBetway = businessUnit == BusinessUnit.BETWAY;
                        command.CommandText = isBetway
                                                ? "dbo.sp_BwMemberNotificationRetrievalbyMemberCode"
                                                : "dbo.sp_MemberNotificationRetrievalbyMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        if (isBetway)
                        {
                            command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.VarChar) { Value = _filter.MessageTypeOptionIDList ?? "0" });
                            if (_filter.MessageTypeOptionIDList.Contains("0") || _filter.MessageTypeOptionIDList.Contains(((int)Enums.PersonalMessageTypeOptionLookup.General).ToString()))
                            {
                                command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.KYC) });
                            }

                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });

                            //FQS-3 to add FQS freebat at personal and filter function 
                            if (businessUnit == BusinessUnit.FUN88)
                            {
                                string value = string.Empty;
                                switch (_filter.MessageTypeOptionID)
                                {
                                    case (int)Enums.PersonalMessageTypeOption.Freebet:
                                        value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Freebet);
                                        break;
                                    case (int)Enums.PersonalMessageTypeOption.All:
                                        value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Freebet) + "," + GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.KYC) + "," + GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.DepositVerification);
                                        break;
                                    case (int)Enums.PersonalMessageTypeOption.DepositVerification:
                                        value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.DepositVerification);
                                        break;
                                    default:
                                        value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.KYC);
                                        break;
                                }

                                command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = value });

                            }
                            else
                            {
                                command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.KYC) });
                            }
                        }
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@IsLegacy", SqlDbType.Bit) { Value = false });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        if (messageIDTable != null && messageIDTable.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MessageIDTable", SqlDbType.Structured) { Value = messageIDTable });


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int[] arrFreebet = (int[])Enum.GetValues(typeof(Enums.FreebetTypeOptionsFun88));

                            while (reader.Read())
                            {
                                string messageTypeOptionName = Enums.PersonalMessageTypeOptionLookup.General.ToString();
                                int messageTypeOptionID = (int)Enums.PersonalMessageTypeOptionLookup.General;

                                if (businessUnit == BusinessUnit.FUN88)
                                {
                                    int? tempCategory = StringHelper.GetNullableInt(reader["Category"]);
                                    bool isFreebet = tempCategory != null && arrFreebet.Contains(tempCategory.GetValueOrDefault());
                                    if (isFreebet)
                                    {
                                        messageTypeOptionName = Enums.PersonalMessageTypeOption.Freebet.ToString();
                                        messageTypeOptionID = (int)Enums.PersonalMessageTypeOption.Freebet;
                                    }
                                }

                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MemberNotificationID = StringHelper.GetInt(reader["ID"]),
                                    MessageID = (StringHelper.GetInt(reader["MessageID"]) != 0) ? StringHelper.GetInt(reader["MessageID"]) : (int?)null,
                                    LanguageCode = null,
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    Content = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    ApplyAppLinkURL = false,
                                    AppLinkURL = string.Empty,
                                    AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    MessageTypeID = (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Personal"),
                                    MessageTypeName = "Personal",
                                    MessageTypeOptionID = messageTypeOptionID,
                                    MessageTypeOptionName = messageTypeOptionName,
                                    MessageStatusID = 1,
                                    MessageStatusName = "Active",
                                    CreationDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    UpdatedDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    SendOn = StringHelper.GetNullableDate(reader["CreatedDate"]),
                                    ExpireDate = null,
                                    IsOpen = StringHelper.GetBoolean(reader["Status"]),
                                    IsRead = StringHelper.GetBoolean(reader["Status"]),
                                    MemberNotificationCategoryID = StringHelper.GetNullableInt(reader["Category"])
                                };

                                _TotalInboxMessagesInList = StringHelper.GetInt(reader["TotalRecords"]);
                                totalUnread = StringHelper.GetInt(reader["TotalUnreadRecords"]);

                                _list.Add(_item);
                            }
                        }
                    }
                }
                _TotalUnreadMessagesInList = _TotalUnreadMessagesInList + totalUnread;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves NotificationDB.MemberNotification list
        private List<InboxMessagesListItem> DBInboxMessageListTransaction(BusinessUnit businessUnit, PersonalMessageFilter _filter)
        {
            _TotalInboxMessagesInList = 0;
            _TotalUnreadMessagesInList = 0;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbNotificationConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_MemberNotificationRetrievalbyMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = string.Join(",", _filter.MessageTypeOptionIDList.Split(',').Select(x => GetEnumValuesFromTypeOptionID(businessUnit, int.Parse(x)))) });
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@IsLegacy", SqlDbType.Bit) { Value = true });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MemberNotificationID = StringHelper.GetInt(reader["ID"]),
                                    MessageID = null,
                                    LanguageCode = null,
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    Content = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    ApplyAppLinkURL = false,
                                    AppLinkURL = string.Empty,
                                    AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    MessageTypeID = (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Transaction"),
                                    MessageTypeName = "Transaction",
                                    MessageTypeOptionID = reader["Category"] != null ? MapMessageTypeOptionIDfromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : null,
                                    MessageTypeOptionName = reader["Category"] != null ? MapMessageTypeOptionNamefromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : string.Empty,
                                    MessageStatusID = 1,
                                    MessageStatusName = "Active",
                                    CreationDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    UpdatedDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    SendOn = StringHelper.GetNullableDate(reader["CreatedDate"]),
                                    ExpireDate = null,
                                    IsOpen = StringHelper.GetBoolean(reader["Status"]),
                                    IsRead = StringHelper.GetBoolean(reader["Status"]),
                                    MemberNotificationCategoryID = StringHelper.GetNullableInt(reader["Category"])
                                };
                                _TotalInboxMessagesInList = StringHelper.GetInt(reader["TotalRecords"]);
                                _TotalUnreadMessagesInList = StringHelper.GetInt(reader["TotalUnreadRecords"]);

                                _list.Add(_item);
                            }


                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves NotificationDB.MemberNotification list of combined Personal and Transaction
        private List<InboxMessagesListItem> DBInboxMessageListPersonalTransaction(BusinessUnit businessUnit, PersonalMessageFilter _filter, DataTable messageIDTable)
        {
            _TotalInboxMessagesInList = 0;
            var totalUnread = 0;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbNotificationConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        bool isBetway = businessUnit == BusinessUnit.BETWAY;
                        command.CommandText = "dbo.sp_MemberNotificationRetrievalbyMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@IsLegacy", SqlDbType.Bit) { Value = false });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        if (messageIDTable != null && messageIDTable.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MessageIDTable", SqlDbType.Structured) { Value = messageIDTable });

                        //FQS-3 to add FQS freebat at personal and filter function
                        if (businessUnit == BusinessUnit.FUN88)
                        {
                            string value = string.Empty;

                            switch (_filter.MessageTypeOptionID)
                            {
                                case (int)Enums.PersonalMessageTypeOption.Freebet:
                                    value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Freebet);
                                    break;
                                case (int)Enums.PersonalMessageTypeOption.All:
                                    value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Freebet) + "," + GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Transaction_KYC);
                                    break;
                                case (int)Enums.PersonalMessageTypeOption.DepositVerification:
                                    value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.DepositVerification);
                                    break;
                                default:
                                    value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Transaction_KYC);
                                    break;
                            }

                            command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = value });

                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Transaction_KYC) });
                        }

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MemberNotificationID = StringHelper.GetInt(reader["ID"]),
                                    MessageID = StringHelper.GetInt(reader["MessageID"]),
                                    LanguageCode = null,
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    Content = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    ApplyAppLinkURL = false,
                                    AppLinkURL = string.Empty,
                                    AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    MessageTypeID = reader["Category"] != null ? MapMessageTypeIDfromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"]), StringHelper.GetInt(reader["MessageID"])) : null,
                                    MessageTypeName = reader["Category"] != null ? MapMessageTypeNamefromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"]), StringHelper.GetInt(reader["MessageID"])) : string.Empty,
                                    MessageTypeOptionID = reader["Category"] != null ? MapMessageTypeOptionIDfromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : null,
                                    MessageTypeOptionName = reader["Category"] != null ? MapMessageTypeOptionNamefromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : string.Empty,
                                    MessageStatusID = 1,
                                    MessageStatusName = "Active",
                                    CreationDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    UpdatedDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    SendOn = StringHelper.GetNullableDate(reader["CreatedDate"]),
                                    ExpireDate = null,
                                    IsOpen = StringHelper.GetBoolean(reader["Status"]),
                                    IsRead = StringHelper.GetBoolean(reader["Status"]),
                                    MemberNotificationCategoryID = StringHelper.GetNullableInt(reader["Category"])
                                };

                                _TotalInboxMessagesInList = StringHelper.GetInt(reader["TotalRecords"]);
                                totalUnread = StringHelper.GetInt(reader["TotalUnreadRecords"]);

                                _list.Add(_item);
                            }
                        }
                    }
                }
                _TotalUnreadMessagesInList = _TotalUnreadMessagesInList + totalUnread;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        private DataTable GetMessageIDsfromMemberNotification(List<InboxMessagesListItem> listTransactions, string memberCode)
        {
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("MessageID", typeof(int));
                dt.Columns.Add("MemberCode", typeof(string));
                dt.Columns.Add("IsOpen", typeof(bool));
                dt.Columns.Add("IsRead", typeof(bool));

                foreach (var rec in listTransactions)
                {

                    DataRow dr = dt.NewRow();
                    dr["MessageID"] = rec.MessageID;
                    dr["MemberCode"] = memberCode;
                    dr["IsOpen"] = false;
                    dr["IsRead"] = false;
                    dt.Rows.Add(dr);
                }

                return dt;


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // Connects to DB and retrieves BackOfficeDB.tblPersonalMessage list and tblPersonalMessageActivity
        private List<InboxMessagesListItem> DBInboxMessageListBetway(BusinessUnit businessUnit, PersonalMessageFilter _filter, string platform, int languageCode = 0)
        {
            var totalUnread = 0;
            var totalRecords = 0;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_BwPersonalMessageListRetrievalBySingleMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.VarChar) { Value = _filter.MessageTypeOptionIDList ?? "0" });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@MessageTypeID", SqlDbType.Int) { Value = _filter.MessageTypeID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@ApplicableSite", SqlDbType.VarChar) { Value = platform });
                        command.Parameters.Add(new SqlParameter("@LanguageCode", SqlDbType.Int) { Value = languageCode });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadCount", SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalGrandRecordCount", SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MessageID = StringHelper.GetInt(reader["MessageID"]),
                                    LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                    Content = WebUtility.UrlEncode(StringHelper.GetString(reader["Content"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                    ApplyAppLinkURL = StringHelper.GetBoolean(reader["ApplyAppLinkURL"]),
                                    AppLinkURL = StringHelper.GetString(reader["AppLinkURL"]),
                                    AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                    MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                    MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                    MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                    MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                    MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                    MessageStatusName = StringHelper.GetString(reader["PersonalMessageStatusName"]),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                    SendOn = StringHelper.GetNullableDate(reader["SendDate"]),
                                    ExpireDate = StringHelper.GetNullableDate(reader["ExpireDate"]),
                                    IsOpen = StringHelper.GetBoolean(reader["IsOpen"]),
                                    IsRead = StringHelper.GetBoolean(reader["IsRead"]),
                                    SendToOption = StringHelper.GetInt(reader["SendToOption"])
                                };
                                totalUnread = StringHelper.GetInt(reader["TotalUnreadRecords"]);

                                _list.Add(_item);
                            }


                        }

                        totalUnread = StringHelper.GetInt(command.Parameters["@TotalUnreadCount"].Value);
                        totalRecords = StringHelper.GetInt(command.Parameters["@TotalGrandRecordCount"].Value);
                    }
                }

                _TotalUnreadMessagesInList = _TotalUnreadMessagesInList + totalUnread;
                _TotalInboxMessagesInList = totalRecords;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves NotificationDB.MemberNotification list of New Implementation
        private List<InboxMessagesListItem> DBInboxMessageListNewTransactionBetway(BusinessUnit businessUnit, PersonalMessageFilter _filter, DataTable messageIDTable)
        {
            _TotalInboxMessagesInList = 0;
            var totalUnread = 0;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbNotificationConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        bool isBetway = businessUnit == BusinessUnit.BETWAY;
                        command.CommandText = "dbo.sp_BwMemberNotificationRetrievalbyMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();

                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.VarChar) { Value = _filter.MessageTypeOptionIDList ?? "0" });
                        if (_filter.MessageTypeOptionIDList.Contains("0") || _filter.MessageTypeOptionIDList.Contains(((int)Enums.PersonalMessageTypeOptionLookup.General).ToString()))
                        {
                            command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.KYC) });
                        }

                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@IsLegacy", SqlDbType.Bit) { Value = false });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        if (messageIDTable != null && messageIDTable.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MessageIDTable", SqlDbType.Structured) { Value = messageIDTable });
                        command.Parameters.Add(new SqlParameter("@TotalRecords", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadCount", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadDepositWithdrawal", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadBonus", SqlDbType.Int) { Direction = ParameterDirection.Output });


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MemberNotificationID = StringHelper.GetInt(reader["ID"]),
                                    MessageID = (StringHelper.GetInt(reader["MessageID"]) != 0) ? StringHelper.GetInt(reader["MessageID"]) : (int?)null,
                                    LanguageCode = null,
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    Content = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    ApplyAppLinkURL = false,
                                    AppLinkURL = string.Empty,
                                    AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    MessageTypeID = (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Personal"),
                                    MessageTypeName = "Personal",
                                    MessageTypeOptionID = 1,
                                    MessageTypeOptionName = "General",
                                    MessageStatusID = 1,
                                    MessageStatusName = "Active",
                                    CreationDate = StringHelper.GetDateUTC(reader["CreatedDate"]),
                                    UpdatedDate = StringHelper.GetDateUTC(reader["CreatedDate"]),
                                    SendOn = StringHelper.GetNullableDateUTC(reader["CreatedDate"]),
                                    ExpireDate = null,
                                    IsOpen = StringHelper.GetBoolean(reader["Status"]),
                                    IsRead = StringHelper.GetBoolean(reader["Status"]),
                                    MemberNotificationCategoryID = StringHelper.GetNullableInt(reader["Category"])
                                };



                                _list.Add(_item);
                            }
                        }

                        totalUnread = StringHelper.GetInt(command.Parameters["@TotalUnreadCount"].Value);
                        _TotalInboxMessagesInList = StringHelper.GetInt(command.Parameters["@TotalRecords"].Value);
                    }
                }
                _TotalUnreadMessagesInList = _TotalUnreadMessagesInList + totalUnread;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves NotificationDB.MemberNotification list
        private List<InboxMessagesListItem> DBInboxMessageListTransactionBetway(BusinessUnit businessUnit, PersonalMessageFilter _filter)
        {
            _TotalInboxMessagesInList = 0;
            _TotalUnreadMessagesInList = 0;
            bool isBetway = businessUnit == BusinessUnit.BETWAY;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbNotificationSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        bool isBetWay = businessUnit == BusinessUnit.BETWAY;
                        command.CommandText = "dbo.sp_BwMemberNotificationRetrievalbyMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = string.Join(",", _filter.MessageTypeOptionIDList.Split(',').Select(x => GetEnumValuesFromTypeOptionID(businessUnit, int.Parse(x)))) });
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = _filter.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@IsLegacy", SqlDbType.Bit) { Value = true });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        command.Parameters.Add(new SqlParameter("@TotalRecords", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadCount", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadDepositWithdrawal", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadBonus", SqlDbType.Int) { Direction = ParameterDirection.Output });

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MemberNotificationID = StringHelper.GetInt(reader["ID"]),
                                    MessageID = null,
                                    LanguageCode = null,
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    Content = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    ApplyAppLinkURL = false,
                                    AppLinkURL = string.Empty,
                                    AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    MessageTypeID = (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Transaction"),
                                    MessageTypeName = "Transaction",
                                    MessageTypeOptionID = reader["Category"] != null ? MapMessageTypeOptionIDfromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : null,
                                    MessageTypeOptionName = reader["Category"] != null ? MapMessageTypeOptionNamefromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : string.Empty,
                                    MessageStatusID = 1,
                                    MessageStatusName = "Active",
                                    CreationDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    UpdatedDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    SendOn = StringHelper.GetNullableDate(reader["CreatedDate"]),
                                    ExpireDate = null,
                                    IsOpen = StringHelper.GetBoolean(reader["Status"]),
                                    IsRead = StringHelper.GetBoolean(reader["Status"]),
                                    MemberNotificationCategoryID = StringHelper.GetNullableInt(reader["Category"])
                                };
                                var actionData = reader["Action"];
                                if (actionData != null && actionData.ToString() != string.Empty)
                                {
                                    _item.Action = JsonConvert.DeserializeObject<Action>(StringHelper.GetString(reader["Action"].ToString().Replace('"', ' ')));
                                }

                                _list.Add(_item);
                            }
                        }

                        _TotalInboxMessagesInList = StringHelper.GetInt(command.Parameters["@TotalRecords"].Value);
                        _TotalUnreadMessagesInList = StringHelper.GetInt(command.Parameters["@TotalUnreadCount"].Value);
                        _TotalUnreadDepositWithdrawalCount = StringHelper.GetInt(command.Parameters["@TotalUnreadDepositWithdrawal"].Value);
                        _TotalUnreadBonusCount = StringHelper.GetInt(command.Parameters["@TotalUnreadBonus"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        // Connects to DB and retrieves NotificationDB.MemberNotification list of combined Personal and Transaction
        private List<InboxMessagesListItem> DBInboxMessageListPersonalTransactionBetway(BusinessUnit businessUnit, PersonalMessageFilter _filter, DataTable messageIDTable)
        {
            _TotalInboxMessagesInList = 0;
            var totalUnread = 0;
            List<InboxMessagesListItem> _list = new List<InboxMessagesListItem>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbNotificationSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        bool isBetway = businessUnit == BusinessUnit.BETWAY;
                        command.CommandText = "dbo.sp_BwMemberNotificationRetrievalbyMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.VarChar) { Value = _filter.MessageTypeOptionIDList ?? "0" });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.VarChar) { Value = GetEnumValuesFromTypeOptionID(businessUnit, (int)Enums.PersonalMessageTypeOption.Transaction_KYC) });
                        command.Parameters.Add(new SqlParameter("@IsLegacy", SqlDbType.Bit) { Value = false });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize });
                        if (messageIDTable != null && messageIDTable.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MessageIDTable", SqlDbType.Structured) { Value = messageIDTable });
                        command.Parameters.Add(new SqlParameter("@TotalRecords", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadCount", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadDepositWithdrawal", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        command.Parameters.Add(new SqlParameter("@TotalUnreadBonus", SqlDbType.Int) { Direction = ParameterDirection.Output });


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InboxMessagesListItem _item = new InboxMessagesListItem
                                {
                                    MemberNotificationID = StringHelper.GetInt(reader["ID"]),
                                    MessageID = StringHelper.GetInt(reader["MessageID"]),
                                    LanguageCode = null,
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    Content = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    ApplyAppLinkURL = false,
                                    AppLinkURL = string.Empty,
                                    AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["Message"])),
                                    MessageTypeID = reader["Category"] != null ? MapMessageTypeIDfromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"]), StringHelper.GetInt(reader["MessageID"])) : null,
                                    MessageTypeName = reader["Category"] != null ? MapMessageTypeNamefromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"]), StringHelper.GetInt(reader["MessageID"])) : string.Empty,
                                    MessageTypeOptionID = reader["Category"] != null ? MapMessageTypeOptionIDfromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : null,
                                    MessageTypeOptionName = reader["Category"] != null ? MapMessageTypeOptionNamefromCategoryID(businessUnit, StringHelper.GetInt(reader["Category"])) : string.Empty,
                                    MessageStatusID = 1,
                                    MessageStatusName = "Active",
                                    CreationDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    UpdatedDate = StringHelper.GetDate(reader["CreatedDate"]),
                                    SendOn = StringHelper.GetNullableDate(reader["CreatedDate"]),
                                    ExpireDate = null,
                                    IsOpen = StringHelper.GetBoolean(reader["Status"]),
                                    IsRead = StringHelper.GetBoolean(reader["Status"]),
                                    MemberNotificationCategoryID = StringHelper.GetNullableInt(reader["Category"])
                                };
                                var actionData = reader["Action"];
                                if (actionData != null && actionData.ToString() != string.Empty)
                                {
                                    _item.Action = JsonConvert.DeserializeObject<Action>(StringHelper.GetString(reader["Action"].ToString().Replace('"', ' ')));
                                }
                                _list.Add(_item);
                            }
                        }

                        _TotalInboxMessagesInList = StringHelper.GetInt(command.Parameters["@TotalRecords"].Value);
                        totalUnread = StringHelper.GetInt(command.Parameters["@TotalUnreadCount"].Value);
                        _TotalUnreadDepositWithdrawalCount = StringHelper.GetInt(command.Parameters["@TotalUnreadDepositWithdrawal"].Value);
                        _TotalUnreadBonusCount = StringHelper.GetInt(command.Parameters["@TotalUnreadBonus"].Value);


                    }
                }
                _TotalUnreadMessagesInList = _TotalUnreadMessagesInList + totalUnread;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _list;
        }

        /// <summary>
        /// convert to utc date time for kyc category
        /// </summary>
        /// <param name="listTransaction"></param>
        /// <returns>List of InboxMessagesListItem </returns>
        private List<InboxMessagesListItem> ConvertDateTimetoUTCforKYCCategory(List<InboxMessagesListItem> listTransaction)
        {
            if (listTransaction
                .Where(inboxMessagesListItem => inboxMessagesListItem.MessageID == 0)
                .Any())
            {
                foreach (InboxMessagesListItem trans in listTransaction)
                {
                    if (trans.MessageID == 0 && trans.MessageID != null && (Enum.IsDefined(typeof(Enums.KYCTypeOptionsBW), trans.MemberNotificationCategoryID)))
                    {
                        trans.SendOn = trans.SendOn?.ToUniversalTime();
                        trans.CreationDate = trans.CreationDate?.ToUniversalTime();
                        trans.ExpireDate = trans.ExpireDate?.ToUniversalTime();
                        trans.UpdatedDate = trans.UpdatedDate?.ToUniversalTime();
                    }
                }
            }

            return listTransaction;
        }

        #endregion

        // Connects to DB and retrieves BackOfficeDB.tblPersonalMessage and tblPersonalMessageIndividualContent
        #region Inbox Message Details

        private InboxMessagesDetail DBInboxMessageDetails(PersonalMessageFilter _filter, DataTable _newContentList)
        {
            InboxMessagesDetail _item = new InboxMessagesDetail();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageDetailRetrievalBySingleMemberCode_V1"
                                              : "dbo.sp_PersonalMessageDetailRetrievalBySingleMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = _filter.IndMemberCode });
                        if (_newContentList != null && _newContentList.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MemberCodeContentLangTable", SqlDbType.Structured) { Value = _newContentList });
                        command.Parameters.Add(new SqlParameter("@LanguageID", SqlDbType.Int) { Value = _filter.LanguageID });
                        command.Parameters.Add("@BonusID", SqlDbType.Int).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@PromotionID", SqlDbType.Int).Direction = ParameterDirection.Output;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            do
                            {
                                while (reader.Read())
                                {
                                    _item = new InboxMessagesDetail
                                    {
                                        MessageID = StringHelper.GetInt(reader["MessageID"]),
                                        LanguageCode = StringHelper.GetNullableInt(reader["LanguageCode"]),
                                        Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                        AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                        MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                        MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                        MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                        MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                        CreationDate = StringHelper.GetNullableDate(reader["CreationDate"]),
                                        UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                        SendOn = StringHelper.GetNullableDate(reader["SendDate"]),
                                        ExpireDate = StringHelper.GetNullableDate(reader["ExpireDate"]),
                                        UsedTemplateID = StringHelper.GetNullableInt(reader["UsedTemplateID"]),
                                        IsOpen = StringHelper.GetBoolean(reader["IsOpen"]),
                                        IsRead = StringHelper.GetBoolean(reader["IsRead"]),
                                        MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                        MessageStatusName = StringHelper.GetString(reader["PersonalMessageStatusName"]),
                                        MemberNotificationCategoryID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                        Content = isTargetedBrands
                                                  ? WebUtility.UrlEncode(
                                                      GetContentForAzureBlob(StringHelper.GetInt(reader["MessageID"])
                                                                        , StringHelper.GetDate(reader["CreationDate"])
                                                                        , StringHelper.GetInt(reader["MessageContentLangId"])
                                                                        , _filter.IndMemberCode
                                                                        , _filter.LanguageID))
                                                  : WebUtility.UrlEncode(StringHelper.GetString(reader["TextContent"])),

                                        AppContent = isTargetedBrands
                                                    ? WebUtility.UrlEncode(
                                                        GetAppContentForAzureBlob(StringHelper.GetInt(reader["MessageID"])
                                                                        , StringHelper.GetDate(reader["CreationDate"])
                                                                        , StringHelper.GetInt(reader["MessageContentLangId"])
                                                                        , _filter.IndMemberCode
                                                                        , _filter.LanguageID))
                                                    : WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                    };
                                }
                            } while (reader.NextResult());
                            reader.Close();

                            _BonusID = StringHelper.GetNullableInt(command.Parameters["@BonusID"].Value);
                            _PromotionID = StringHelper.GetNullableInt(command.Parameters["@PromotionID"].Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _item;
        }

        #endregion

        // Update personal message as open and read
        #region Inbox Message Update Open Read

        private void DBActivityUpdate(InboxMessageUpdateRequest _filter, DataTable _dtActivity)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageDeliveryStateUpdateByMemberCode";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar) { Value = _filter.ActionBy });
                        if (_dtActivity != null && _dtActivity.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MemberCodeActivity", SqlDbType.Structured) { Value = _dtActivity });
                        if (_filter.Timestamp != null)
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDate", _filter.Timestamp));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDate", SqlDbType.DateTime) { Value = DBNull.Value });
                        }

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        // Update membernotification Status
        #region Membernotification Read Status

        private void DBNotificationUpdate(string memberNotificationIDs, string memberCode)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbNotificationConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.SetSelectedNotificationsToRead";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@Membercode", SqlDbType.VarChar) { Value = memberCode });
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.NVarChar) { Value = memberNotificationIDs });
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region  Language
        /// <summary>
        ///  Connects to DB and retrieves BackOfficeDB.PersonalMessageLang data for DbListTemplate function
        /// </summary>
        /// <param name="_item"></param>
        /// <returns> List of PersonalMessageTemplateLang </returns>
        private List<PersonalMessageTemplateLang> PersonalMessageTemplateLangList(PersonalMessageTemplate _item)
        {
            _logger.Info($"PersonalMessageRepository | PersonalMessageTemplateLangList | PersonalMessageTemplate request : {JsonConvert.SerializeObject(_item)}");

            List<PersonalMessageTemplateLang> _list = new List<PersonalMessageTemplateLang>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageLangRetrieval_V1"
                                              : "dbo.sp_PersonalMessageLangRetrieval";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@ParentMessageID", SqlDbType.Int) { Value = _item.MessageID });
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _list.Add(new PersonalMessageTemplateLang
                                {
                                    MessageID = Convert.ToInt32(reader["MessageID"]),
                                    ParentMessageID = Convert.ToInt32(reader["ParentMessageID"]),
                                    LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                    Content = isTargetedBrands
                                               ? WebUtility.UrlEncode(GetContentForAzureBlob(0, _item.CreationDate, Convert.ToInt32(reader["MessageID"])))
                                               : WebUtility.UrlEncode(StringHelper.GetString(reader["Content"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                    ApplyAppLinkURL = StringHelper.GetBoolean(reader["ApplyAppLinkURL"]),
                                    AppLinkURL = StringHelper.GetString(reader["AppLinkURL"]),
                                    AppContent = isTargetedBrands
                                                   ? WebUtility.UrlEncode(GetAppContentForAzureBlob(0, _item.CreationDate, Convert.ToInt32(reader["MessageID"])))
                                                   : WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                    IsDefault = false
                                });
                            }
                        }
                    }
                }

                _list.Insert(0, new PersonalMessageTemplateLang
                {
                    MessageID = (int?)null,
                    ParentMessageID = _item.MessageID,
                    LanguageCode = _item.LanguageCode,
                    Title = _item.Title,
                    Content = _item.Content,
                    AppTitle = _item.AppTitle,
                    ApplyAppLinkURL = _item.ApplyAppLinkURL,
                    AppLinkURL = _item.AppLinkURL,
                    AppContent = _item.AppContent,
                    CreationDate = _item.CreationDate,
                    UpdatedDate = _item.UpdatedDate,
                    IsDefault = true
                });
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | PersonalMessageTemplateLangList Error: {ex} | Error message: {ex.Message}");
                throw ex;
            }
            return _list;
        }

        /// <summary>
        /// Connects to DB and retrieves BackOfficeDB.PersonalMessageLang data for DBList function
        /// </summary>
        /// <param name="_item"></param>
        /// <param name="_ignoreInsert"></param>
        /// <returns>List of PersonalMessageLang </returns>
        /// 
        private List<PersonalMessageLang> PersonalMessageLangList(PersonalMessageClass _item, bool _ignoreInsert = false)
        {
            List<PersonalMessageLang> _list = new List<PersonalMessageLang>();
            try
            {

                using (SqlConnection connection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = isTargetedBrands
                                              ? "dbo.sp_PersonalMessageLangRetrieval_V1"
                                              : "dbo.sp_PersonalMessageLangRetrieval";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@ParentMessageID", SqlDbType.Int) { Value = _item.MessageID });
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _list.Add(new PersonalMessageLang
                                {
                                    MessageID = Convert.ToInt32(reader["MessageID"]),
                                    ParentMessageID = Convert.ToInt32(reader["ParentMessageID"]),
                                    LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                    Content = isTargetedBrands
                                               ? WebUtility.UrlEncode(GetContentForAzureBlob(0, _item.CreationDate, Convert.ToInt32(reader["MessageID"])))
                                               : WebUtility.UrlEncode(StringHelper.GetString(reader["Content"])),
                                    AppTitle = WebUtility.UrlEncode(StringHelper.GetString(reader["AppTitle"])),
                                    ApplyAppLinkURL = StringHelper.GetBoolean(reader["ApplyAppLinkURL"]),
                                    AppLinkURL = StringHelper.GetString(reader["AppLinkURL"]),
                                    AppContent = isTargetedBrands
                                                 ? WebUtility.UrlEncode(GetAppContentForAzureBlob(0, _item.CreationDate, Convert.ToInt32(reader["MessageID"])))
                                                 : WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                    CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                    UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                    CreateBy = StringHelper.GetString(reader["CreateBy"]),
                                    UpdatedBy = StringHelper.GetString(reader["ModifiedBy"]),
                                    IsDefault = false
                                });
                            }
                        }
                    }
                }

                if (_ignoreInsert == false)
                {
                    _list.Insert(0, new PersonalMessageLang
                    {
                        MessageID = (int?)null,
                        ParentMessageID = _item.MessageID,
                        LanguageCode = _item.LanguageCode,
                        Title = _item.Title,
                        Content = _item.Content,
                        AppTitle = _item.AppTitle,
                        ApplyAppLinkURL = _item.ApplyAppLinkURL,
                        AppLinkURL = _item.AppLinkURL,
                        AppContent = _item.AppContent,
                        CreationDate = _item.CreationDate,
                        UpdatedDate = _item.UpdatedDate,
                        IsDefault = true
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | PersonalMessageLangList Error: {ex} | Error message: {ex.Message}");

                _list = new List<PersonalMessageLang>();

                _list.Insert(0, new PersonalMessageLang
                {
                    MessageID = (int?)null,
                    ParentMessageID = _item.MessageID,
                    LanguageCode = _item.LanguageCode,
                    Title = _item.Title,
                    Content = _item.Content,
                    AppTitle = _item.AppTitle,
                    ApplyAppLinkURL = _item.ApplyAppLinkURL,
                    AppLinkURL = _item.AppLinkURL,
                    AppContent = _item.AppContent,
                    CreationDate = _item.CreationDate,
                    UpdatedDate = _item.UpdatedDate
                });
            }
            return _list;
        }
        #endregion


        #region Transaction

        // Connects to DB and inserts data in tblPersonalMessageTransactionTrail
        // Returns TransactionID 
        internal int DBPersonalMessageTransactionInsertion(PersonalMessageTransactionItem _item)
        {
            int _transactionID = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageTransactionInsertion";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _item.MessageID });
                        command.Parameters.Add(new SqlParameter("@TemplateID", SqlDbType.Int) { Value = _item.UsedTemplateID });
                        command.Parameters.Add(new SqlParameter("@Request", SqlDbType.NText) { Value = _item.Request });
                        command.Parameters.Add(new SqlParameter("@MessageJSON", SqlDbType.NText) { Value = _item.MessageJSON });
                        command.Parameters.Add(new SqlParameter("@RequesterIP", SqlDbType.NVarChar) { Value = _item.RequesterIP });
                        command.Parameters.Add(new SqlParameter("@MessageActionTypeID", SqlDbType.Int) { Value = _item.MessageActionTypeID });
                        command.Parameters.Add("@TransactionID", SqlDbType.Int).Direction = ParameterDirection.Output;
                        command.ExecuteNonQuery();
                        _transactionID = (int)command.Parameters["@TransactionID"].Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _transactionID;
        }

        // Connects to DB and inserts data in tblPersonalMessage, tblPersonalMessageLang,tblPersonalMessageCustomVariableParameter,PersonalMessage_PredefinedMembers
        // Returns new message ID
        private int DBPersonalMessageInsertion(PersonalMessageCreationRequest _item, DataTable _memberCode)
        {
            int _messageID = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageNewInsertion";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@TemplateID", SqlDbType.Int) { Value = _item.TemplateID });
                        if (_memberCode != null && _memberCode.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MemberCodeTable", SqlDbType.Structured) { Value = _memberCode });
                        command.Parameters.Add(new SqlParameter("@IsSendToAll", SqlDbType.Bit) { Value = _item.IsSendToAll });
                        command.Parameters.Add(new SqlParameter("@SendDate", SqlDbType.DateTime) { Value = _item.SendOn });
                        command.Parameters.Add(new SqlParameter("@ExpireDate", SqlDbType.DateTime) { Value = _item.ExpireOn });
                        command.Parameters.Add(new SqlParameter("@BonusID", SqlDbType.Int) { Value = _item.CustomVariableInput != null ? _item.CustomVariableInput.BonusID : 0 });
                        command.Parameters.Add(new SqlParameter("@PromotionID", SqlDbType.Int) { Value = _item.CustomVariableInput != null ? _item.CustomVariableInput.PromotionID : 0 });
                        command.Parameters.Add("@MessageID", SqlDbType.Int).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@SuccessStatus", SqlDbType.Int).Direction = ParameterDirection.Output;
                        command.ExecuteNonQuery();
                        _messageID = (int)command.Parameters["@MessageID"].Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _messageID;
        }

        //Validates Template before PersonalMessageInsertion
        private bool DBPersonalMessageContentValidation(int _messageID = 0)
        {
            bool _IsValid = false;
            try
            {
                var _filter = new PersonalMessageFilter
                {
                    MessageID = _messageID
                };
                int _documentTypeID = (PersonalMessageDocumentTypeList().Where(x => x.Name.ToUpper() == "TEMPLATE").Select(x => x.ID).FirstOrDefault());
                CustomVariableHelper cvHelper = new CustomVariableHelper(_buCode);
                var details = DBListTemplate(_filter, _documentTypeID).FirstOrDefault();

                if (details != null)
                {
                    _logger.Info($"PersonalMessageRepository | DBPersonalMessageContentValidation | MessageID {details.MessageID}");
                    _IsValid = cvHelper.IsTemplateMessageOk(details.Content);
                }
                else
                {
                    throw new ArgumentException("Template ID is invalid.");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _IsValid;

        }

        //Generates content for selected Member Codes
        private DataTable DBPersonalMessageContentCreation(List<MessageRecipient> _memberCodeList, int _messageID, bool filterByLang)
        {
            DataTable _dtContent = new DataTable();
            bool _IsValid = false;
            try
            {
                CustomVariableHelper cvHelper = new CustomVariableHelper(_buCode);
                PersonalMessageFilter _filter = new PersonalMessageFilter();
                List<MessageTemplate> _listMessageTemplate = new List<MessageTemplate>();
                if (_UsedTemplateID != null)
                {
                    int _documentTypeID = (PersonalMessageDocumentTypeList().Where(x => x.Name.ToUpper() == "TEMPLATE").Select(x => x.ID).FirstOrDefault());
                    _filter = new PersonalMessageFilter
                    {
                        MessageID = _UsedTemplateID
                    };
                    _listMessageTemplate = GetMessageTemplateList(_filter, _documentTypeID);
                }
                else
                {
                    int _documentTypeID = DOC_TYPE_MESSAGE_PMA;
                    _filter = new PersonalMessageFilter
                    {
                        MessageID = _messageID
                    };
                    _listMessageTemplate = GetMessageTemplateList(_filter, _documentTypeID);
                }

                _IsValid = cvHelper.IsTemplateMessageOK(_listMessageTemplate);

                if (_IsValid)
                {
                    var _newContentList = cvHelper.ReplaceCustomVariables(_listMessageTemplate, _memberCodeList, _BonusID, _PromotionID, filterByLang);

                    _logger.Trace("PersonalMessageRepository | DBPersonalMessageContentCreation | _newContentList {0} ", JsonConvert.SerializeObject(_newContentList));
                    _dtContent.Columns.Add("MemberCode", typeof(string));
                    _dtContent.Columns.Add("TextContent", typeof(string));
                    _dtContent.Columns.Add("AppContent", typeof(string));
                    _dtContent.Columns.Add("LanguageId", typeof(int));
                    foreach (var _rec in _newContentList)
                    {
                        DataRow dr = _dtContent.NewRow();
                        dr["MemberCode"] = _rec.MemberCode;
                        dr["TextContent"] = _rec.MessageContent;
                        dr["AppContent"] = _rec.MessageAppContent;
                        dr["LanguageId"] = _rec.LanguageId;
                        _dtContent.Rows.Add(dr);
                    }
                }
                else
                {
                    throw new System.ArgumentException("Unable to create message for selected members. Invalid template content.", "DBPersonalMessageContentCreation");
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dtContent;

        }

        /// <summary>
        /// Get Personal details
        /// </summary>
        /// <param name="messageID"></param>
        /// <returns> PersonalMessageTransactionDetailsResponse </returns>
        private PersonalMessageTransactionDetailsResponse DBPersonalMessageDetailsRetrieval(int messageID)
        {
            try
            {
                using (var conn = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    string query = @"sp_PersonalMessageDetailsRetrieval";
                    DynamicParameters param = new DynamicParameters();
                    param.AddDynamicParams(new { @MessageID = messageID });
                    var result = conn.QueryMultiple(query, param, commandType: CommandType.StoredProcedure);

                    PersonalMessageTransaction tblPersonalMessageRes = result.Read<PersonalMessageTransaction>().First();
                    List<PersonalMessagePreDefinedMemberSingle> tblCustomerList = result.Read<PersonalMessagePreDefinedMemberSingle>().ToList();
                    List<HydraMessageContentLang> tblPersonalMessageLangRes = result.Read<HydraMessageContentLang>().ToList();

                    tblPersonalMessageRes.CreationDate = StringHelper.GetDate(tblPersonalMessageRes.CreationDate);
                    tblPersonalMessageRes.UpdatedDate = StringHelper.GetNullableDate(tblPersonalMessageRes.UpdatedDate);
                    tblPersonalMessageRes.SendOn = StringHelper.GetNullableDate(tblPersonalMessageRes.SendOn);
                    tblPersonalMessageRes.ExpireDate = StringHelper.GetNullableDate(tblPersonalMessageRes.ExpireDate);

                    return new PersonalMessageTransactionDetailsResponse
                    {
                        PersonalMessageTransaction = tblPersonalMessageRes,
                        MessageContentLang = tblPersonalMessageLangRes,
                        PersonalMessagePreDefinedMember = tblCustomerList
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | DBListPersonalMessageDetailsRetrieval Error: {ex} | Error message: {ex.Message}");
                throw ex;
            }
        }

        /// <summary>
        /// Get Personal Message Delivery State
        /// </summary>
        /// <param name="_filter"></param>
        /// <param name="_memberCode"></param>
        /// <returns> List of  IndividualRecipientMessage </returns>
        private List<IndividualRecipientMessage> DBListPersonalMessageDeliveryStateRetrieval(PersonalMessageTransactionRequest _filter, DataTable _memberCode)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    string query = @"sp_PersonalMessageDeliveryStateRetrieval";
                    DynamicParameters param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        @MessageID = _filter.MessageID,
                        @MemberCodeTable = _memberCode.AsTableValuedParameter()
                    });
                    return conn.Query<IndividualRecipientMessage>(query, param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"PersonalMessageRepository | DBListPersonalMessageDeliveryStateRetrieval Error: {ex} | Error message: {ex.Message}");
                throw ex;
            }
        }

        /// <summary>
        /// To map the content and app content for recipientMessages class object
        /// </summary>
        /// <param name="recipientMessages"></param>
        /// <param name="messageRecipent"></param>
        /// <param name="isEmptyContentOrAppContent"></param>
        /// <param name="content"></param>
        /// <param name="appContent"></param>
        private static void MapContentAndAppContent(List<IndividualRecipientMessage> recipientMessages, MessageRecipient messageRecipent, bool isEmptyContentOrAppContent, string content, string appContent)
        {
            if (isEmptyContentOrAppContent)
            {
                recipientMessages.Where(c => string.IsNullOrEmpty(c.Content) || string.IsNullOrEmpty(c.AppContent)).ToList().ForEach(i =>
                {
                    i.Content = content;
                    i.AppContent = appContent;
                });
            }
            else
            {
                recipientMessages?.Where(member => member.MemberCode == messageRecipent.MemberCode).ToList().ForEach(x =>
                {
                    x.Content = content;
                    x.AppContent = appContent;
                });
            }
        }

        /// <summary>
        /// Generates Data Table for MemberCodes
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns> datatable for membercode </returns>
        private DataTable MemberCodeDefineTables(PersonalMessageTransactionRequest request, PersonalMessageTransactionDetailsResponse response)
        {
            DataTable dtMemberCode = new DataTable();

            if (request.MemberCode != null && request.MemberCode.Count > 0)
            {
                dtMemberCode = UserDefineTables(request.MemberCode, "MemberCode");
                _CurrentSendToOption = response.PersonalMessageTransaction.SendToOption;
                GetMemberList(request, null, dtMemberCode, null);
            }
            else
            {
                List<string> memberCodes = new List<string>();

                if (response.PersonalMessageTransaction.SendToOption == (int)Enums.SendToOption.All)
                {
                    _CurrentSendToOption = response.PersonalMessageTransaction.SendToOption;
                    GetMemberList(request, null, null, null);

                    _PersonalMessageContent?.ForEach(i => memberCodes.Add(i.MemberCode));

                    if (memberCodes != null && memberCodes.Count > 0)
                        dtMemberCode = UserDefineTables(memberCodes, "MemberCode");
                }
                else
                {
                    response.PersonalMessagePreDefinedMember?.ForEach(i => memberCodes.Add(i.MemberCode));

                    if (memberCodes != null && memberCodes.Count > 0)
                    {
                        dtMemberCode = UserDefineTables(memberCodes, "MemberCode");
                        _CurrentSendToOption = response.PersonalMessageTransaction.SendToOption;
                        GetMemberList(request, null, dtMemberCode, null);
                    }
                }
            }
            return dtMemberCode;
        }

        #endregion

        #region Personal Message Text Content/Delivery State
        //Connects to DB and retrieves BackOfficeDB.tblPersonalMessage/tblPersonalMessageIndividualContent/tblPersonalMessageActivity
        //Returns Personal Message, Member's Text Content,Delivery State
        private PersonalMessageTransaction DBPersonalMessageTextContent(PersonalMessageTransactionRequest _filter, DataTable _memberCode)
        {
            PersonalMessageTransaction _cls = new PersonalMessageTransaction
            {
                IndividualRecipientMessage = new List<IndividualRecipientMessage>()
            };
            List<IndividualRecipientMessage> _listInd = new List<IndividualRecipientMessage>();
            try
            {



                _PersonalMessageContent = new List<MessageRecipient>();
                bool _hasPersonalMessage = false;
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageTransactionDeliveryStateRetrieval";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID });
                        if (_memberCode != null && _memberCode.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MemberCodeTable", SqlDbType.Structured) { Value = _memberCode });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize == 0 ? _DefaultPageSize : _filter.PageSize });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex == 0 ? 1 : _filter.PageIndex });
                        command.Parameters.Add("@SuccessStatus", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int _countResult = 0;

                            do
                            {
                                while (reader.Read())
                                {
                                    if (HasColumn(reader, "MemberCode") && !_hasPersonalMessage)
                                    {
                                        _PersonalMessageContent.Add(new MessageRecipient
                                        {
                                            MemberCode = StringHelper.GetString(reader["MemberCode"]),
                                            MemberLanguage = StringHelper.GetInt(reader["ID"])
                                        });

                                    }
                                    else
                                    {
                                        _hasPersonalMessage = true;
                                        if (_countResult == 0)
                                        {
                                            //Construct PersonalMessageTransaction 
                                            _cls = new PersonalMessageTransaction
                                            {
                                                MessageID = StringHelper.GetInt(reader["MessageID"]),
                                                ApplicableSite = StringHelper.GetString(reader["ApplicableSite"]),
                                                IsShow = StringHelper.GetBoolean(reader["IsShow"]),
                                                IsDeleted = StringHelper.GetBoolean(reader["IsDeleted"]),
                                                LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                                MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                                MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                                MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                                MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                                SendOn = StringHelper.GetNullableDate(reader["SendDate"]),
                                                ExpireDate = StringHelper.GetNullableDate(reader["ExpireDate"]),
                                                MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                                MessageStatusName = StringHelper.GetString(reader["MessageStatusName"]),
                                                TotalOpenCount = StringHelper.GetInt(reader["TotalOpenCount"]),
                                                TotalReadCount = StringHelper.GetInt(reader["TotalReadCount"]),
                                                CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                                UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                            };
                                        }
                                        else if (_countResult > 0)
                                        {
                                            //Construct IndividualRecipientMessage List 
                                            IndividualRecipientMessage _item = new IndividualRecipientMessage
                                            {
                                                MemberCode = StringHelper.GetString(reader["MemberCode"]),
                                                Content = WebUtility.UrlEncode(StringHelper.GetString(reader["TextContent"])),
                                                AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                                DeliveryStateID = StringHelper.GetNullableInt(reader["DeliveryStateID"]),
                                                DeliveryStateName = StringHelper.GetString(reader["DeliveryStateName"])
                                            };

                                            _listInd.Add(_item);


                                        }

                                        _countResult++;
                                    }
                                }

                            } while (reader.NextResult());
                            reader.Close();

                            _DbListContentSuccessStatus = (int)command.Parameters["@SuccessStatus"].Value;
                            _cls.IndividualRecipientMessage = _listInd;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _cls;
        }

        //Connects to DB and retrieves BackOfficeDB.tblPersonalMessage/tblPersonalMessageIndividualContent/tblPersonalMessageActivity
        //Returns Personal Message, Member's Text Content,Delivery State
        private PersonalMessageTransaction DBPersonalMessageTextContentSaving(PersonalMessageTransactionRequest _filter, DataTable _memberCode, DataTable _newContentList)
        {
            PersonalMessageTransaction _cls = new PersonalMessageTransaction
            {
                IndividualRecipientMessage = new List<IndividualRecipientMessage>()
            };
            List<IndividualRecipientMessage> _listInd = new List<IndividualRecipientMessage>();
            _DbListContentSavingSuccessStatus = 0;
            try
            {

                _PersonalMessageContent = new List<MessageRecipient>();
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageTransactionDeliveryStateRetrieval";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID });
                        if (_memberCode != null && _memberCode.Rows.Count > 0)
                        {
                            _logger.Trace(string.Format("PersonalMessageRepository | DBPersonalMessageTextContentSaving | _memberCode : {0} ", JsonConvert.SerializeObject(_memberCode)));
                            command.Parameters.Add(new SqlParameter("@MemberCodeTable", SqlDbType.Structured) { Value = _memberCode });
                        }
                        if (_newContentList != null && _newContentList.Rows.Count > 0)
                        {
                            _logger.Trace(string.Format("PersonalMessageRepository | DBPersonalMessageTextContentSaving | _newContentList : {0} ", JsonConvert.SerializeObject(_newContentList)));
                            command.Parameters.Add(new SqlParameter("@MemberCodeContentTable", SqlDbType.Structured) { Value = _newContentList });
                        }
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize == 0 ? _DefaultPageSize : _filter.PageSize });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex });
                        command.Parameters.Add("@SuccessStatus", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int _countResult = 0;
                            do
                            {
                                while (reader.Read())
                                {
                                    if (_countResult == 0)
                                    {

                                        if (HasColumn(reader, "MemberCode"))
                                        {
                                            _DbListContentSavingSuccessStatus = -1;
                                            return _cls;
                                        }
                                        else

                                        {
                                            //Construct PersonalMessageTransaction 
                                            _cls = new PersonalMessageTransaction
                                            {
                                                MessageID = StringHelper.GetInt(reader["MessageID"]),
                                                ApplicableSite = StringHelper.GetString(reader["ApplicableSite"]),
                                                IsShow = StringHelper.GetBoolean(reader["IsShow"]),
                                                IsDeleted = StringHelper.GetBoolean(reader["IsDeleted"]),
                                                LanguageCode = StringHelper.GetInt(reader["LanguageCode"]),
                                                MessageTypeID = StringHelper.GetNullableInt(reader["MessageTypeID"]),
                                                MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                                MessageTypeOptionID = StringHelper.GetNullableInt(reader["MessageTypeOptionID"]),
                                                MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                                SendOn = StringHelper.GetNullableDate(reader["SendDate"]),
                                                ExpireDate = StringHelper.GetNullableDate(reader["ExpireDate"]),
                                                MessageStatusID = StringHelper.GetNullableInt(reader["MessageStatusID"]),
                                                MessageStatusName = StringHelper.GetString(reader["MessageStatusName"]),
                                                TotalOpenCount = StringHelper.GetInt(reader["TotalOpenCount"]),
                                                TotalReadCount = StringHelper.GetInt(reader["TotalReadCount"]),
                                                CreationDate = StringHelper.GetDate(reader["CreationDate"]),
                                                UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                            };
                                        }
                                    }
                                    else if (_countResult > 0)
                                    {
                                        //Construct IndividualRecipientMessage List 

                                        IndividualRecipientMessage _item = new IndividualRecipientMessage
                                        {
                                            MemberCode = StringHelper.GetString(reader["MemberCode"]),
                                            Content = WebUtility.UrlEncode(StringHelper.GetString(reader["TextContent"])),
                                            AppContent = WebUtility.UrlEncode(StringHelper.GetString(reader["AppContent"])),
                                            DeliveryStateID = StringHelper.GetNullableInt(reader["DeliveryStateID"]),
                                            DeliveryStateName = StringHelper.GetString(reader["DeliveryStateName"])
                                        };


                                        _listInd.Add(_item);
                                    }

                                    _countResult++;
                                }

                            } while (reader.NextResult());

                            reader.Close();

                            _DbListContentSavingSuccessStatus = (int)command.Parameters["@SuccessStatus"].Value;

                            _cls.IndividualRecipientMessage = _listInd;
                            _logger.Trace(string.Format("PersonalMessageRepository |  _listInd : {0} ", JsonConvert.SerializeObject(_listInd)));

                            _logger.Trace(string.Format("PersonalMessageRepository |  DBPersonalMessageTextContentSaving : {0} ", _DbListContentSavingSuccessStatus));
                        }


                    }




                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _cls;
        }

        public static bool HasColumn(IDataReader dataReader, string columnName)
        {
            dataReader.GetSchemaTable().DefaultView.RowFilter = $"ColumnName= '{columnName}'";
            return (dataReader.GetSchemaTable().DefaultView.Count > 0);
        }

        private List<MessageTemplate> GetMessageTemplateList(PersonalMessageFilter _filter, int _documentTypeID)
        {
            List<MessageTemplate> _list = new List<MessageTemplate>();
            Stopwatch stopwatch = new Stopwatch();

            _logger.Info($"PersonalMessageRepository |Invoke GetMessageTemplateList ");
            stopwatch.Start();
            var _dbList = DBListTemplateV1(_filter, _documentTypeID);
            stopwatch.Stop();
            _logger.Info($"PersonalMessageRepository |Invoke GetMessageTemplateList | MessageId {_filter.MessageID}  | TemplateID {_filter.TemplateID} | Execute time of DBListTemplateV1 : {stopwatch.ElapsedMilliseconds} ms");
            stopwatch.Reset();

            _logger.Info($"PersonalMessageRepository | Total Record In DBListTemplateV1 {_dbList.Count()}");

            if (_dbList != null && _dbList.Count > 0 && _dbList.FirstOrDefault().PersonalMessageTemplateLang.Any())
            {
                _list = (from Lang in _dbList.FirstOrDefault().PersonalMessageTemplateLang
                         select new MessageTemplate
                         {
                             Content = WebUtility.UrlDecode(Lang.Content),
                             AppContent = WebUtility.UrlDecode(Lang.AppContent),
                             LanguageId = Lang.LanguageCode != null ? Convert.ToInt32(Lang.LanguageCode) : 0,
                             IsDefault = Lang.IsDefault
                         }).ToList();

            }
            return _list;
        }


        #endregion

        #region CustomVariable

        //Generates content for selected Member Codes
        internal PersonalMessageReplaceCustomVariableResponse PersonalMessageReplaceCustomVariables(PersonalMessageReplaceCustomVariableRequest _request)
        {
            PersonalMessageReplaceCustomVariableResponse _response = new PersonalMessageReplaceCustomVariableResponse
            {
                MemberContent = new List<PersonalMessageMemberContent>()
            };
            List<PersonalMessageMemberContent> _list = new List<PersonalMessageMemberContent>();

            bool _IsValid = false;
            try
            {
                if (_request.TemplateID > 0 && (_request.MemberCode != null && _request.MemberCode.Any()))
                {
                    CustomVariableHelper cvHelper = new CustomVariableHelper(_buCode);
                    int _documentTypeID = DOC_TYPE_MESSAGE_PMA; //(PersonalMessageDocumentTypeList().Where(x => x.Name.ToUpper() == "TEMPLATE").Select(x => x.ID).FirstOrDefault());
                    var _filter = new PersonalMessageFilter
                    {
                        MessageID = _request.TemplateID
                    };
                    List<MessageTemplate> _listMessageTemplate = GetMessageTemplateList(_filter, _documentTypeID);
                    _IsValid = cvHelper.IsTemplateMessageOK(_listMessageTemplate);
                    _logger.Trace(string.Format("PersonalMessageRepository | PersonalMessageReplaceCustomVariables | Message Id: {0} | _IsValid : {1} | _listMessageTemplate : {2}", _request.TemplateID, _IsValid, (_listMessageTemplate == null) ? "null" : _listMessageTemplate.Count.ToString()));

                    if (_listMessageTemplate.Any())
                    {
                        if (_IsValid)
                        {
                            List<MessageRecipient> _messageRecipients = new List<MessageRecipient>();

                            _messageRecipients = GetMessageRecipients(_request.MemberCode);

                            var _newContentList = cvHelper.ReplaceCustomVariables(_listMessageTemplate, _messageRecipients, _request.BonusID, _request.PromotionID, true);

                            _logger.Trace(string.Format("PersonalMessageRepository | PersonalMessageReplaceCustomVariables | Message Id: {0} | _newContentList.Count : {1} ", _request.TemplateID, _newContentList.Count()));

                            foreach (var _rec in _newContentList)
                            {


                                _list.Add(new PersonalMessageMemberContent
                                {
                                    MemberCode = _rec.MemberCode,
                                    Content = _rec.MessageContent,
                                    LanguageId = _rec.LanguageId

                                });
                            }
                            _response = new PersonalMessageReplaceCustomVariableResponse
                            {
                                MemberContent = _list
                            };
                        }
                        else
                        {
                            _logger.Trace(string.Format("PersonalMessageRepository | PersonalMessageReplaceCustomVariables | Message Id: {0} | Invalid Template Content.", _request.TemplateID));

                            _response = new PersonalMessageReplaceCustomVariableResponse
                            {
                                MemberContent = _list,
                                ErrorMessage = "Invalid Template Content."
                            };
                        }

                    }
                }
                else
                {
                    _logger.Trace(string.Format("PersonalMessageRepository | PersonalMessageReplaceCustomVariables | Message Id: {0} | MemberCode: {1}", _request.TemplateID, _request.MemberCode));

                    _response = new PersonalMessageReplaceCustomVariableResponse
                    {
                        MemberContent = _list,
                        ErrorMessage = "Template ID and Member Code required."
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("PersonalMessageRepository | PersonalMessageReplaceCustomVariables Error: {0} | Error message: {1} ", ex.ToString(), ex.Message));
                _response.ErrorMessage = ex.Message.ToString();
                _response.MemberContent = new List<PersonalMessageMemberContent>();
                throw ex;
            }
            return _response;

        }

        public List<MessageVariable> GetMessageVariables()
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_dbAnnouncementSecondaryConnection))
                {
                    string query = "sp_PersonalMessageActiveCustomVariables";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new { @IsActive = 1 });
                    return sqlConnection.Query<MessageVariable>(query, param, commandType: CommandType.StoredProcedure).ToList();

                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("PersonalMessageRepository | GetMessageVariables Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }
        private DataTable UserDefineTables(List<string> memberCodes, string columnName)
        {
            var dt = new DataTable();
            dt.Columns.Add(columnName, typeof(string));
            foreach (var memberCode in memberCodes)
            {
                DataRow dr = dt.NewRow();
                dr[columnName] = memberCode.Trim();
                dt.Rows.Add(dr);
            }
            return dt;
        }

        private DataTable MessageIDUserDefineTable(List<InboxMessagesListItem> inboxMessageList, string columnName)
        {
            var dt = new DataTable();
            dt.Columns.Add(columnName, typeof(string));

            if (inboxMessageList != null && inboxMessageList.Any())
            {
                foreach (var id in inboxMessageList.Select(x => x.MessageID).ToList())
                {
                    DataRow dr = dt.NewRow();
                    dr[columnName] = id.ToString();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// Convert to data table
        /// </summary>
        /// <param name="inboxMessageList"></param>
        /// <returns>return data table for PesonalMessagetable</returns>
        private DataTable PesonalMessageUserDefineTable(List<InboxMessagesListItem> inboxMessageList)
        {
            try
            {
                _logger.Info($"PersonalMessageRepository | Invoke PesonalMessageUserDefineTable");

                DataTable dt = new DataTable();
                dt.Columns.Add("MessageID", typeof(int));
                dt.Columns.Add("SendDate", typeof(DateTime));
                dt.Columns.Add("IsSendToAll", typeof(bool));

                if (inboxMessageList != null && inboxMessageList.Any())
                {
                    foreach (InboxMessagesListItem item in inboxMessageList)
                    {
                        DataRow dr = dt.NewRow();
                        dr["MessageID"] = item.MessageID;
                        dr["SendDate"] = item.SendOn;
                        dr["IsSendToAll"] = (item.SendToOption == (int)Enums.SendToOption.All);
                        dt.Rows.Add(dr);
                    }
                }
                return dt;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("PersonalMessageRepository | PesonalMessageUserDefineTable Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        public List<BonusDetails> GetBonusDetails(int? bonusId, List<MessageRecipient> recipients)
        {
            try
            {
                var memberCodeTable = new DataTable();
                memberCodeTable.Columns.Add("MemberCode", typeof(string));
                foreach (var recipient in recipients)
                {
                    DataRow dr = memberCodeTable.NewRow();
                    dr["MemberCode"] = recipient.MemberCode;
                    memberCodeTable.Rows.Add(dr);
                }

                using (SqlConnection connection = new SqlConnection(_dbConnection))
                {
                    _logger.Error(string.Format("PersonalMessageRepository | GetBonusDetails | _DBConnection : {0} ", _dbConnection));

                    string query = "sp_PersonalMessageRetrieveMemberBonusDetailsByBonusId";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new { BonusId = bonusId, MemberCodeTable = memberCodeTable.AsTableValuedParameter() });
                    return connection.Query<BonusDetails>(query, param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("PersonalMessageRepository | GetBonusDetails Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }

        }

        private List<MessageRecipient> GetMessageRecipients(List<string> _memberCodeList)
        {
            List<MessageRecipient> messageRecipients = new List<MessageRecipient>();
            try
            {
                IEnumerable<MemberProfileContract.MemberDataBatch> memberDatas = _memberProfileAPI.GetListOfMemberDetails(_memberCodeList);
                List<LanguageInfo> languages = GetLanguageInfo();

                if (memberDatas != null && memberDatas.Any())
                {
                    messageRecipients = memberDatas.Join(languages,
                        data => data.Language.ToUpper(),
                        language => language.LanguageCode.ToUpper(),
                        (data, language) => new MessageRecipient
                        {
                            MemberCode = data.MemberCode,
                            MemberLanguage = language.ID
                        }).ToList();

                    if (messageRecipients == null || !messageRecipients.Any())
                    {
                        throw new System.ArgumentException("Unable to retrieve member language for member codes.", "GetMessageRecipients");
                    }

                }
                else
                {
                    throw new System.ArgumentException("Unable to retrieve member language for member codes.", "GetMessageRecipients");
                }
                return messageRecipients;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //OLD
        private void CheckIndividualContent(PersonalMessageTransactionRequest _filter, DataTable _memberCode)
        {
            _TotalTransactionRecordsInList = 0;
            try
            {
                List<MessageRecipient> _list = new List<MessageRecipient>();
                DataTable _dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(_dbLinkedServerConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageTransactionDeliveryStateRetrieval_SecLinkedServer";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _filter.MessageID });
                        if (_memberCode != null && _memberCode.Rows.Count > 0)
                            command.Parameters.Add(new SqlParameter("@MemberCodeTable", SqlDbType.Structured) { Value = _memberCode });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = _filter.PageSize == 0 ? _DefaultPageSize : _filter.PageSize });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = _filter.PageIndex == 0 ? 1 : _filter.PageIndex });
                        command.Parameters.Add("@SuccessStatus", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                        command.Parameters.Add("@BonusID", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                        command.Parameters.Add("@PromotionID", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                        command.Parameters.Add("@UsedTemplateID", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                        command.Parameters.Add("@TotalRecords", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {


                            while (reader.Read())
                            {
                                _PersonalMessageContent.Add(new MessageRecipient
                                {
                                    MemberCode = StringHelper.GetString(reader["MemberCode"]),
                                    MemberLanguage = StringHelper.GetInt(reader["ID"])
                                });


                            }
                            reader.Close();

                            _DbListContentSuccessStatus = (int)command.Parameters["@SuccessStatus"].Value;
                            _BonusID = StringHelper.GetNullableInt(command.Parameters["@BonusID"].Value);
                            _PromotionID = StringHelper.GetNullableInt(command.Parameters["@PromotionID"].Value);
                            _UsedTemplateID = StringHelper.GetNullableInt(command.Parameters["@UsedTemplateID"].Value);
                            _TotalTransactionRecordsInList = StringHelper.GetInt(command.Parameters["@TotalRecords"].Value);


                        }
                    }
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateIndividualContent(PersonalMessageTransactionRequest _filter, DataTable _memberCode)
        {
            _TotalTransactionRecordsInList = 0;
            try
            {
                List<MessageRecipient> _list = new List<MessageRecipient>();
                DataTable _dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {

                    string query = @"sp_PersonalMessageValidateTransaction";
                    var param = new DynamicParameters();
                    param.Add("@MessageID", _filter.MessageID, dbType: DbType.Int32,
                               direction: ParameterDirection.Input);
                    param.Add("@BonusID", dbType: DbType.Int32,
                               direction: ParameterDirection.Output);
                    param.Add("@PromotionID", dbType: DbType.Int32,
                            direction: ParameterDirection.Output);
                    param.Add("@UsedTemplateID", dbType: DbType.Int32,
                            direction: ParameterDirection.Output);
                    param.Add("@CurrentSendToOption", dbType: DbType.Int32,
                            direction: ParameterDirection.Output);
                    param.Add("@SuccessStatus", dbType: DbType.Int32,
                            direction: ParameterDirection.Output);
                    param.Add("@TotalRecords", dbType: DbType.Int32,
                            direction: ParameterDirection.Output);

                    if (_memberCode != null && _memberCode.Rows.Count > 0)
                    {
                        param.Add("@MemberCodeTable", _memberCode.AsTableValuedParameter());

                    }
                    using (var result = connection.QueryMultiple(query, param, commandType: CommandType.StoredProcedure))
                    {
                        try
                        {
                            _PersonalMessageMemberTextContent = result.Read<PersonalMessageMemberTextContent>().ToList();
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(string.Format("PersonalMessageRepository | ValidateIndividualContent | _PersonalMessageMemberTextContent | Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                        }
                        try
                        {
                            _MemberCodes = result.Read<string>().ToList();
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(string.Format("PersonalMessageRepository | ValidateIndividualContent | _MemberCodes | Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                        }
                    }
                    _BonusID = param.Get<int?>("@BonusID");
                    _PromotionID = param.Get<int?>("@PromotionID");
                    _UsedTemplateID = param.Get<int?>("@UsedTemplateID");
                    _DbListContentSuccessStatus = param.Get<int>("@SuccessStatus");
                    _CurrentSendToOption = param.Get<int?>("@CurrentSendToOption");
                    _TotalTransactionRecordsInList = param.Get<int>("@TotalRecords");

                    _logger.Trace(string.Format("PersonalMessageRepository | ValidateIndividualContent | UsedTemplateID : {0} | _DbListContentSuccessStatus : {1} | _CurrentSendToOption : {2} ", _UsedTemplateID, _DbListContentSuccessStatus, _CurrentSendToOption));
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void GetMemberList(PersonalMessageTransactionRequest _filter, DataTable _membercontent, DataTable _memberCodePredefinedMembers, DataTable _memberCode)
        {
            if (_CurrentSendToOption != null && Convert.ToInt32(_CurrentSendToOption) == (int)Enums.SendToOption.All)
                _TotalTransactionRecordsInList = 0;
            try
            {

                List<MessageRecipient> _list = new List<MessageRecipient>();
                DataTable _dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(_dbConnection))
                {

                    string query = @"sp_PersonalMessageMemberCode_SecLinkedServer";
                    var param = new DynamicParameters();
                    param.Add("@MessageID", _filter.MessageID, dbType: DbType.Int32,
                               direction: ParameterDirection.Input);
                    param.Add("@CurrentSendToOption", _CurrentSendToOption, dbType: DbType.Int32,
                               direction: ParameterDirection.Input);
                    param.Add("@PageSize", _filter.PageSize == 0 ? _DefaultPageSize : _filter.PageSize, dbType: DbType.Int32,
                               direction: ParameterDirection.Input);
                    param.Add("@PageIndex", _filter.PageIndex == 0 ? 1 : _filter.PageIndex, dbType: DbType.Int32,
                               direction: ParameterDirection.Input);
                    param.Add("@SuccessStatus", dbType: DbType.Int32,
                          direction: ParameterDirection.Output);
                    param.Add("@TotalRecords", dbType: DbType.Int32,
                            direction: ParameterDirection.Output);

                    if (_memberCode != null && _memberCode.Rows.Count > 0)
                    {
                        param.Add("@MemberCodeTable", _memberCode.AsTableValuedParameter());
                        _logger.Trace("PersonalMessageRepository |GetMemberList| _memberCode {0}", JsonConvert.SerializeObject(_membercontent.AsTableValuedParameter()));

                    }


                    if (_membercontent != null && _membercontent.Rows.Count > 0)
                    {
                        param.Add("@MemberCodeTableIndividualContent", _membercontent.AsTableValuedParameter());
                        _logger.Trace("PersonalMessageRepository |GetMemberList| _membercontent {0}", JsonConvert.SerializeObject(_membercontent.AsTableValuedParameter()));

                    }


                    if (_memberCodePredefinedMembers != null && _memberCodePredefinedMembers.Rows.Count > 0)
                    {
                        param.Add("@MemberCodeTablePredefinedMember", _memberCodePredefinedMembers.AsTableValuedParameter());
                        _logger.Trace("PersonalMessageRepository |GetMemberList| _memberCodePredefinedMembers {0}", JsonConvert.SerializeObject(_memberCodePredefinedMembers.AsTableValuedParameter()));

                    }

                    using (var result = connection.QueryMultiple(query, param, commandType: CommandType.StoredProcedure))
                    {
                        _PersonalMessageContent = result.Read<MessageRecipient>().ToList();
                        _logger.Trace("PersonalMessageRepository |GetMemberList| _PersonalMessageContent {0}", JsonConvert.SerializeObject(_PersonalMessageContent));

                    }

                    _DbListContentMemberSuccessStatus = param.Get<int>("@SuccessStatus");
                    _logger.Trace("PersonalMessageRepository |GetMemberList| _DbListContentMemberSuccessStatus {0}", _DbListContentMemberSuccessStatus);
                    if (_CurrentSendToOption != null && Convert.ToInt32(_CurrentSendToOption) == (int)Enums.SendToOption.All)
                        _TotalTransactionRecordsInList = param.Get<int>("@TotalRecords");




                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public PromotionItem GetPromotionById(int? promoId)
        {
            try
            {
                var promotions = new PromotionItem();
                using (SqlConnection connection = new SqlConnection(_dbCmsDBP2Connection))
                {
                    string query = "SELECT ContentId AS 'PromotionID', Name, StartDate As 'PromotionStartDate', EndDate as 'PromotionEndDate', Value as 'PromoDetail'" +
                                   "FROM content where ContentId =" + promoId;

                    promotions = connection.QueryFirstOrDefault<PromotionItem>(query);

                }
                if (promotions != null)
                {

                    var JsonString = JObject.Parse(promotions.PromoDetail);

                    try
                    {
                        if (JsonString["PromotionContent"] != null)
                        {

                            var contentObject = JsonString["PromotionContent"].ToObject<List<PromotionContent>>();
                            promotions.Content = contentObject;
                        }
                        else if ((JsonString["BonusPromotionContent"] != null) || (JsonString["ManualPromotionContent"] != null) ||
                            (JsonString["OtherPromotionContent"] != null) || (JsonString["RebatePromotionContent"] != null))
                        {
                            var contentObject = JsonString["PromotionContent"].ToObject<List<BonusPromotionContent>>();
                            promotions.Content = contentObject;

                        }
                        else if (JsonString["RainingPromotionContent"] != null)
                        {
                            var contentObject = JsonString["PromotionContent"].ToObject<List<RainingPromotionContent>>();
                            promotions.Content = contentObject;

                        }
                        else
                        {
                            promotions.Content = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(string.Format("CustomVariableRepository | PromotionContentDeserialize Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                        throw new Exception("Unable to Deserialize json content to promotionContent, Couldn't find key PromotionContent!");
                    }
                }
                return promotions;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("CustomVariableRepository | GetPromotionById Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }

        }

        public List<LanguageInfo> GetLanguageInfo()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbLinkedServerConnection))
                {
                    string query = "sp_GetLanguageCode";
                    return connection.Query<LanguageInfo>(query, commandType: CommandType.StoredProcedure).ToList();
                }

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("PersonalMessageRepository | GetLanguageInfo Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }

        }
        #endregion

        #region Mapping Category

        private int? MapMessageTypeOptionIDfromCategoryID(BusinessUnit businessUnit, int categoryID)
        {
            try
            {
                if (Enum.IsDefined(typeof(Enums.DepositMessageTypeOptions), categoryID))
                {
                    return (int)Enum.Parse(typeof(Enums.PersonalMessageTypeOption), "Deposit");
                }
                else if (Enum.IsDefined(typeof(Enums.WithdrawalMessageTypeOptions), categoryID))
                {
                    return (int)Enum.Parse(typeof(Enums.PersonalMessageTypeOption), "Withdrawal");
                }
                else if ((businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.BonusTypeOptionsFun88), categoryID)) ||
                    (businessUnit == BusinessUnit.BETWAY && Enum.IsDefined(typeof(Enums.BonusTypeOptionsBetway), categoryID)) ||
                    ((businessUnit == BusinessUnit.RB88 || businessUnit == BusinessUnit.TLC) && Enum.IsDefined(typeof(Enums.BonusTypeOptions), categoryID)))
                {
                    return (int)Enum.Parse(typeof(Enums.PersonalMessageTypeOption), "Bonus");
                }
                else if (Enum.IsDefined(typeof(Enums.TransferTypeOptions), categoryID))
                {
                    return (int)Enum.Parse(typeof(Enums.PersonalMessageTypeOption), "Transfer");
                }
                else if ((Enum.IsDefined(typeof(Enums.KYCTypeOptions), categoryID) && (businessUnit == BusinessUnit.FUN88)) ||
                    (Enum.IsDefined(typeof(Enums.KYCTypeOptionsBW), categoryID) && (businessUnit == BusinessUnit.BETWAY)))
                {
                    return (int)Enum.Parse(typeof(Enums.PersonalMessageTypeOptionLookup), "General");
                }
                else if (businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.FreebetTypeOptionsFun88), categoryID))
                {
                    return (int)Enum.Parse(typeof(Enums.PersonalMessageTypeOption), "Freebet");
                }

                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        private string MapMessageTypeOptionNamefromCategoryID(BusinessUnit businessUnit, int categoryID)
        {
            try
            {
                if (Enum.IsDefined(typeof(Enums.DepositMessageTypeOptions), categoryID))
                {
                    return Enum.GetName(typeof(Enums.PersonalMessageTypeOption), Enums.PersonalMessageTypeOption.Deposit);
                }
                else if (Enum.IsDefined(typeof(Enums.WithdrawalMessageTypeOptions), categoryID))
                {
                    return Enum.GetName(typeof(Enums.PersonalMessageTypeOption), Enums.PersonalMessageTypeOption.Withdrawal);
                }
                else if ((businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.BonusTypeOptionsFun88), categoryID)) ||
                 (businessUnit == BusinessUnit.BETWAY && Enum.IsDefined(typeof(Enums.BonusTypeOptionsBetway), categoryID)) ||
                 ((businessUnit == BusinessUnit.RB88 || businessUnit == BusinessUnit.TLC) && Enum.IsDefined(typeof(Enums.BonusTypeOptions), categoryID)))
                {
                    return Enum.GetName(typeof(Enums.PersonalMessageTypeOption), Enums.PersonalMessageTypeOption.Bonus);
                }
                else if (Enum.IsDefined(typeof(Enums.TransferTypeOptions), categoryID))
                {
                    return Enum.GetName(typeof(Enums.PersonalMessageTypeOption), Enums.PersonalMessageTypeOption.Transfer);
                }
                else if (Enum.IsDefined(typeof(Enums.KYCTypeOptions), categoryID) && (businessUnit == BusinessUnit.FUN88))
                {
                    return Enum.GetName(typeof(Enums.PersonalMessageTypeOptionLookup), Enums.PersonalMessageTypeOptionLookup.General);
                }
                else if (Enum.IsDefined(typeof(Enums.KYCTypeOptionsBW), categoryID) && (businessUnit == BusinessUnit.BETWAY))
                {
                    return Enum.GetName(typeof(Enums.PersonalMessageTypeOptionLookup), Enums.PersonalMessageTypeOptionLookup.General);
                }
                //FQS-3 to add FQS freebat at personal
                else if (businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.FreebetTypeOptionsFun88), categoryID))
                {
                    return Enum.GetName(typeof(Enums.PersonalMessageTypeOption), Enums.PersonalMessageTypeOption.Freebet);
                }
                return string.Empty;
            }
            catch (Exception ex) { throw ex; }
        }

        private int? MapMessageTypeIDfromCategoryID(BusinessUnit businessUnit, int categoryID, int messageID = 0)
        {
            try
            {
                if (messageID == 0)
                {
                    if (Enum.IsDefined(typeof(Enums.DepositMessageTypeOptions), categoryID) ||
                        Enum.IsDefined(typeof(Enums.WithdrawalMessageTypeOptions), categoryID) ||
                        (businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.BonusTypeOptionsFun88), categoryID)) ||
                        (businessUnit == BusinessUnit.BETWAY && Enum.IsDefined(typeof(Enums.BonusTypeOptionsBetway), categoryID)) ||
                        ((businessUnit == BusinessUnit.RB88 || businessUnit == BusinessUnit.TLC) && Enum.IsDefined(typeof(Enums.BonusTypeOptions), categoryID)) ||
                        Enum.IsDefined(typeof(Enums.TransferTypeOptions), categoryID))
                    {
                        return (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Transaction");
                    }
                    else if (Enum.IsDefined(typeof(Enums.KYCTypeOptions), categoryID) && (businessUnit == BusinessUnit.FUN88))
                    {
                        return (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Personal");
                    }
                    else if (Enum.IsDefined(typeof(Enums.KYCTypeOptionsBW), categoryID) && (businessUnit == BusinessUnit.BETWAY))
                    {
                        return (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Personal");
                    }

                    else if (businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.FreebetTypeOptionsFun88), categoryID))
                    {
                        return (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Personal");
                    }
                }
                else
                {
                    return (int)Enum.Parse(typeof(Enums.PersonalMessageType), "Personal");
                }

                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        private string MapMessageTypeNamefromCategoryID(BusinessUnit businessUnit, int categoryID, int messageID = 0)
        {
            try
            {
                if (messageID == 0)
                {
                    if (Enum.IsDefined(typeof(Enums.DepositMessageTypeOptions), categoryID) ||
                        Enum.IsDefined(typeof(Enums.WithdrawalMessageTypeOptions), categoryID) ||
                        (businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.BonusTypeOptionsFun88), categoryID)) ||
                        (businessUnit == BusinessUnit.BETWAY && Enum.IsDefined(typeof(Enums.BonusTypeOptionsBetway), categoryID)) ||
                        ((businessUnit == BusinessUnit.RB88 || businessUnit == BusinessUnit.TLC) && Enum.IsDefined(typeof(Enums.BonusTypeOptions), categoryID)) ||
                        Enum.IsDefined(typeof(Enums.TransferTypeOptions), categoryID)
                        )
                    {
                        return Enum.GetName(typeof(Enums.PersonalMessageType), Enums.PersonalMessageType.Transaction);
                    }
                    else if (Enum.IsDefined(typeof(Enums.KYCTypeOptions), categoryID) && (businessUnit == BusinessUnit.FUN88))
                    {
                        return Enum.GetName(typeof(Enums.PersonalMessageType), Enums.PersonalMessageType.Personal);
                    }
                    else if (Enum.IsDefined(typeof(Enums.KYCTypeOptionsBW), categoryID) && (businessUnit == BusinessUnit.BETWAY))
                    {
                        return Enum.GetName(typeof(Enums.PersonalMessageType), Enums.PersonalMessageType.Personal);
                    }
                    else if (businessUnit == BusinessUnit.FUN88 && Enum.IsDefined(typeof(Enums.FreebetTypeOptionsFun88), categoryID))
                    {
                        return Enum.GetName(typeof(Enums.PersonalMessageType), Enums.PersonalMessageType.Personal);
                    }
                    else
                        return string.Empty;
                }
                else
                {
                    if (Enum.IsDefined(typeof(Enums.PersonalMessageType), categoryID))
                    {
                        return Enum.GetName(typeof(Enums.PersonalMessageType), categoryID);
                    }
                    else
                        return string.Empty;
                }
            }
            catch (Exception ex) { throw ex; }
        }
        private string GetEnumValuesFromTypeOptionID(BusinessUnit businessUnit, int? messageTypeOptionID, int? messageTypeID = 0)
        {
            try
            {
                bool isBetway = businessUnit == BusinessUnit.BETWAY;

                if (businessUnit == BusinessUnit.FUN88 && messageTypeID != (int)Enums.PersonalMessageType.Transaction && messageTypeOptionID == (int)Enums.PersonalMessageTypeOption.Freebet)
                {
                    string strCategoryIDs = string.Empty;
                    int[] arrFreebet = (int[])Enum.GetValues(typeof(Enums.FreebetTypeOptionsFun88));
                    strCategoryIDs = string.Join(",", arrFreebet);

                    return strCategoryIDs;

                }
                else if (messageTypeOptionID != null && (messageTypeOptionID > 0 || messageTypeOptionID == (int)Enums.PersonalMessageTypeOption.KYC))
                {
                    if (messageTypeOptionID == (int)(Enums.PersonalMessageTypeOption.Deposit))
                    {
                        var arr = (int[])Enum.GetValues(typeof(Enums.DepositMessageTypeOptions));
                        return string.Join(",", arr);
                    }
                    else if (messageTypeOptionID == (int)(Enums.PersonalMessageTypeOption.Withdrawal))
                    {
                        var arr = (int[])Enum.GetValues(typeof(Enums.WithdrawalMessageTypeOptions));
                        return string.Join(",", arr);
                    }
                    else if (messageTypeOptionID == (int)(Enums.PersonalMessageTypeOption.Bonus))
                    {
                        if (businessUnit == BusinessUnit.FUN88)
                        {
                            return string.Join(",", (int[])Enum.GetValues(typeof(Enums.BonusTypeOptionsFun88)));
                        }
                        else if (businessUnit == BusinessUnit.BETWAY)
                        {
                            return string.Join(",", (int[])Enum.GetValues(typeof(Enums.BonusTypeOptionsBetway)));
                        }
                        return string.Join(",", (int[])Enum.GetValues(typeof(Enums.BonusTypeOptions)));
                    }
                    else if (messageTypeOptionID == (int)(Enums.PersonalMessageTypeOption.Transfer))
                    {
                        var arr = (int[])Enum.GetValues(typeof(Enums.TransferTypeOptions));
                        return string.Join(",", arr);
                    }
                    else if (messageTypeOptionID == (int)(Enums.PersonalMessageTypeOption.KYC))
                    {
                        var arr = (int[])Enum.GetValues(isBetway ? typeof(Enums.KYCTypeOptionsBW) : typeof(Enums.KYCTypeOptions));
                        return string.Join(",", arr);
                    }
                    else if (messageTypeOptionID == (int)(Enums.PersonalMessageTypeOption.DepositVerification))
                    {
                        var arr = (int[])Enum.GetValues(typeof(Enums.DepositValidationTypeOptionFun88));
                        return string.Join(",", arr);
                    }
                    else
                        return "-99";

                }
                else if (messageTypeOptionID != null && (messageTypeOptionID > 0 || messageTypeOptionID == (int)Enums.PersonalMessageTypeOption.Transaction_KYC))
                {
                    var arrDeposit = (int[])Enum.GetValues(typeof(Enums.DepositMessageTypeOptions));
                    var arrWithrawal = (int[])Enum.GetValues(typeof(Enums.WithdrawalMessageTypeOptions));
                    int[] arrBonus;
                    if (businessUnit == BusinessUnit.FUN88)
                        arrBonus = (int[])Enum.GetValues(typeof(Enums.BonusTypeOptionsFun88));
                    else if (businessUnit == BusinessUnit.BETWAY)
                        arrBonus = (int[])Enum.GetValues(typeof(Enums.BonusTypeOptionsBetway));
                    else
                        arrBonus = (int[])Enum.GetValues(typeof(Enums.BonusTypeOptions));
                    var arrTransfer = (int[])Enum.GetValues(typeof(Enums.TransferTypeOptions));
                    var arrKYC = (int[])Enum.GetValues(typeof(Enums.KYCTypeOptions));
                    var arrKYCBW = (int[])Enum.GetValues(typeof(Enums.KYCTypeOptionsBW));
                    var arrDepositValidation = (int[])Enum.GetValues(typeof(Enums.DepositValidationTypeOptionFun88));
                    string strCategoryIDs = string.Empty;
                    if (isBetway)
                        strCategoryIDs = string.Join(",", arrDeposit) + "," + string.Join(",", arrWithrawal) + "," + string.Join(",", arrBonus) + "," + string.Join(",", arrKYCBW);
                    else
                        strCategoryIDs = string.Join(",", arrDeposit) + "," + string.Join(",", arrWithrawal) + "," + string.Join(",", arrBonus) + "," + string.Join(",", arrTransfer) + "," + string.Join(",", arrKYC) + "," + string.Join(",", arrDepositValidation);
                    return strCategoryIDs;
                }
                else
                {

                    var arrDeposit = (int[])Enum.GetValues(typeof(Enums.DepositMessageTypeOptions));
                    var arrWithrawal = (int[])Enum.GetValues(typeof(Enums.WithdrawalMessageTypeOptions));
                    int[] arrBonus;
                    if (businessUnit == BusinessUnit.FUN88)
                        arrBonus = (int[])Enum.GetValues(typeof(Enums.BonusTypeOptionsFun88));
                    else if (businessUnit == BusinessUnit.BETWAY)
                        arrBonus = (int[])Enum.GetValues(typeof(Enums.BonusTypeOptionsBetway));
                    else
                        arrBonus = (int[])Enum.GetValues(typeof(Enums.BonusTypeOptions));
                    var arrTransfer = (int[])Enum.GetValues(typeof(Enums.TransferTypeOptions));
                    var strCategoryIDs = string.Join(",", arrDeposit) + "," + string.Join(",", arrWithrawal) + "," + string.Join(",", arrBonus) + "," + ((!isBetway) ? string.Join(",", arrTransfer) : string.Empty);
                    return strCategoryIDs;

                }
            }
            catch (Exception ex) { throw ex; }

        }

        #endregion

        #region PushToHangFire

        public void PushToHangFire(int _messageID)
        {
            int _failDeliveryState = (PersonalMessageDeliveryState().Where(x => x.Name.ToUpper().Contains("FAIL")).Select(x => x.ID).FirstOrDefault());
            string _HangFireUrl = System.Configuration.ConfigurationManager.AppSettings["BO.Hydra_PersonalMessageWebServiceURL"];
            var customErrorConfig = System.Configuration.ConfigurationManager.AppSettings["ShowCustomError"];
            bool displayCustomError = true;
            if (customErrorConfig != null)
            {
                displayCustomError = Convert.ToBoolean(customErrorConfig);
            }

            _logger.Trace("PersonalMessageRepository | PushToHangFire | URL: {0} | MessageID: {1}", _HangFireUrl, _messageID.ToString());

            try
            {
                string bodyMessage = string.Format("messageID={0}&businessUnit={1}&isAnnouncement={2}", _messageID, _buCode, false);
                CallAPI(string.Format(_HangFireUrl, _messageID, _buCode, false), bodyMessage);
            }
            catch (Exception ex)
            {
                _logger.Error("PersonalMessageRepository | PushToHangFire | URL: {0} | Brand: {1} | ErrorMessage: {2}: | StackTrace: {3}", _HangFireUrl, _buCode, ex.Message, ex.StackTrace);
                UpdatePersonalMessageState(_messageID, _failDeliveryState);
                if (displayCustomError)
                    throw new System.ArgumentException(EnumExtensionMethods.GetDescription(ErrorCodes.ERR_GENERAL_BUSINESS));
                throw ex;
            }
        }

        public bool CallAPI(string url, string bodyMessage = "")
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                if (_buCode.ToUpper() == "FUN88")
                {
                    request.Method = "POST";
                    var byteBody = Encoding.UTF8.GetBytes(bodyMessage);
                    request.ContentLength = byteBody.Length;
                    request.ContentType = "application/x-www-form-urlencoded";
                    using (var requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(byteBody, 0, byteBody.Length);
                    }

                }
                else request.Method = "GET";

                string resultHtml = string.Empty;

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var responseStream = response.GetResponseStream())
                    {
                        if (responseStream != null)
                        {
                            using (var result = new StreamReader(responseStream))
                            {
                                resultHtml = result.ReadToEnd();
                                _logger.Trace("PersonalMessageRepository | PushToHangfire | CallAPI | URL: {0} | StatusCode: {1} | ReturnHtml: {2}:", url, response.StatusCode.ToString(), resultHtml);
                                if (response.StatusCode.ToString().ToUpper() != "OK")
                                {
                                    return false;
                                }
                                return true;
                            }
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("PersonalMessageRepository | PushToHangfire | CallAPI | URL: {0} | Brand: {1} | ErrorMessage: {2}: | StackTrace: {3}", url, _buCode, ex.Message, ex.StackTrace);
                throw ex;
            }
        }

        public bool UpdatePersonalMessageState(int _messageID, int _deliveryStateID, string _updatedBy = "")
        {
            bool _result = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(_dbAnnouncementConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageAnnouncementUpdateDeliveryStatus";
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = _messageID });
                        command.Parameters.Add(new SqlParameter("@DeliveryStatusID", SqlDbType.NVarChar) { Value = _deliveryStateID });
                        command.Parameters.Add(new SqlParameter("@ModifiedBy", SqlDbType.NVarChar) { Value = _updatedBy });
                        command.Parameters.Add(new SqlParameter("@IsAnnouncement", SqlDbType.Bit) { Value = false });
                        SqlParameter returnParameter = command.Parameters.Add("RetVal", SqlDbType.Int);
                        returnParameter.Direction = ParameterDirection.ReturnValue;

                        command.ExecuteNonQuery();

                        int returnValue = (int)returnParameter.Value;
                        _result = (returnValue == 1) ? true : false;

                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _result;

        }

        #endregion


        #region DEBUGGING PURPOSE
        /// <summary>
        /// Inserts Personal Message using Template ID 
        /// </summary>
        /// <returns>TransactionID, MessageID, Result flag</returns>
        internal PersonalMessageCreationResponse PersonalMessageUsingTemplateSkipHF(PersonalMessageCreationRequest _request, bool skipHF = false)
        {
            PersonalMessageCreationResponse _response = new PersonalMessageCreationResponse();

            try
            {
                if ((_request.IsSendToAll == false) && (_request.MemberCode == null))
                    throw new System.ArgumentException("Send To All flag is set to false. Member code/s required.", "PersonalMessageUsingTemplate");

                if (_request.MemberCode != null && _request.MemberCode.Any() && _request.MemberCode.Count() > _DefaultMemberCodeLimit)
                {
                    throw new System.ArgumentException("Member code limit exceeded. Limit = " + _DefaultMemberCodeLimit.ToString() + ".", "PersonalMessageUsingTemplate");
                }

                if (DBPersonalMessageContentValidation(_request.TemplateID))
                {
                    DataTable _dtMemberCode = new DataTable();
                    if (_request.MemberCode != null && _request.MemberCode.Any())
                        _dtMemberCode = UserDefineTables(_request.MemberCode, "MemberCode");
                    _response.MessageID = DBPersonalMessageInsertion(_request, _dtMemberCode);
                    var _transactiondata = DBListMessage(_request, _response.MessageID);
                    _response.TransactionID = DBPersonalMessageTransactionInsertion(_transactiondata);
                    _response.Result = (_response.MessageID > 0 && _response.TransactionID > 0);
                    if (skipHF == false)
                        PushToHangFire(_response.MessageID);

                }
                else
                {
                    _response.MessageID = _response.TransactionID = 0;
                    _response.Result = false;
                    _response.ErrorMessage = "Invalid template content.";
                }

            }
            catch (Exception ex)
            {
                _response = new PersonalMessageCreationResponse
                {
                    Result = false,
                    ErrorMessage = ex.Message.ToString()
                };

            }
            return _response;
        }

        #endregion


        #region Total Sent Count
        internal List<MessageCountDetails> MessageCountDetailsDataTableBuilder(PMHydraRetrievalResponse result)
        {
            try
            {
                List<MessageCountDetails> messages = new List<MessageCountDetails>();
                List<string> languageList = new List<string>();

                if (result.MessageItem.ExpireDate != null)
                    result.MessageItem.ExpireDate = Convert.ToDateTime(result.MessageItem.ExpireDate).ToLocalTime();

                languageList.Add(StringHelper.GetLanguageCode(result.MessageItem.LanguageCode).ToLower());

                if (result.MessageContentLang != null && result.MessageContentLang.Count > 0)
                {
                    foreach (HydraMessageContentLang messageContent in result.MessageContentLang)
                    {
                        languageList.Add(StringHelper.GetLanguageCode(messageContent.LanguageCode).ToLower());
                    }
                }
                messages.Add(new MessageCountDetails
                {
                    MessageId = (int)result.MessageItem.MessageID,
                    LanguageList = languageList,
                    ExpiredDate = result.MessageItem.ExpireDate
                });

                return messages;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Repository | MessageDetailsDataTableBuilder Error: {0} | Error message: {1}, Stack Trace {2} [messageId : {3} ]", ex, ex.Message, ex.StackTrace.ToString(), result.MessageItem.ExpireDate));
                throw ex;
            }
        }



        internal bool UpdateExpireAndDeactivedTotalSentCount(int messageId, int totalSent)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Repository | Function Name: UpdateExpireAndDeactivedTotalSentCount"));
                using (var conn = new SqlConnection(_dbAnnouncementConnection))
                {
                    string query = @"sp_UpdateTotalSentCountById";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new { MessageID = messageId, TotalSent = totalSent });

                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    conn.Execute(query, param, commandType: CommandType.StoredProcedure);
                    var success = Convert.ToBoolean(param.Get<int>("@SuccessStatus"));

                    return success;

                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Repository | UpdateExpireAndDeactivedTotalSentCount Error: {0} | Error message: {1}, Stack Trace {2} [messageId : {3} ]", ex, ex.Message, ex.StackTrace.ToString(), messageId));
                throw ex;
            }
        }
        #endregion

        #endregion
    }
}


