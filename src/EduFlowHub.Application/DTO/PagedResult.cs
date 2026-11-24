using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.DTO
{
    public sealed record PagedResult<T>
        (
        IReadOnlyList<T> Items,
        int Page,
        int PageSize,
        int TotalCount
        )
    {
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

        public bool HasNext => Page < TotalPages;

        public bool HasPrevious => Page > 1;
    }

    public sealed record PageRequest
    {
        private const int MaxPageSize = 100;

        private int _page = 1;
        private int _pageSize = 20;

        public int Page
        {
            get => _page;
            init => _page = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            init => _pageSize = value switch
            {
                < 1 => 20,
                > MaxPageSize => MaxPageSize,
                _ => value,
            };
        }

        public int Skip => (Page - 1) * PageSize;
    }
}
