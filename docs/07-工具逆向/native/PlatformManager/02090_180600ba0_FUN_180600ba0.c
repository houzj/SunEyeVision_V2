
undefined8 FUN_180600ba0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807ddbc8,&UNK_1807ddb30,0x782,param_2,param_3);
  }
  lVar1 = param_1 + 0x7f978;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  *(undefined8 *)(param_1 + 0x7f968) = param_2;
  *(undefined8 *)(param_1 + 0x7f970) = param_3;
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

