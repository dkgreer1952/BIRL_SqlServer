use BIRL;
select g2.*, l2.listname, l2.description, q2.qty from
(
    select g.listid, count(g.bookid) as NumBooks, g.rank, g.ownerid from
    (
        select L2.LISTID, g2.bookid, g2.rank, g2.qty, L2.Ownerid from
        (  
            select coalesce(l.listid, q.listid) as listId,
            L.bookid, 
            coalesce(L.rank, q.rank) as rank,  
            q.qty,
            coalesce(l.ownerid, q.ownerid) as Ownerid
            from bookslistslink L
            full outer join lists_qty q
            on 
            (
            L.OWNERID = q.ownerid
            and L.listid = q.listid
            and L.rank = q.RANK
            )
       ) as g2
       right join lists L2 on ((g2.listid = L2.LISTID) and (g2.ownerid = L2.OWNERID))
    ) as g
    group by g.listid, g.ownerid, g.rank
) g2
inner join lists l2 on ((g2.listid = l2.listid) and (g2.ownerid = l2.ownerid))
left join lists_qty q2 on ((q2.listid = g2.listid) and (q2.ownerid = g2.ownerid) and (q2.rank = g2.rank))
where l2.ownerid='keith'
