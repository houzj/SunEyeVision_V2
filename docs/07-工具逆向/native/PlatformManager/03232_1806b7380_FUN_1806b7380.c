
undefined8 FUN_1806b7380(longlong param_1,longlong param_2,longlong *param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  
  if ((*(longlong *)(param_2 + 0x10) == 0) || (*param_3 == 0)) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807ed9d0,&UNK_1807eda00,0x240);
    }
    uVar3 = 0xe0000001;
  }
  else {
    lVar1 = param_1 + 0x20;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    uVar3 = FUN_1806b8600(param_1 + 0x10,param_2);
    FUN_18059f240(uVar3,param_3);
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
    uVar3 = 0;
  }
  return uVar3;
}

