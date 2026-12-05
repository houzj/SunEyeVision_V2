
undefined * Catch_All_1801f51d4(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Allocate memory failed",
                  "CModuleRstCache::QueryModuleHistoryResult",0x576);
  }
  *(undefined4 *)(param_2 + 0x160) = 0xe0000003;
  return &DAT_1800ce1d0;
}

