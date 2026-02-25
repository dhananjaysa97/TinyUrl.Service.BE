using System;
using System.Collections.Generic;
using System.Text;

namespace TinyUrl.Core.Models;

public record UrlMapping(string LongUrl, string ShortCode)
{
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    private int _clickCount = 0;
    public int ClickCount { get { return _clickCount; } }

    public void IncrementClicks() => Interlocked.Increment(ref _clickCount);
}
