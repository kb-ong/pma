using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core
{
    public class Page
    {
        /// <summary>
        /// The _current page
        /// </summary>
        private int _currentPage;

        /// <summary>
        /// The _items per page
        /// </summary>
        private int _itemPerPage;

        /// <summary>
        /// Gets or sets Current Page, default to page 1
        /// </summary>
        /// <value>
        /// The current page.
        /// </value>
        public int CurrentPage
        {
            get
            {
                return this._currentPage == 0 ? 1 : this._currentPage;
            }

            set
            {
                this._currentPage = value;
            }
        }

        /// <summary>
        /// Gets or sets Total Pages
        /// </summary>
        /// <value>
        /// The total pages.
        /// </value>
        public int TotalPages { get; set; }

        /// <summary>
        /// Gets or sets total record count
        /// </summary>
        /// <value>
        /// The total items.
        /// </value>
        public int TotalItems { get; set; }

        /// <summary>
        /// Gets or sets Item per page, default is 10 (According to AppSettings]
        /// </summary>
        /// <value>
        /// The items per page.
        /// </value>
        public int ItemsPerPage 
        { 
            get
            {
                return this._itemPerPage == 0 ? int.Parse(System.Configuration.ConfigurationManager.AppSettings["PageSize"]) : this._itemPerPage;
            }
            set
            {
                this._itemPerPage = value;
            }
        }
    }
}
