
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800b4540(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  
  puVar1 = *(undefined8 **)(param_1 + 0x20);
  iVar6 = 0;
  puVar2 = (undefined8 *)*puVar1;
  while (puVar2 != puVar1) {
    if (puVar2[4] == 0) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Memory block address is empty",
                      "CMemoryPoolForThread::OutputAllocRecord",0x9b);
      }
    }
    else {
      cVar5 = FUN_18001dbc0(2);
      if (cVar5 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [%d] block 0x%x is held by module %d",
                      "CMemoryPoolForThread::OutputAllocRecord",0x96,iVar6,puVar2[4],
                      *(undefined4 *)(puVar2 + 5));
      }
      iVar6 = iVar6 + 1;
    }
    if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
      puVar3 = (undefined8 *)puVar2[2];
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar5 = *(char *)((longlong)*puVar3 + 0x19);
        puVar2 = puVar3;
        puVar3 = (undefined8 *)*puVar3;
        while (cVar5 == '\0') {
          cVar5 = *(char *)((longlong)*puVar3 + 0x19);
          puVar2 = puVar3;
          puVar3 = (undefined8 *)*puVar3;
        }
      }
      else {
        cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
        puVar4 = (undefined8 *)puVar2[1];
        puVar3 = puVar2;
        while ((puVar2 = puVar4, cVar5 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
          cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar4 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
        }
      }
    }
  }
  return;
}

