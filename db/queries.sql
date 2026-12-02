SELECT "Number", "Title", "Status", "CreatedAt" 
FROM "Incidents" 
WHERE "Status" = 'New' 
ORDER BY "CreatedAt" DESC;

SELECT i."Number", i."Title", c."Name" AS category_name
FROM "Incidents" i
JOIN "Categories" c ON c."Id" = i."CategoryId"
WHERE i."Status" = 'InProgress';

SELECT "Status", COUNT(*) AS count
FROM "Incidents"
GROUP BY "Status";


UPDATE "Incidents" 
SET "Status" = 'Done' 
WHERE "Id" = 1;