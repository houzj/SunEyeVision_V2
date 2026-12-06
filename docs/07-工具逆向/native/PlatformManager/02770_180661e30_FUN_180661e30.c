
undefined8 FUN_180661e30(longlong param_1,int param_2,longlong param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  
  if (param_3 == 0) {
    uVar3 = 0xe0000001;
  }
  else {
    lVar1 = param_1 + 0x250;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    if (param_2 == 0x19) {
      FUN_1805fb890(param_1 + 0x278,param_3);
      uVar3 = 0;
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807e7070,&UNK_1807e7048,0x7a,param_2);
      }
      uVar3 = 0xe0000007;
    }
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
  }
  return uVar3;
}

