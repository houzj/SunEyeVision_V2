
int FUN_1805ee530(ulonglong param_1,undefined8 param_2)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  ulonglong auStackX_8 [2];
  undefined8 auStackX_18 [2];
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar5;
  undefined8 uVar6;
  
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uVar6 = 0xfffffffffffffffe;
  auStackX_8[0] = param_1 & 0xffffffff00000000;
  auStackX_18[0] = 0;
  iVar3 = FUN_1806884a0(param_1,param_2,auStackX_8,auStackX_18);
  uVar1 = auStackX_8[0];
  if (iVar3 == 0) {
    iVar3 = (int)auStackX_8[0];
    if ((int)auStackX_8[0] == 0) {
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,2,&UNK_1807dad60,&UNK_1807dad28,0x1e25);
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807dac38,&UNK_1807dad28,0x1e21,CONCAT44(uVar5,iVar3),uVar6);
      }
    }
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    (**(code **)(lRam0000000180879460 + 8))(0x180879460,uVar1 & 0xffffffff,auStackX_18[0]);
    iVar3 = 0;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807dad28,0x1e1e,&UNK_1807dac68,uVar6);
    }
  }
  return iVar3;
}

