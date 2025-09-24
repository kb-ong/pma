using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PromotionContent
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string TextEditor { get; set; }
        public string TextEditorImages { get; set; }
        public string HtmlPath { get; set; }
    }
    //Applies to ManualPromotionContent,  OtherPromotionContent, RebatePromotionContent
    public class BonusPromotionContent
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string TextEditor { get; set; }
        public List<string> TextEditorImages { get; set; }
        public string HtmlPath { get; set; }

    }

    public class RainingPromotionContent
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string TextEditor { get; set; }
        public List<string> TextEditorImages { get; set; }
        public string GameRulesTitle { get; set; }
        public string GameRulesDescription { get; set; }
        public string GameRulesTextEditor { get; set; }
        public List<string> GameRulesTextEditorImages { get; set; }
        public string HtmlPath { get; set; }

    }
}