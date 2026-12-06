
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805bba40(undefined8 param_1,undefined8 param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined4 uVar7;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_98 [32];
  undefined1 *puStack_78;
  longlong *plStack_70;
  longlong lStack_68;
  int aiStack_60 [2];
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  ulonglong uStack_20;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x723);
    FUN_18057a4b0(uVar4,2,&UNK_1807d0d60,&UNK_1807d0d28);
  }
  lStack_68 = 0;
  aiStack_60[0] = 0;
  uVar7 = FUN_1805bb610(param_1,param_2,&lStack_68,aiStack_60);
  if ((uRam0000000180879458 & 1) == 0) {
    uRam0000000180879458 = uRam0000000180879458 | 1;
    uStack_30 = 0xdabd8f1f;
    uStack_2c = 0xcc1671b3;
    uStack_28 = 0x52530baf;
    uStack_24 = 0xdc30d29f;
    uRam0000000180879448 = 0xdabd8f1f;
    uRam000000018087944c = 0xcc1671b3;
    uRam0000000180879450 = 0x52530baf;
    uRam0000000180879454 = 0xdc30d29f;
    uVar7 = FUN_180745c88(&UNK_18075e6c0);
  }
  lVar1 = lStack_68;
  lVar5 = (longlong)aiStack_60[0];
  cVar2 = FUN_1805904d0(uVar7,lStack_68,lVar5);
  if (cVar2 == '\0') {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    lStack_68 = 0;
    plStack_70 = &lStack_68;
    puStack_78 = (undefined1 *)0x0;
    iVar3 = FUN_180600c50(0x1808f6d18,0xfa6,lVar1,lVar5);
code_r0x0001805bbcba:
    if (iVar3 == 0) goto code_r0x0001805bbd37;
    uStack_38 = 0xf;
    uStack_40 = 0;
    uStack_50 = 0;
    FUN_180577de0(&uStack_50,&UNK_1807d0e30,0xc);
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    (**(code **)(lRam0000000180879460 + 0x30))(0x180879460,0xffffffff,iVar3,&uStack_50);
  }
  else {
    uStack_38 = 0xf;
    uStack_40 = 0;
    uStack_50 = 0;
    uVar7 = extraout_XMM0_Da;
    if ((uRam0000000180879458 & 1) == 0) {
      uRam0000000180879458 = uRam0000000180879458 | 1;
      uStack_30 = 0xdabd8f1f;
      uStack_2c = 0xcc1671b3;
      uStack_28 = 0x52530baf;
      uStack_24 = 0xdc30d29f;
      uRam0000000180879448 = 0xdabd8f1f;
      uRam000000018087944c = 0xcc1671b3;
      uRam0000000180879450 = 0x52530baf;
      uRam0000000180879454 = 0xdc30d29f;
      uVar7 = FUN_180745c88(&UNK_18075e6c0);
    }
    puStack_78 = &uStack_50;
    iVar3 = FUN_1805907b0(uVar7,lVar1,lVar5,&uStack_30);
    uVar4 = uStack_40;
    if (iVar3 == 0) {
      puVar6 = &uStack_50;
      if (0xf < uStack_38) {
        puVar6 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
      }
      if ((uRam00000001808f6ae8 & 1) == 0) {
        uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
        FUN_180602280();
        FUN_180745c88(&UNK_18075ed20);
      }
      lStack_68 = 0;
      plStack_70 = &lStack_68;
      puStack_78 = (undefined1 *)0x0;
      iVar3 = FUN_180600c50(0x1808f6d18,0xfa6,puVar6,(longlong)(int)uVar4);
      if (0xf < uStack_38) {
        __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
      }
      goto code_r0x0001805bbcba;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      plStack_70 = (longlong *)&UNK_1807cc870;
      puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x734);
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d0d28);
    }
  }
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
  }
code_r0x0001805bbd37:
  if (lVar1 != 0) {
    ___V_YAXPEAX_Z(lVar1);
  }
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x746);
    FUN_18057a4b0(uVar4,2,&UNK_1807d0e40,&UNK_1807d0d28);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_98);
  return;
}

