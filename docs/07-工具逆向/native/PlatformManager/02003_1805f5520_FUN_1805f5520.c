
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f5520(undefined8 param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined1 auStack_1a8 [32];
  undefined8 uStack_188;
  int *piStack_180;
  int iStack_178;
  longlong lStack_168;
  undefined8 uStack_160;
  int aiStack_158 [2];
  undefined8 uStack_150;
  int aiStack_148 [66];
  int iStack_40;
  ulonglong uStack_18;
  
  uStack_150 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  if ((uRam00000001809767c4 & 1) == 0) {
    uRam00000001809767c4 = uRam00000001809767c4 | 1;
    FUN_1806a07f0();
    FUN_180745c88(&UNK_18075f4b0);
  }
  piStack_180 = aiStack_148;
  uStack_188 = 0;
  iVar4 = (**(code **)(lRam00000001809767d0 + 0x18))(0x1809767d0,1,2);
  if (iVar4 == 0) {
    if ((aiStack_148[0] != 0) && (cVar3 = FUN_18057a5b0(4), cVar3 != '\0')) {
      uVar5 = FUN_18057a310();
      piStack_180 = (int *)CONCAT44(piStack_180._4_4_,aiStack_148[0]);
      uStack_188 = CONCAT44(uStack_188._4_4_,0x1cd);
      FUN_18057a4b0(uVar5,4,&UNK_1807eb260,&UNK_1807eb218);
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      piStack_180 = (int *)CONCAT44(piStack_180._4_4_,iVar4);
      uStack_188 = CONCAT44(uStack_188._4_4_,0x1c6);
      FUN_18057a4b0(uVar5,4,&UNK_1807eb1e8,&UNK_1807eb218);
    }
    aiStack_148[0] = -0x1ffff900;
  }
  if (iStack_40 < 10000) {
    lStack_168 = 0;
    uStack_160 = 0;
    lStack_168 = FUN_180596d80(&lStack_168);
    iVar4 = FUN_1805f52f0(param_1,aiStack_158,&lStack_168);
    if (iVar4 == 0) {
      if ((iStack_40 < aiStack_158[0]) && (cVar3 = FUN_18057a5b0(4), cVar3 != '\0')) {
        uVar5 = FUN_18057a310();
        iStack_178 = iStack_40;
        piStack_180 = (int *)CONCAT44(piStack_180._4_4_,aiStack_158[0]);
        uStack_188 = CONCAT44(uStack_188._4_4_,0x245a);
        FUN_18057a4b0(uVar5,4,&UNK_1807dbad8,&UNK_1807dbb10);
      }
    }
    else {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_188 = CONCAT44(uStack_188._4_4_,0x2454);
        FUN_18057a4b0(uVar5,4,&UNK_1807cc0d0,&UNK_1807dbb10);
      }
    }
    cVar3 = *(char *)((longlong)*(longlong **)(lStack_168 + 8) + 0x19);
    plVar2 = *(longlong **)(lStack_168 + 8);
    while (cVar3 == '\0') {
      FUN_180596c60(&lStack_168,plVar2[2]);
      plVar1 = (longlong *)*plVar2;
      __3_YAXPEAX_Z(plVar2);
      plVar2 = plVar1;
      cVar3 = *(char *)((longlong)plVar1 + 0x19);
    }
    *(longlong *)(lStack_168 + 8) = lStack_168;
    *(longlong *)lStack_168 = lStack_168;
    *(longlong *)(lStack_168 + 0x10) = lStack_168;
    uStack_160 = 0;
    __3_YAXPEAX_Z(lStack_168);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_1a8);
  return;
}

