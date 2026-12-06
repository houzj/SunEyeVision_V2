
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180595210(undefined8 param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined1 auStack_1b8 [32];
  undefined8 uStack_198;
  int *piStack_190;
  longlong lStack_188;
  longlong *plStack_178;
  undefined8 uStack_170;
  int aiStack_168 [2];
  undefined8 uStack_160;
  int aiStack_158 [66];
  int iStack_50;
  ulonglong uStack_28;
  
  uStack_160 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  if ((uRam00000001809767c4 & 1) == 0) {
    uRam00000001809767c4 = uRam00000001809767c4 | 1;
    FUN_1806a07f0();
    FUN_180745c88(&UNK_18075f4b0);
  }
  piStack_190 = aiStack_158;
  uStack_198 = 0;
  iVar7 = (**(code **)(lRam00000001809767d0 + 0x18))(0x1809767d0,1,2);
  if (iVar7 == 0) {
    if ((aiStack_158[0] != 0) && (cVar6 = FUN_18057a5b0(4), cVar6 != '\0')) {
      uVar8 = FUN_18057a310();
      piStack_190 = (int *)CONCAT44(piStack_190._4_4_,aiStack_158[0]);
      uStack_198 = CONCAT44(uStack_198._4_4_,0x1cd);
      FUN_18057a4b0(uVar8,4,&UNK_1807eb260,&UNK_1807eb218);
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      piStack_190 = (int *)CONCAT44(piStack_190._4_4_,iVar7);
      uStack_198 = CONCAT44(uStack_198._4_4_,0x1c6);
      FUN_18057a4b0(uVar8,4,&UNK_1807eb1e8,&UNK_1807eb218);
    }
    aiStack_158[0] = -0x1ffff900;
  }
  if (iStack_50 < 10000) {
    plStack_178 = (longlong *)0x0;
    uStack_170 = 0;
    plStack_178 = (longlong *)FUN_180596d80(&plStack_178);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar7 = FUN_1805f52f0(0x180879580,aiStack_168,&plStack_178);
    plVar4 = plStack_178;
    if (iVar7 == 0) {
      if (iStack_50 < aiStack_168[0]) {
        plVar3 = (longlong *)*plStack_178;
        while (plVar3 != plVar4) {
          puVar1 = (undefined8 *)*param_2;
          for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
            if (*(int *)((longlong)plVar3 + 0x1c) == *(int *)((longlong)puVar2 + 0x24)) {
              if ((uRam0000000180879578 & 1) == 0) {
                uRam0000000180879578 = uRam0000000180879578 | 1;
                FUN_1805a6e80();
                FUN_180745c88(&UNK_18075e9f0);
              }
              plVar9 = puVar2 + 9;
              (**(code **)(lRam0000000180879460 + 0x30))
                        (0x180879460,*(undefined4 *)((longlong)plVar3 + 0x1c),0xe0000718,plVar9);
              cVar6 = FUN_18057a5b0(3);
              if (cVar6 != '\0') {
                if (0xf < (ulonglong)puVar2[0xc]) {
                  plVar9 = (longlong *)*plVar9;
                }
                uVar8 = FUN_18057a310();
                piStack_190 = (int *)CONCAT44(piStack_190._4_4_,
                                              *(undefined4 *)((longlong)plVar3 + 0x1c));
                uStack_198 = CONCAT44(uStack_198._4_4_,0x1b4);
                lStack_188 = (longlong)plVar9;
                FUN_18057a4b0(uVar8,3,&UNK_1807cc0a0,&UNK_1807cc058);
              }
            }
          }
          if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
            plVar9 = (longlong *)plVar3[2];
            if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
              cVar6 = *(char *)(*plVar9 + 0x19);
              plVar3 = plVar9;
              plVar9 = (longlong *)*plVar9;
              while (cVar6 == '\0') {
                cVar6 = *(char *)(*plVar9 + 0x19);
                plVar3 = plVar9;
                plVar9 = (longlong *)*plVar9;
              }
            }
            else {
              cVar6 = *(char *)(plVar3[1] + 0x19);
              plVar5 = (longlong *)plVar3[1];
              plVar9 = plVar3;
              while ((plVar3 = plVar5, cVar6 == '\0' && (plVar9 == (longlong *)plVar3[2]))) {
                cVar6 = *(char *)(plVar3[1] + 0x19);
                plVar5 = (longlong *)plVar3[1];
                plVar9 = plVar3;
              }
            }
          }
        }
      }
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_198 = CONCAT44(uStack_198._4_4_,0x1a2);
        FUN_18057a4b0(uVar8,4,&UNK_1807cc0d0,&UNK_1807cc058);
      }
    }
    cVar6 = *(char *)(plStack_178[1] + 0x19);
    plVar4 = (longlong *)plStack_178[1];
    while (cVar6 == '\0') {
      FUN_180596c60(&plStack_178,plVar4[2]);
      plVar3 = (longlong *)*plVar4;
      __3_YAXPEAX_Z(plVar4);
      plVar4 = plVar3;
      cVar6 = *(char *)((longlong)plVar3 + 0x19);
    }
    plStack_178[1] = (longlong)plStack_178;
    *plStack_178 = (longlong)plStack_178;
    plStack_178[2] = (longlong)plStack_178;
    uStack_170 = 0;
    __3_YAXPEAX_Z(plStack_178);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_1b8);
  return;
}

