
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062c120(undefined8 param_1,longlong param_2,undefined8 param_3,longlong *param_4,
                  longlong param_5,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  char *pcVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined4 uStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  undefined1 auStack_80 [8];
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_18057a310();
    uStack_a8 = 0x182b;
    FUN_18057a4b0(uVar4,2,&UNK_1807e22c0,&UNK_1807e22f0);
  }
  lVar11 = 0;
  puStack_98 = (undefined8 *)0x0;
  puStack_90 = (undefined8 *)0x0;
  uStack_88 = 0;
  pcVar6 = (char *)(*(longlong *)(*param_4 + 0x10) + 1 + param_2);
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  lVar9 = -1;
  lVar10 = lVar11;
  if (*pcVar6 != '\0') {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (pcVar6[lVar10] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar6,lVar10);
  FUN_18058cf50(&uStack_68,&UNK_1807d5258,&puStack_98);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar8 = puStack_90;
  puVar7 = puStack_98;
  if ((ulonglong)((longlong)puStack_90 - (longlong)puStack_98 >> 5) < 2) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_a8 = 0x1834;
      FUN_18057a4b0(uVar4,4,&UNK_1807e1c98,&UNK_1807e22f0);
    }
    lVar11 = 0xe0000109;
    puVar5 = puVar7;
    if (puVar7 != (undefined8 *)0x0) {
      for (; puVar5 != puVar8; puVar5 = puVar5 + 4) {
        if (0xf < (ulonglong)puVar5[3]) {
          __3_YAXPEAX_Z(*puVar5);
        }
        puVar5[3] = 0xf;
        puVar5[2] = 0;
        *(undefined1 *)puVar5 = 0;
      }
      __3_YAXPEAX_Z(puVar7);
    }
    _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,0xe0000109);
  }
  else {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar5 = (undefined8 *)FUN_1805a80c0(0x180879460,auStack_80);
    (**(code **)(*(longlong *)*puVar5 + 0x58))((longlong *)*puVar5,puVar7,puVar7 + 4);
    if (plStack_78 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_78 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      puVar7 = puStack_98;
      puVar8 = puStack_90;
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_78)(plStack_78);
        LOCK();
        piVar2 = (int *)((longlong)plStack_78 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        puVar7 = puStack_98;
        puVar8 = puStack_90;
        if (*piVar2 == 0) {
          (**(code **)(*plStack_78 + 8))(plStack_78);
          puVar7 = puStack_98;
          puVar8 = puStack_90;
        }
      }
    }
    puVar5 = puVar7;
    if (puVar7 != (undefined8 *)0x0) {
      for (; puVar5 != puVar8; puVar5 = puVar5 + 4) {
        if (0xf < (ulonglong)puVar5[3]) {
          __3_YAXPEAX_Z(*puVar5);
        }
        puVar5[3] = 0xf;
        puVar5[2] = 0;
        *(undefined1 *)puVar5 = 0;
      }
      __3_YAXPEAX_Z(puVar7);
    }
    _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
  }
  do {
    lVar9 = lVar9 + 1;
  } while (*(char *)(param_5 + lVar9) != '\0');
  *param_7 = lVar9;
  cVar3 = FUN_18057a5b0(1);
  if (cVar3 != '\0') {
    uVar4 = FUN_18057a310();
    uStack_a0 = (undefined4)lVar11;
    uStack_a8 = 0x183b;
    FUN_18057a4b0(uVar4,1,&UNK_1807e2288,&UNK_1807e22f0);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

