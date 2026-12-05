
undefined * Catch_All_1801f95b6(void)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Out of memory","CTopoDataMgr::CreateProcedure",0x45);
  }
  return &DAT_180108cf3;
}

