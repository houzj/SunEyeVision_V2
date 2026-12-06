
undefined8
FUN_18007c090(longlong param_1,undefined8 param_2,undefined4 param_3,longlong param_4,
             undefined8 param_5)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar3;
  
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  if (param_4 == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18001db50();
      FUN_180015b40(uVar2,4,"[%s@%d] Param value is null","CCustomOutputHandler::SetImage",
                    CONCAT44(uVar3,0x352));
    }
    uVar2 = 0xe0000001;
  }
  else {
    uVar2 = FUN_18008e7e0(*(undefined8 *)(param_1 + 8));
    uVar2 = FUN_1800c9d80(uVar2,*(undefined4 *)(param_1 + 4),param_2,param_3,param_4,param_5);
  }
  return uVar2;
}

