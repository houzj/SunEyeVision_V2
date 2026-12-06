
undefined8
FUN_18007c140(longlong param_1,undefined8 param_2,undefined4 param_3,longlong param_4,
             undefined4 param_5)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar4;
  
  uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  if (param_4 == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18001db50();
      FUN_180015b40(uVar2,4,"[%s@%d] Param value is null","CCustomOutputHandler::SetPointset",
                    CONCAT44(uVar4,0x35f));
    }
    uVar2 = 0xe0000001;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 8);
    uVar3 = FUN_18008e7e0(uVar2);
    uVar2 = FUN_1800c9e40(uVar3,*(undefined4 *)(param_1 + 4),param_2,param_3,param_4,param_5,uVar2);
  }
  return uVar2;
}

