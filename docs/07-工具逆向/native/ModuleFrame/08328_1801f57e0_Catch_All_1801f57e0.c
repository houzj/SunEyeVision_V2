
undefined8 Catch_All_1801f57e0(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Allocate memory failed","CModuleRstDispatcher::Start",199);
  }
  *(undefined4 *)(*(longlong *)(param_2 + 0x60) + 0xe0) = 0;
  return 0x1800d3fa0;
}

