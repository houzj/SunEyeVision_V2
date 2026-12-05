
undefined8 FUN_1806b3240(undefined8 param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  longlong lStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  int iStack_40;
  undefined8 uStack_3c;
  undefined2 uStack_34;
  int iStack_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 uStack_18;
  undefined8 uStack_10;
  
  uVar3 = 0xfffffffffffffffe;
  if ((param_2 == 0) || (param_3 == 0)) {
    uVar3 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18057a5b0(1);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,1,&UNK_1807ed418,&UNK_1807ed250,0x2f9,param_3,uVar3);
    }
    iStack_40 = (int)param_3;
    lStack_50 = iStack_40 + param_2;
    uStack_48 = 0;
    uStack_3c = 0;
    uStack_34 = 0;
    uStack_2c = 0;
    uStack_28 = 0x4000000;
    uStack_24 = 0x2000000;
    uStack_20 = uRam0000000180852068;
    uStack_1c = uRam0000000180852068;
    uStack_18 = 0;
    uStack_10 = 0;
    lStack_58 = param_2;
    iStack_30 = iStack_40;
    FUN_1806f8770(&lStack_58,iStack_40 + 0x400,iStack_40 + 0x400);
    cVar1 = FUN_1806f6080(param_4,&lStack_58);
    if (cVar1 == '\0') {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807e62f0,&UNK_1807ed250,0x302,param_3);
      }
      FUN_1806f7480(&lStack_58);
      uVar3 = 0xe0000204;
    }
    else {
      FUN_1806f7480(&lStack_58);
      cVar1 = FUN_18057a5b0(1);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,1,&UNK_1807ed400,&UNK_1807ed250,0x30c);
      }
      uVar3 = 0;
    }
  }
  return uVar3;
}

