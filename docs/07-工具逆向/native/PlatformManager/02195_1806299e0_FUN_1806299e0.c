
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806299e0(undefined8 param_1,longlong param_2,int param_3,undefined8 param_4,
                  longlong param_5,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined1 auStack_c8 [32];
  undefined8 uStack_a8;
  int iStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  longlong *plStack_80;
  undefined1 auStack_78 [8];
  longlong *plStack_70;
  undefined8 uStack_68;
  char cStack_60;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined8 uStack_4f;
  undefined4 uStack_47;
  undefined2 uStack_43;
  undefined1 uStack_41;
  ulonglong uStack_40;
  longlong lVar8;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  plStack_80 = param_7;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_a8 = CONCAT44(uStack_a8._4_4_,0x1685);
    FUN_18057a4b0(uVar6,2,&UNK_1807e1908,&UNK_1807e1930);
  }
  cStack_60 = '\0';
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_47 = 0;
  uStack_43 = 0;
  uStack_41 = 0;
  _snprintf(&cStack_60,0x1f,&UNK_1807d000c,0x441);
  puStack_98 = (undefined8 *)0x0;
  puStack_90 = (undefined8 *)0x0;
  uStack_88 = 0;
  lVar11 = -1;
  lVar8 = -1;
  do {
    lVar7 = lVar8 + 1;
    pcVar3 = (char *)((longlong)&uStack_5f + lVar8);
    lVar8 = lVar7;
  } while (*pcVar3 != '\0');
  iVar5 = FUN_18058ce70(lVar7 + param_2,param_3 - (int)lVar7,&UNK_1807d5258,&puStack_98);
  puVar10 = puStack_90;
  puVar12 = puStack_98;
  if (iVar5 == 0) {
    if (2 < (ulonglong)((longlong)puStack_90 - (longlong)puStack_98 >> 5)) {
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar9 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_78);
      uStack_a8 = 0;
      (**(code **)(*(longlong *)*puVar9 + 0x70))
                ((longlong *)*puVar9,puVar12,puVar12 + 4,puVar12 + 8);
      if (plStack_70 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_70 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar10 = puStack_90;
        puVar12 = puStack_98;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_70)(plStack_70);
          LOCK();
          piVar2 = (int *)((longlong)plStack_70 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar10 = puStack_90;
          puVar12 = puStack_98;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_70 + 8))(plStack_70);
            puVar10 = puStack_90;
            puVar12 = puStack_98;
          }
        }
      }
      _snprintf(&cStack_60,0x1f,&UNK_1807c90b0,0x7e7);
      lVar8 = -1;
      do {
        lVar7 = lVar8 + 1;
        pcVar3 = (char *)((longlong)&uStack_5f + lVar8);
        lVar8 = lVar7;
      } while (*pcVar3 != '\0');
      FUN_1806203a0(param_1,&cStack_60,lVar7,1);
      puVar9 = puVar12;
      if (puVar12 != (undefined8 *)0x0) {
        for (; puVar9 != puVar10; puVar9 = puVar9 + 4) {
          if (0xf < (ulonglong)puVar9[3]) {
            __3_YAXPEAX_Z(*puVar9);
          }
          puVar9[3] = 0xf;
          puVar9[2] = 0;
          *(undefined1 *)puVar9 = 0;
        }
        __3_YAXPEAX_Z(puVar12);
      }
      _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
      goto code_r0x000180629d34;
    }
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_a8 = CONCAT44(uStack_a8._4_4_,0x1696);
      FUN_18057a4b0(uVar6,4,&UNK_1807e19f0,&UNK_1807e1930);
    }
    iVar5 = -0x1ffffef7;
    puVar9 = puVar12;
    if (puVar12 != (undefined8 *)0x0) {
      for (; puVar9 != puVar10; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      goto code_r0x000180629bf4;
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_a8 = CONCAT44(uStack_a8._4_4_,0x1690);
      FUN_18057a4b0(uVar6,4,&UNK_1807e1a20,&UNK_1807e1930);
    }
    puVar9 = puStack_90;
    puVar12 = puStack_98;
    puVar10 = puStack_98;
    if (puStack_98 != (undefined8 *)0x0) {
      for (; puVar10 != puVar9; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
code_r0x000180629bf4:
      __3_YAXPEAX_Z(puVar12);
    }
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar5);
code_r0x000180629d34:
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_5 + lVar11) != '\0');
  *plStack_80 = lVar11;
  cVar4 = FUN_18057a5b0(1);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_a8 = CONCAT44(uStack_a8._4_4_,0x16a0);
    iStack_a0 = iVar5;
    FUN_18057a4b0(uVar6,1,&UNK_1807e19c0,&UNK_1807e1930);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_c8);
  return;
}

