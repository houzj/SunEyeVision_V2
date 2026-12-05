
int FUN_1805eff10(ulonglong param_1,undefined8 param_2)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  ulonglong auStackX_8 [4];
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar5;
  undefined8 uVar6;
  
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uVar6 = 0xfffffffffffffffe;
  auStackX_8[0] = param_1 & 0xffffffff00000000;
  iVar3 = FUN_18068d1a0(param_1,param_2,auStackX_8);
  uVar1 = auStackX_8[0];
  if (iVar3 == 0) {
    iVar3 = (int)auStackX_8[0];
    if ((int)auStackX_8[0] == 0) {
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,2,&UNK_1807db070,&UNK_1807db0e0,0x1ff8);
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807db0a0,&UNK_1807db0e0,0x1ff4,CONCAT44(uVar5,iVar3),uVar6);
      }
    }
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    (**(code **)(lRam0000000180879460 + 0x18))(0x180879460,uVar1 & 0xffffffff);
    iVar3 = 0;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807db0e0,0x1ff1,&UNK_1807db118,uVar6);
    }
  }
  return iVar3;
}

