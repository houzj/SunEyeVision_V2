
undefined8 FUN_180661f00(longlong param_1,int param_2)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  
  lVar1 = param_1 + 0x250;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (param_2 == 0x19) {
    if (*(longlong **)(param_1 + 0x278) != (longlong *)0x0) {
      (**(code **)(**(longlong **)(param_1 + 0x278) + 0x48))();
      FUN_1805fb400(param_1 + 0x278);
    }
    uVar3 = 0;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807e7070,&UNK_1807e6fd0,0x8d,param_2);
    }
    uVar3 = 0xe0000007;
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar3;
}

