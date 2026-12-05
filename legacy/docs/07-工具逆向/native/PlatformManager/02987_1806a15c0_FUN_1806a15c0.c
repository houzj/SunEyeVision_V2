
undefined8 FUN_1806a15c0(longlong param_1,undefined8 param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  
  if (param_3 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807eaee0,&UNK_1807eaf18,0x130);
    }
    uVar5 = 0xe0000001;
  }
  else {
    lVar1 = param_1 + 0x28;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    lVar2 = *(longlong *)(param_1 + 0x50);
    lVar6 = FUN_1806a2d20();
    if (*(longlong *)(param_1 + 0x58) == 0xaaaaaaaaaaaaaa9) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar3 = (code *)swi(3);
      uVar5 = (*pcVar3)();
      return uVar5;
    }
    *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + 1;
    *(longlong *)(lVar2 + 8) = lVar6;
    **(longlong **)(lVar6 + 8) = lVar6;
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
    uVar5 = 0;
  }
  return uVar5;
}

