
undefined * Catch_All_1801f813a(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Allocate CPointsetMappingInfo failed",
                  "CSingleModuleRst::SetPointset",0x1e9);
  }
  FUN_1800f9f60(*(longlong *)(param_2 + 0x68) + 0xa0,*(undefined8 *)(param_2 + 0x58));
  return &DAT_1800f6023;
}

