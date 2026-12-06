
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069bda0(undefined8 param_1,longlong *param_2,undefined8 *param_3)

{
  char cVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  undefined4 uVar4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  int iVar10;
  undefined1 auStack_c8 [32];
  undefined1 uStack_a8;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  undefined8 *puStack_88;
  undefined8 uStack_80;
  undefined1 auStack_78 [16];
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  puStack_98 = (undefined8 *)0x0;
  uStack_90 = 0;
  puStack_98 = (undefined8 *)FUN_180596d80(&puStack_98);
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  FUN_180577de0(&uStack_68,&UNK_1807c90ad,0);
  plVar9 = *(longlong **)*param_2;
  if (plVar9 != (longlong *)*param_2) {
    do {
      puVar7 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar7 = (undefined8 *)*param_3;
      }
      lVar5 = FUN_1805820d0(plVar9 + 2,puVar7,0,param_3[2]);
      if ((lVar5 == 0) && ((ulonglong)param_3[2] < (ulonglong)plVar9[4])) {
        puVar6 = (undefined1 *)FUN_1805815f0(plVar9 + 2,auStack_48,param_3[2],0xffffffffffffffff);
        if (&uStack_68 != puVar6) {
          if (0xf < uStack_50) {
            __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
          }
          uStack_50 = 0xf;
          uStack_58 = 0;
          uStack_68 = 0;
          FUN_180581c90(&uStack_68,puVar6);
        }
        if (0xf < uStack_30) {
          __3_YAXPEAX_Z(auStack_48[0]);
        }
        uVar4 = FUN_18069ba80();
        puStack_88 = (undefined8 *)CONCAT44(puStack_88._4_4_,uVar4);
        uStack_a8 = uRam000000018087934f;
        FUN_1805b34b0(&puStack_98,auStack_78,0,&puStack_88);
      }
      plVar9 = (longlong *)*plVar9;
    } while (plVar9 != (longlong *)*param_2);
  }
  iVar10 = 1;
  puVar7 = (undefined8 *)puStack_98[1];
  puStack_88 = puStack_98;
  if (*(char *)((longlong)puStack_98[1] + 0x19) == '\0') {
    do {
      if (*(int *)((longlong)puVar7 + 0x1c) < 1) {
        puVar8 = (undefined8 *)puVar7[2];
      }
      else {
        puVar8 = (undefined8 *)*puVar7;
        puStack_88 = puVar7;
      }
      puVar7 = puVar8;
    } while (*(char *)((longlong)puVar8 + 0x19) == '\0');
    if ((puStack_88 != puStack_98) &&
       (puVar7 = puStack_88, *(int *)((longlong)puStack_88 + 0x1c) < 2))
    goto joined_r0x00018069bf43;
  }
  puStack_88 = puStack_98;
  puVar7 = puStack_98;
joined_r0x00018069bf43:
  while ((puVar7 != puStack_98 && (*(int *)((longlong)puVar7 + 0x1c) == iVar10))) {
    iVar10 = iVar10 + 1;
    if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
      puVar8 = (undefined8 *)puVar7[2];
      if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)*puVar8 + 0x19);
        puVar7 = puVar8;
        puVar8 = (undefined8 *)*puVar8;
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)*puVar8 + 0x19);
          puVar7 = puVar8;
          puVar8 = (undefined8 *)*puVar8;
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar7[1] + 0x19);
        puVar3 = (undefined8 *)puVar7[1];
        puVar8 = puVar7;
        while ((puVar7 = puVar3, cVar1 == '\0' && (puVar8 == (undefined8 *)puVar7[2]))) {
          cVar1 = *(char *)((longlong)puVar7[1] + 0x19);
          puVar3 = (undefined8 *)puVar7[1];
          puVar8 = puVar7;
        }
      }
    }
  }
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  cVar1 = *(char *)((longlong)puStack_98[1] + 0x19);
  plVar9 = (longlong *)puStack_98[1];
  while (cVar1 == '\0') {
    FUN_180596c60(&puStack_98,plVar9[2]);
    plVar2 = (longlong *)*plVar9;
    __3_YAXPEAX_Z(plVar9);
    plVar9 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  puStack_98[1] = puStack_98;
  *puStack_98 = puStack_98;
  puStack_98[2] = puStack_98;
  uStack_90 = 0;
  __3_YAXPEAX_Z(puStack_98);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_c8);
  return;
}

