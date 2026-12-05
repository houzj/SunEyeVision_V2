
undefined8 FUN_1806a5090(longlong param_1,int param_2)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  
  lVar1 = param_1 + 0x2b0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (param_2 == 0x19) {
    if (*(longlong **)(param_1 + 0x2d8) != (longlong *)0x0) {
      (**(code **)(**(longlong **)(param_1 + 0x2d8) + 0x48))();
      param_1 = param_1 + 0x2d8;
code_r0x0001806a5107:
      FUN_1805fb400(param_1);
    }
  }
  else {
    if (param_2 != 0x1a) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807e7070,&UNK_1807eba90,0x23a,param_2);
      }
      uVar3 = 0xe0000007;
      goto code_r0x0001806a514f;
    }
    if (*(longlong **)(param_1 + 0x2e8) != (longlong *)0x0) {
      (**(code **)(**(longlong **)(param_1 + 0x2e8) + 0x48))();
      param_1 = param_1 + 0x2e8;
      goto code_r0x0001806a5107;
    }
  }
  uVar3 = 0;
code_r0x0001806a514f:
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar3;
}

