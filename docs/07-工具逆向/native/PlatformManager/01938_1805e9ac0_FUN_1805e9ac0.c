
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e9ac0(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined *puStack_a0;
  int aiStack_98 [2];
  longlong *plStack_90;
  longlong *plStack_88;
  longlong *plStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  uStack_78 = 0;
  plStack_80 = (longlong *)FUN_180596c10(param_1,0,0);
  aiStack_98[0] = 0;
  if ((param_2 == 0) || (iVar5 = FUN_18067ed40(param_2,aiStack_98,&plStack_80), iVar5 != 0)) {
    plVar9 = plStack_80;
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_a0 = &UNK_1807d8d20;
      uStack_a8 = 0x1a8f;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807d9c38);
    }
  }
  else {
    plVar8 = (longlong *)*plStack_80;
    plVar9 = plStack_80;
    if (plVar8 != plStack_80) {
      do {
        FUN_1805d6520(param_1,&plStack_90,(int)plVar8[2]);
        plVar3 = plStack_90;
        if (plStack_90 == (longlong *)0x0) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar6 = FUN_18057a310();
            puStack_a0 = (undefined *)CONCAT44(puStack_a0._4_4_,(int)plVar8[2]);
            uStack_a8 = 0x1a97;
            FUN_18057a4b0(uVar6,4,&UNK_1807cd220,&UNK_1807d9c38);
          }
        }
        else {
          plVar7 = (longlong *)(**(code **)(*plStack_90 + 0x100))(plStack_90,auStack_68);
          plVar1 = plVar8 + 3;
          if (plVar1 != plVar7) {
            if (0xf < (ulonglong)plVar8[6]) {
              __3_YAXPEAX_Z(*plVar1);
            }
            plVar8[6] = 0xf;
            plVar8[5] = 0;
            *(undefined1 *)plVar1 = 0;
            FUN_180581c90(plVar1,plVar7);
          }
          if (0xf < uStack_50) {
            __3_YAXPEAX_Z(auStack_68[0]);
          }
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar6 = FUN_18057a310();
            puStack_a0 = (undefined *)CONCAT44(puStack_a0._4_4_,(int)plVar3[10]);
            uStack_a8 = 0x464;
            FUN_18057a4b0(uVar6,4,&UNK_1807e5588,&UNK_1807e5560);
          }
          *(undefined1 *)(plVar3 + 0x42) = 0;
          if ((uRam0000000180879578 & 1) == 0) {
            uRam0000000180879578 = uRam0000000180879578 | 1;
            FUN_1805a6e80();
            FUN_180745c88(&UNK_18075e9f0);
          }
          (**(code **)(lRam0000000180879460 + 0x38))(0x180879460,plVar8 + 2);
        }
        plVar3 = plStack_88;
        if (plStack_88 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_88 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          plVar9 = plStack_80;
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_88)(plStack_88);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar9 = plStack_80;
            if (*piVar2 == 0) {
              (**(code **)(*plStack_88 + 8))();
              plVar9 = plStack_80;
            }
          }
        }
        plVar8 = (longlong *)*plVar8;
      } while (plVar8 != plVar9);
    }
    iVar5 = aiStack_98[0];
    if (aiStack_98[0] == 0) {
      cVar4 = FUN_18057a5b0(2);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_a8 = 0x1aa2;
        FUN_18057a4b0(uVar6,2,&UNK_1807d9d50,&UNK_1807d9c38);
      }
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_a0 = (undefined *)CONCAT44(puStack_a0._4_4_,iVar5);
        uStack_a8 = 0x1aa6;
        FUN_18057a4b0(uVar6,4,&UNK_1807d9d18,&UNK_1807d9c38);
      }
    }
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    (**(code **)(lRam0000000180879460 + 0x18))(0x180879460,iVar5);
  }
  plVar8 = (longlong *)*plVar9;
  *plVar9 = (longlong)plVar9;
  plVar9[1] = (longlong)plVar9;
  while (plVar8 != plVar9) {
    plVar3 = (longlong *)*plVar8;
    if (0xf < (ulonglong)plVar8[6]) {
      __3_YAXPEAX_Z(plVar8[3]);
    }
    plVar8[6] = 0xf;
    plVar8[5] = 0;
    *(undefined1 *)(plVar8 + 3) = 0;
    __3_YAXPEAX_Z(plVar8);
    plVar8 = plVar3;
  }
  __3_YAXPEAX_Z(plVar9);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

