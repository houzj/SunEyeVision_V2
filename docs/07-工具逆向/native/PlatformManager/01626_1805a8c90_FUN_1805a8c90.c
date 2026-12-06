
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a8c90(longlong param_1,int param_2,undefined4 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  longlong lVar9;
  undefined *puVar10;
  longlong lVar11;
  undefined1 auStack_128 [32];
  longlong *plStack_108;
  undefined8 uStack_100;
  undefined8 *puStack_f8;
  undefined8 uStack_f0;
  longlong lStack_e8;
  undefined8 uStack_e0;
  undefined1 uStack_d8;
  undefined7 uStack_d7;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  char acStack_b8 [128];
  ulonglong uStack_38;
  
  uStack_e0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  uStack_f0 = 0;
  puVar6 = (undefined8 *)FUN_180596c10(param_1,0,0);
  puStack_f8 = puVar6;
  if (param_2 == 1) {
    if (*(longlong *)(param_1 + 0xb8) == 0) goto code_r0x0001805a8f66;
    lVar9 = param_1 + 0x88;
    lStack_e8 = lVar9;
    if (lVar9 != 0) {
      EnterCriticalSection(lVar9);
    }
    if (&puStack_f8 != (undefined8 **)(param_1 + 0xb0)) {
      puVar6 = *(undefined8 **)(param_1 + 0xb0);
      FUN_1805a9af0(&puStack_f8,*puVar6,puVar6);
      puVar6 = puStack_f8;
    }
  }
  else {
    if ((param_2 != 2) || (*(longlong *)(param_1 + 0xf0) == 0)) goto code_r0x0001805a8f66;
    lVar9 = param_1 + 0xc0;
    lStack_e8 = lVar9;
    if (lVar9 != 0) {
      EnterCriticalSection(lVar9);
    }
    if (&puStack_f8 != (undefined8 **)(param_1 + 0xe8)) {
      puVar6 = *(undefined8 **)(param_1 + 0xe8);
      FUN_1805a9af0(&puStack_f8,*puVar6,puVar6);
      puVar6 = puStack_f8;
    }
  }
  if (lVar9 != 0) {
    LeaveCriticalSection(lVar9);
  }
  acStack_b8[0] = '\0';
  func_0x000180746610(acStack_b8 + 1,0,0x7f);
  uStack_c0 = 0xf;
  uStack_c8 = 0;
  uStack_d8 = 0;
  FUN_180577de0(&uStack_d8,&UNK_1807c90ad,0);
  plStack_108 = (longlong *)CONCAT44(plStack_108._4_4_,param_3);
  _snprintf(acStack_b8,0x7f,&UNK_1807ce4e4,0x7ec);
  lVar9 = 0;
  if (acStack_b8[0] != '\0') {
    lVar11 = -1;
    do {
      lVar3 = lVar11 + 1;
      lVar9 = lVar11 + 1;
      lVar11 = lVar11 + 1;
    } while (acStack_b8[lVar3] != '\0');
  }
  FUN_180581e20(&uStack_d8,acStack_b8,lVar9);
  uVar7 = uStack_c8;
  for (puVar1 = (undefined8 *)*puVar6; uStack_c8 = uVar7, puVar1 != puVar6;
      puVar1 = (undefined8 *)*puVar1) {
    plStack_108 = puVar1 + 3;
    if (puVar1 == (undefined8 *)*puVar6) {
      if (0xf < (ulonglong)puVar1[6]) {
        plStack_108 = (longlong *)*plStack_108;
      }
      puVar10 = &UNK_1807ce498;
    }
    else {
      if (0xf < (ulonglong)puVar1[6]) {
        plStack_108 = (longlong *)*plStack_108;
      }
      puVar10 = &UNK_1807ce4a8;
    }
    uVar4 = (ulonglong)uStack_100 >> 0x20;
    uStack_100 = (undefined1 *)CONCAT44((int)uVar4,*(undefined4 *)((longlong)puVar1 + 0x14));
    _snprintf(acStack_b8,0x7f,puVar10,*(undefined4 *)(puVar1 + 2));
    lVar9 = 0;
    if (acStack_b8[0] != '\0') {
      lVar11 = -1;
      do {
        lVar3 = lVar11 + 1;
        lVar9 = lVar11 + 1;
        lVar11 = lVar11 + 1;
      } while (acStack_b8[lVar3] != '\0');
    }
    FUN_180581e20(&uStack_d8,acStack_b8,lVar9);
    uVar7 = uStack_c8;
  }
  puVar8 = &uStack_d8;
  if (0xf < uStack_c0) {
    puVar8 = (undefined1 *)CONCAT71(uStack_d7,uStack_d8);
  }
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  FUN_1806203a0(0x1808f6af0,puVar8,uVar7,1);
  cVar5 = FUN_18057a5b0(1);
  if (cVar5 != '\0') {
    puVar8 = &uStack_d8;
    if (0xf < uStack_c0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_d7,uStack_d8);
    }
    uVar7 = FUN_18057a310();
    plStack_108 = (longlong *)CONCAT44(plStack_108._4_4_,0x242);
    uStack_100 = puVar8;
    FUN_18057a4b0(uVar7,1,&UNK_1807ce558,&UNK_1807ce530);
  }
  if (0xf < uStack_c0) {
    __3_YAXPEAX_Z(CONCAT71(uStack_d7,uStack_d8));
  }
  uStack_c0 = 0xf;
  uStack_c8 = 0;
  uStack_d8 = 0;
code_r0x0001805a8f66:
  puVar1 = (undefined8 *)*puVar6;
  *puVar6 = puVar6;
  puVar6[1] = puVar6;
  while (puVar1 != puVar6) {
    puVar2 = (undefined8 *)*puVar1;
    if (0xf < (ulonglong)puVar1[6]) {
      __3_YAXPEAX_Z(puVar1[3]);
    }
    puVar1[6] = 0xf;
    puVar1[5] = 0;
    *(undefined1 *)(puVar1 + 3) = 0;
    __3_YAXPEAX_Z(puVar1);
    puVar1 = puVar2;
  }
  __3_YAXPEAX_Z(puVar6);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_128);
  return;
}

