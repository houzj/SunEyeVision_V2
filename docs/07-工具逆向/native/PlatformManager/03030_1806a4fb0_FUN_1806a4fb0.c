
undefined8 FUN_1806a4fb0(longlong param_1,int param_2,longlong param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  
  if (param_3 == 0) {
    return 0xe0000001;
  }
  lVar1 = param_1 + 0x2b0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (param_2 == 0x19) {
    param_1 = param_1 + 0x2d8;
  }
  else {
    if (param_2 != 0x1a) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807e7070,&UNK_1807eba68,0x21f,param_2);
      }
      uVar3 = 0xe0000007;
      goto code_r0x0001806a5065;
    }
    param_1 = param_1 + 0x2e8;
  }
  FUN_1805fb890(param_1,param_3);
  uVar3 = 0;
code_r0x0001806a5065:
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar3;
}

