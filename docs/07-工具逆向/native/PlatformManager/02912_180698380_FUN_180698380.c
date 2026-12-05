
undefined8 FUN_180698380(longlong param_1,undefined4 param_2,longlong *param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined4 auStackX_10 [2];
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  auStackX_10[0] = param_2;
  cVar2 = FUN_1806982f0();
  if (cVar2 == '\0') {
    if (*param_3 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807e9b38,&UNK_1807e9c30,0x124,auStackX_10[0],uVar4);
      }
      uVar4 = 0xe0000003;
    }
    else {
      lVar1 = param_1 + 8;
      if (lVar1 != 0) {
        EnterCriticalSection(lVar1);
      }
      uVar4 = FUN_18059f2c0(param_1 + 0x30,auStackX_10);
      FUN_18059f240(uVar4,param_3);
      if (lVar1 != 0) {
        LeaveCriticalSection(lVar1);
      }
      uVar4 = 0;
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807e9b60,&UNK_1807e9c30,0x11e,auStackX_10[0],uVar4);
    }
    uVar4 = 0xe0000303;
  }
  return uVar4;
}

