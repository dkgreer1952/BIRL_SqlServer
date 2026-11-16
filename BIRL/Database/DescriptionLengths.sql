SELECT TOP (1000) [BookId]
      ,[Title]
      ,[Comments]
      ,LEN([Description]) as DescLen
      ,[OwnerId]
      ,[CreateDate]
      ,[ModDate]
  FROM [BIRL].[dbo].[Books]
  order by DescLen desc