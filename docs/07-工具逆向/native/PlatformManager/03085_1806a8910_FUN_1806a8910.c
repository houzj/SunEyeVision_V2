
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a8910(undefined8 param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined8 uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_68;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined8 uStack_4f;
  undefined8 uStack_47;
  undefined8 uStack_3f;
  undefined8 uStack_37;
  undefined8 uStack_2f;
  undefined2 uStack_27;
  undefined1 uStack_25;
  ulonglong uStack_18;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if (*(longlong *)(param_2 + 0x10) == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_c8 = 0x9a;
      FUN_18057a4b0(uVar3,4,&UNK_1807ebe78,&UNK_1807ebe60);
    }
  }
  else {
    uStack_78 = 0xf;
    uStack_80 = 0;
    uStack_90 = 0;
    iVar2 = FUN_1806a9000(param_1,&uStack_90);
    if (iVar2 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_c8 = 0xa3;
        FUN_18057a4b0(uVar3,4,&UNK_1807ebf68,&UNK_1807ebe60);
      }
    }
    else {
      uStack_68 = 0;
      uStack_67 = 0;
      uStack_5f = 0;
      uStack_57 = 0;
      uStack_4f = 0;
      uStack_47 = 0;
      uStack_3f = 0;
      uStack_37 = 0;
      uStack_2f = 0;
      uStack_27 = 0;
      uStack_25 = 0;
      FUN_180583670(&uStack_b0,param_2,&uStack_68);
      iVar2 = FUN_1806a91a0();
      if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
        uVar3 = FUN_18057a310();
        uStack_c8 = 0xb3;
        FUN_18057a4b0(uVar3,4,&UNK_1807ebf90,&UNK_1807ebe60);
      }
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
    }
    if (0xf < uStack_78) {
      __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_e8);
  return;
}

