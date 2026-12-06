
undefined * Catch_All_1801e9fb0(void)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Catch exception","CModuleIntRst::InsertValue",0x7c);
  }
  return &DAT_18000fc98;
}

