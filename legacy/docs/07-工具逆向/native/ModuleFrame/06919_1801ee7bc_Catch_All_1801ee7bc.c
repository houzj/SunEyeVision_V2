
undefined * Catch_All_1801ee7bc(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] %s Allocate memory failed","CControlDelegate::LoadGroupData",
                  0x14d8,param_2 + 0x150);
  }
  **(undefined4 **)(param_2 + 0x68) = 0xe0000003;
  return &DAT_18005cc9d;
}

