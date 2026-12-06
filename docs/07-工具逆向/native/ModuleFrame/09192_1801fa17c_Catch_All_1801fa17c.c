
undefined * Catch_All_1801fa17c(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  *(undefined4 *)(param_2 + 0x30) = 0xe0000003;
  **(undefined4 **)(param_2 + 0x68) = 0xe0000003;
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Allocate memory failed","CTopoDataMgr::BatchAddModuleParallel",
                  0x976);
  }
  return &DAT_1801151ae;
}

