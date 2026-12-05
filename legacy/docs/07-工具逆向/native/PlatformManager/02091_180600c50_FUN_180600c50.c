
undefined4
FUN_180600c50(longlong param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4,
             undefined8 param_5,undefined8 param_6)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar5;
  undefined4 uVar6;
  
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  lVar1 = param_1 + 0x7f978;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (*(code **)(param_1 + 0x7f968) == (code *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807ddb80,&UNK_1807ddba8,CONCAT44(uVar3,0x78e));
    }
    uVar3 = 0xe000000f;
  }
  else {
    uVar4 = *(undefined8 *)(param_1 + 0x7f970);
    uVar3 = (**(code **)(param_1 + 0x7f968))(param_2,param_3,param_4,param_5,param_6,uVar4);
    uVar5 = (undefined4)((ulonglong)param_6 >> 0x20);
    uVar6 = (undefined4)((ulonglong)uVar4 >> 0x20);
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,2,&UNK_1807ddb58,&UNK_1807ddba8,CONCAT44(uVar5,0x792),
                    CONCAT44(uVar6,param_2),uVar3);
    }
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar3;
}

