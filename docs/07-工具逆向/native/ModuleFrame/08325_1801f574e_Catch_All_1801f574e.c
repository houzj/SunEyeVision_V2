
undefined * Catch_All_1801f574e(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  char cVar2;
  undefined8 uVar3;
  
  cVar2 = FUN_18001dbc0(4);
  if (cVar2 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,4,"[%s@%d] Create module result dispatcher object failed, fatal error!",
                  "CModuleRstDispatcher::GetInstance",0x39);
  }
  puVar1 = *(undefined8 **)(param_2 + 0x60);
  *puVar1 = 0;
  puVar1[1] = 0;
  return &DAT_1800d37e0;
}

