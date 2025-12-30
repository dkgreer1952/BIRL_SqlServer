SELECT [ListName]
      ,[ListId]
      ,[ListDescription]
      ,[Rank]
      ,[NumBooks]
      ,[Qty]
      ,[OwnerId]
  FROM [BIRL].[dbo].[vw_BooksAndListsByRank]
  order by [ListName], CASE
                WHEN [Rank] IS NULL THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END DESC, [Rank]