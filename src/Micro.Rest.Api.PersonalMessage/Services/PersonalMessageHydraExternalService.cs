using System;
using System.Configuration;
using System.Linq;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Repositories;
using Newtonsoft.Json;
using NLog;

namespace Micro.Rest.Api.PersonalMessage.Services
{
    public class PersonalMessageHydraExternalService : IPersonalMessageHydraExternalService
    {
        #region Properties
        private static Logger _logger = LogManager.GetLogger("PersonalMessageHydraExternalLog");
        private static PersonalMessageHydraExternalRepository _hydraExternalRepository;
        private static PersonalMessageHydraService _hydraService;
        private readonly string _BUCode;
        private readonly string connectionStringAnnouncementDB;
        private readonly string connectionStringAnnouncementDBSecondary;
        #endregion

        public PersonalMessageHydraExternalService(string buCode)
        {
            _BUCode = buCode;
            connectionStringAnnouncementDB = ConfigurationManager.ConnectionStrings[buCode + "AnnouncementDB"].ConnectionString;
            connectionStringAnnouncementDBSecondary = ConfigurationManager.ConnectionStrings[buCode + "AnnouncementDBSecondary"].ConnectionString;
            _hydraExternalRepository = new PersonalMessageHydraExternalRepository(buCode, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary);
            _hydraService = new PersonalMessageHydraService(buCode);
        }

        internal SendPersonalMessageCreationResponse SendPersonalMessage(SendPersonalMessageCreationRequest request)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra External Service | SendPersonalMessage | request {0}", JsonConvert.SerializeObject(request)));
                //Log Request
                int? externalhydraLogRequestID = _hydraExternalRepository.PersonalMessageTransactionInsertionExternalHydraLog(JsonConvert.SerializeObject(request));
                if (externalhydraLogRequestID != null && externalhydraLogRequestID != 0)
                {
                    //Validate Request
                    if (!IsValidJourneyAndCommunicationPoint(request))
                    {
                        throw new ArgumentException("CommPointID, CommPointName, JourneyID, JourneyName, one or more required parameters are empty.");
                    }

                    var response = _hydraExternalRepository.SendPersonalMessage(request, Convert.ToInt32(externalhydraLogRequestID));

                    //Push to HangFire
                    if (response.SendPersonalMessagesRes != null && response.SendPersonalMessagesRes.Any())
                    {
                        string thirdPartyApi=null;
                        if (request.SendPersonalMessages.FirstOrDefault().ThirdPartyApi != null)
                        {
                            thirdPartyApi = request.SendPersonalMessages.FirstOrDefault().ThirdPartyApi.ToString();
                        }                       
                        
                        foreach (var message in response.SendPersonalMessagesRes)
                        {

                            try
                            {
                                _hydraService.LocateMessageJob(message.PersonalMessageID, _BUCode, false, null,thirdPartyApi);
                            }
                            catch (Exception ex)
                            {
                                _logger.Error(String.Format("Personal Message Hydra External Service | SendPersonalMessage | error message: {0} | Stack Trace{1} | [MessageID={2}]", ex.Message, ex.StackTrace, message.PersonalMessageID));
                                response.SendPersonalMessagesRes.Where(x => x.PersonalMessageID == message.PersonalMessageID).ToList().ForEach(x => { x.PersonalMessageStatusID = (int)Enums.MessageStatus.Deactivated; x.Result = false; });
                            }
                        }
                    }

                    response.TimeStamp = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss.fff");
                    //Log Response
                    int? externalhydraLogResponseID = _hydraExternalRepository.PersonalMessageTransactionInsertionExternalHydraLog(JsonConvert.SerializeObject(response), externalhydraLogRequestID);

                    return response;
                }
                else
                {
                    throw new ArgumentException("Unable to insert request to ExternalHydraLog.", "SendPersonalMessage");
                }
            }
            catch (Exception ex)
            {
                _logger.Error(String.Format("Personal Message External Service Error | SendPersonalMessage | error message: {0} | Stack Trace{1}", ex.Message, ex.StackTrace));
                throw ex;
            }
        }

        internal GetSendPersonalMessageStatusResponse GetSendPersonalMessageStatus(GetSendPersonalMessageStatusRequest request)
        {
            try
            {
                _logger.Trace(string.Format("Personal Message Hydra External Service | GetSendPersonalMessageStatus | request : {0}", JsonConvert.SerializeObject(request)));
                var response = _hydraExternalRepository.GetSendPersonalMessageStatus(request);
                response.TimeStamp = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss.fff");
                return response;

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message External Service | GetSendPersonalMessageStatus | error message: {0} | Stack Trace{1}", ex.Message, ex.StackTrace));
                throw ex;
            }
        }

        public int PersonalMessageTransactionUpdateExternalHydra(int messageID, bool acknowledgement, int ackAttemptCount, int? jobID)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra External Service | PersonalMessageTransactionUpdateExternalHydra | messageID: {0} | acknowledgement{1} | ackAttemptCount {2} | jobID {3}", messageID, acknowledgement, ackAttemptCount, (jobID == null ? string.Empty : jobID.ToString())));
                return _hydraExternalRepository.PersonalMessageTransactionUpdateExternalHydra(messageID, acknowledgement, ackAttemptCount, jobID);

            }
            catch (Exception ex)
            {
                _logger.Error(String.Format("Personal Message External Service Error | PersonalMessageTransactionUpdateExternalHydra | error message: {0} | Stack Trace{1}", ex.Message, ex.StackTrace));
                throw ex;
            }

        }

        private bool IsValidJourneyAndCommunicationPoint(SendPersonalMessageCreationRequest request)
        {
            bool nonNull = !string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().CommPointID) &&
                                 !string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().CommPointName) &&
                                 !string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().JourneyID) &&
                                 !string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().JourneyName);

            bool allNull = string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().CommPointID) &&
                                string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().CommPointName) &&
                                string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().JourneyID) &&
                                string.IsNullOrEmpty(request.SendPersonalMessages.FirstOrDefault().JourneyName);

            return nonNull || allNull;
        }
    }
}