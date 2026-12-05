
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b2b20(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 *param_5,undefined8 *param_6,undefined8 param_7,undefined8 param_8,
                  undefined8 *param_9,undefined8 *param_10,ulonglong param_11)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined *puStack_50;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_28 = param_11;
  puStack_50 = &UNK_1805b2b51;
  FUN_1805c1410(param_1,param_2,param_7,param_8);
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if ((int)param_2 == 1) {
    if (param_9 != param_5) {
      uVar3 = *param_9;
      *param_9 = *param_5;
      *param_5 = uVar3;
      uVar3 = param_9[1];
      param_9[1] = param_5[1];
      param_5[1] = uVar3;
    }
    if (param_10 != param_6) {
      uVar3 = *param_10;
      *param_10 = *param_6;
      *param_6 = uVar3;
      uVar3 = param_10[1];
      param_10[1] = param_6[1];
      param_6[1] = uVar3;
    }
  }
  else {
    iVar2 = FUN_1805bfb20();
    if (iVar2 != 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_58 = 0xf1;
        FUN_18057a4b0(uVar3,4,&UNK_1807d1728,&UNK_1807d1778);
      }
      uStack_28 = 0xf;
      uStack_30 = 0;
      uStack_40 = 0;
      FUN_180577de0(&uStack_40,&UNK_1807d1750,0xf);
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      (**(code **)(lRam0000000180879460 + 0x30))(0x180879460,0xffffffff,iVar2,&uStack_40);
      if (0xf < uStack_28) {
        __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
      }
    }
    iVar2 = FUN_1805c0260();
    if (iVar2 != 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_58 = 0xf9;
        FUN_18057a4b0(uVar3,4,&UNK_1807d1808,&UNK_1807d1778);
      }
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}

