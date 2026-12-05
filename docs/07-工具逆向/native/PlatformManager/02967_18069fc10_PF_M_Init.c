
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void PF_M_Init(undefined4 param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined2 *puVar4;
  undefined1 *puVar5;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined8 *puStack_90;
  undefined *puStack_88;
  undefined1 *puStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined2 uStack_58;
  undefined6 uStack_56;
  undefined8 uStack_48;
  ulonglong uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
                    /* 0x69fc10  3  PF_M_Init */
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if ((uRam00000001809767c0 & 1) == 0) {
    uRam00000001809767c0 = uRam00000001809767c0 | 1;
    uRam00000001809767a8 = 7;
    uRam00000001809767a0 = 0;
    uRam0000000180976790 = 0;
    uRam00000001809767b0 = 0;
    uRam00000001809767b8 = 0;
    FUN_180745c88(&UNK_18075ee10);
  }
  FUN_180643300(0x180976790);
  uStack_40 = 7;
  uStack_48 = 0;
  uStack_58 = 0;
  FUN_18058c800(&uStack_58);
  puVar4 = &uStack_58;
  if (7 < uStack_40) {
    puVar4 = (undefined2 *)CONCAT62(uStack_56,uStack_58);
  }
  FUN_1806ab720(&uStack_78,puVar4);
  FUN_180581e20(&uStack_78,&UNK_1807d56fc,4);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    puVar5 = &uStack_78;
    if (0xf < uStack_60) {
      puVar5 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
    }
    puStack_90 = (undefined8 *)FUN_1806ab720(auStack_38,&UNK_1807d25b8);
    if (0xf < (ulonglong)puStack_90[3]) {
      puStack_90 = (undefined8 *)*puStack_90;
    }
    uVar3 = FUN_18057a310();
    puStack_88 = &UNK_1807ea950;
    uStack_98 = 0x21;
    puStack_80 = puVar5;
    FUN_18057a4b0(uVar3,2,&UNK_1807ea990,&UNK_1807ea940);
    if (0xf < uStack_20) {
      __3_YAXPEAX_Z(auStack_38[0]);
    }
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_98 = 0x22;
    FUN_18057a4b0(uVar3,2,&UNK_1807ea970,&UNK_1807ea940);
  }
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  iVar2 = FUN_1806027d0(0x1808f6af0);
  if (iVar2 == 0) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    iVar2 = FUN_180616650(0x1808f6af0,param_1,&uStack_78);
    if (iVar2 == 0) {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_98 = 0x31;
        FUN_18057a4b0(uVar3,2,&UNK_1807ea918,&UNK_1807ea940);
      }
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        puStack_90 = (undefined8 *)CONCAT44(puStack_90._4_4_,iVar2);
        uStack_98 = 0x2d;
        FUN_18057a4b0(uVar3,4,&UNK_1807ea870,&UNK_1807ea940);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_90 = (undefined8 *)CONCAT44(puStack_90._4_4_,iVar2);
      uStack_98 = 0x26;
      FUN_18057a4b0(uVar3,4,&UNK_1807ea8c0,&UNK_1807ea940);
    }
  }
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
  }
  uStack_68 = 0;
  uStack_78 = 0;
  uStack_60 = 0xf;
  if (7 < uStack_40) {
    __3_YAXPEAX_Z(CONCAT62(uStack_56,uStack_58));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_b8);
  return;
}

