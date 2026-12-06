
void FUN_180102200(longlong param_1)

{
  byte bVar1;
  int iVar2;
  byte *pbVar3;
  byte *pbVar4;
  byte *pbVar5;
  
  pbVar3 = *(byte **)(param_1 + 8);
  while ((((uint)(int)(char)*pbVar3 >> 7 & 1) == 0 && (iVar2 = isspace((uint)*pbVar3), iVar2 != 0)))
  {
    pbVar3 = pbVar3 + 1;
  }
  *(byte **)(param_1 + 8) = pbVar3;
  pbVar4 = pbVar3;
  if (*pbVar3 != 0) {
    do {
      if ((((uint)(int)(char)*pbVar3 >> 7 & 1) == 0) && (iVar2 = isspace((uint)*pbVar3), iVar2 != 0)
         ) {
        while ((((uint)(int)(char)*pbVar3 >> 7 & 1) == 0 &&
               (iVar2 = isspace((uint)*pbVar3), iVar2 != 0))) {
          pbVar3 = pbVar3 + 1;
        }
        pbVar5 = pbVar4;
        if (*pbVar3 == 0) break;
        *pbVar4 = 0x20;
        pbVar4 = pbVar4 + 1;
      }
      bVar1 = *pbVar3;
      pbVar3 = pbVar3 + 1;
      pbVar5 = pbVar4 + 1;
      *pbVar4 = bVar1;
      pbVar4 = pbVar5;
    } while (*pbVar3 != 0);
    *pbVar5 = 0;
  }
  return;
}

