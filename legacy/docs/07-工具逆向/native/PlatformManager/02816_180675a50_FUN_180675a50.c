
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180675a50(undefined8 param_1,undefined *param_2,undefined4 *param_3,undefined4 *param_4,
                  undefined8 param_5)

{
  char cVar1;
  undefined8 uVar2;
  int *piVar3;
  longlong lVar4;
  ulonglong uVar5;
  undefined4 *puVar6;
  char *pcVar7;
  longlong lVar8;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined *puStack_130;
  undefined *puStack_128;
  undefined *puStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined4 uStack_e8;
  undefined8 uStack_e0;
  undefined4 uStack_d8;
  undefined8 uStack_c8;
  undefined4 *puStack_c0;
  undefined1 auStack_b8 [16];
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  undefined4 uStack_a0;
  undefined4 uStack_9c;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined4 *puStack_70;
  int iStack_58;
  int iStack_54;
  int iStack_50;
  int iStack_4c;
  ulonglong uStack_48;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  if (param_2 == (undefined *)0x0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      puStack_130 = &UNK_1807e7e18;
      uStack_138 = 0x583;
      FUN_18057a4b0(uVar2,4,&UNK_1807cc748,&UNK_1807e7ee8);
    }
    goto code_r0x000180675d8b;
  }
  FUN_1805fb460(&uStack_a8);
  uStack_118 = uStack_88;
  lVar8 = 0;
  uStack_110 = 0;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 0;
  uStack_f0 = 0x100;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 2;
  puStack_c0 = &uStack_a8;
  puStack_128 = param_2;
  puStack_120 = param_2;
  piVar3 = (int *)FUN_180600f10(&uStack_118,auStack_b8,&puStack_128,&uStack_a8);
  iStack_58 = *piVar3;
  iStack_54 = piVar3[1];
  iStack_50 = piVar3[2];
  iStack_4c = piVar3[3];
  puVar6 = puStack_70;
  if ((iStack_58 == 0) && (puVar6 = puStack_70 + -4, &uStack_a8 != puVar6)) {
    uStack_a8 = *puVar6;
    uStack_a4 = puStack_70[-3];
    uStack_a0 = puStack_70[-2];
    uStack_9c = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar6;
  FUN_1805fbf70(&uStack_a8);
  free(uStack_108);
  __3_YAXPEAX_Z(uStack_110);
  if (iStack_58 == 0) {
    uVar2 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
    lVar4 = FUN_1805fb9b0(uVar2,&UNK_1807e70f8);
    if (((*(byte *)(lVar4 + 0xe) >> 5 & 1) != 0) &&
       (lVar4 = FUN_1805fb9b0(uVar2,&UNK_1807e71c4), (*(byte *)(lVar4 + 0xe) >> 5 & 1) != 0)) {
      uVar5 = FUN_1805fb9b0(uVar2,&UNK_1807e7f14);
      if ((*(ushort *)(uVar5 + 0xe) & 0x1000) == 0) {
        uVar5 = *(ulonglong *)(uVar5 + 8) & 0xffffffffffff;
      }
      if (uVar5 != 0) {
        puVar6 = (undefined4 *)FUN_1805fb9b0(uVar2,&UNK_1807e70f8);
        *param_3 = *puVar6;
        puVar6 = (undefined4 *)FUN_1805fb9b0(uVar2,&UNK_1807e71c4);
        *param_4 = *puVar6;
        pcVar7 = (char *)FUN_1805fb9b0(uVar2,&UNK_1807e7f14);
        if ((*(ushort *)(pcVar7 + 0xe) & 0x1000) == 0) {
          pcVar7 = (char *)(*(ulonglong *)(pcVar7 + 8) & 0xffffffffffff);
        }
        if (*pcVar7 != '\0') {
          lVar8 = -1;
          do {
            lVar8 = lVar8 + 1;
          } while (pcVar7[lVar8] != '\0');
        }
        FUN_180577de0(param_5,pcVar7,lVar8);
        goto code_r0x000180675d1a;
      }
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_138 = 0x591;
      puStack_130 = param_2;
      FUN_18057a4b0(uVar2,4,&UNK_1807e7f20,&UNK_1807e7ee8);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_138 = 0x588;
      FUN_18057a4b0(uVar2,4,&UNK_1807e7538,&UNK_1807e7ee8);
    }
  }
code_r0x000180675d1a:
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x000180675d50:
      lVar8 = *plStack_90;
      if ((lVar8 != 0) && (lVar8 == plStack_90[2])) {
        *(undefined8 *)(lVar8 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_90 == plStack_90[2]) goto code_r0x000180675d50;
        lVar8 = *(longlong *)(*plStack_90 + 0x10);
        free(*plStack_90);
        *plStack_90 = lVar8;
      } while (lVar8 != 0);
    }
    __3_YAXPEAX_Z(plStack_90[4]);
    __3_YAXPEAX_Z(plStack_90);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x000180675d8b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_158);
  return;
}

