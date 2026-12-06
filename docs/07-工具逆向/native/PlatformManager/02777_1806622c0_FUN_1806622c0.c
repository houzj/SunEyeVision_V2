
/* WARNING: Removing unreachable block (ram,0x0001806625f2) */
/* WARNING: Removing unreachable block (ram,0x000180662635) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806622c0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined4 *param_4,
                  undefined4 *param_5)

{
  char cVar1;
  longlong *plVar2;
  int *piVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined4 *puVar8;
  int iVar9;
  int *piVar10;
  ulonglong uVar11;
  ushort uVar12;
  undefined1 auStack_168 [32];
  undefined4 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined4 uStack_108;
  undefined8 uStack_100;
  undefined4 uStack_f8;
  undefined8 uStack_e8;
  undefined1 auStack_e0 [16];
  ulonglong *puStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  ulonglong uStack_a8;
  ulonglong uStack_a0;
  longlong *plStack_98;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  longlong lStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  int iStack_58;
  int iStack_54;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  plVar6 = (longlong *)0x0;
  uStack_a8 = 0;
  uStack_a0 = 0;
  plStack_98 = (longlong *)0x0;
  plStack_90 = (longlong *)0x0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  lStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0x400;
  iStack_58 = 0;
  uStack_50 = 0;
  plVar2 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar2 != (longlong *)0x0) {
    *plVar2 = 0;
    plVar2[1] = 0x10000;
    plVar2[2] = 0;
    plVar2[3] = 0;
    plVar2[4] = 0;
    plVar6 = plVar2;
  }
  uStack_138 = uStack_88;
  uStack_130 = 0;
  uStack_128 = 0;
  uStack_120 = 0;
  uStack_118 = 0;
  uStack_110 = 0x100;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 2;
  puStack_d0 = &uStack_a8;
  uStack_c0 = param_2;
  uStack_b8 = param_2;
  plStack_98 = plVar6;
  plStack_90 = plVar6;
  piVar3 = (int *)FUN_180600f10(&uStack_138,auStack_e0,&uStack_c0,&uStack_a8);
  iStack_58 = *piVar3;
  iStack_54 = piVar3[1];
  uStack_50 = *(undefined8 *)(piVar3 + 2);
  if ((iStack_58 == 0) && (&uStack_a8 != (ulonglong *)(lStack_70 + -0x10))) {
    uStack_a8 = *(ulonglong *)(lStack_70 + -0x10);
    uStack_a0 = *(ulonglong *)(lStack_70 + -8);
    *(undefined2 *)(lStack_70 + -2) = 0;
  }
  lStack_70 = uStack_78;
  free();
  uStack_78 = 0;
  lStack_70 = 0;
  uStack_68 = 0;
  free(uStack_128);
  __3_YAXPEAX_Z(uStack_130);
  if (iStack_58 == 0) {
    uVar11 = uStack_a8 & 0xffffffff;
    uVar5 = uStack_a0 & 0xffffffffffff;
    plVar6 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_d0,&UNK_1807d7690);
    if (*plVar6 == uVar11 * 0x20 + uVar5) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_148 = 0x29;
        FUN_18057a4b0(uVar4,4,&UNK_1807d7658,&UNK_1807e70a0);
      }
      plVar6 = plStack_90;
      if (plStack_90 != (longlong *)0x0) {
        if (*plStack_90 == 0) goto code_r0x000180662850;
        do {
          if (*plVar6 == plVar6[2]) goto code_r0x000180662850;
          lVar7 = *(longlong *)(*plVar6 + 0x10);
          free(*plVar6);
          *plVar6 = lVar7;
        } while (lVar7 != 0);
        goto code_r0x000180662862;
      }
    }
    else {
      uStack_c8 = 0x4050001807d7690;
      puStack_d0 = (ulonglong *)0x4;
      piVar3 = (int *)(uStack_a0 & 0xffffffffffff);
      uVar5 = uStack_a8 & 0xffffffff;
      if (piVar3 != piVar3 + uVar5 * 8) {
        do {
          uStack_c0 = 0;
          uStack_b8 = 0x1f6000000000000;
          cVar1 = FUN_1805fc0f0(piVar3,&uStack_c0);
          if (cVar1 == '\0') {
            uVar12 = *(ushort *)((longlong)piVar3 + 0xe) & 0x1000;
            if (uVar12 == 0) {
              iVar9 = *piVar3;
            }
            else {
              iVar9 = 0xd - *(char *)((longlong)piVar3 + 0xd);
            }
            if (iVar9 == 4) {
              piVar10 = piVar3;
              if (uVar12 == 0) {
                piVar10 = (int *)(*(ulonglong *)(piVar3 + 2) & 0xffffffffffff);
              }
              if ((piVar10 == (int *)&UNK_1807d7690) || (iVar9 = func_0x00018074660a(), iVar9 == 0))
              {
                uVar5 = uStack_a8 & 0xffffffff;
                break;
              }
            }
          }
          piVar3 = piVar3 + 8;
          uVar5 = uStack_a8 & 0xffffffff;
        } while (piVar3 != (int *)(uVar5 * 0x20 + (uStack_a0 & 0xffffffffffff)));
      }
      if (piVar3 == (int *)(uVar5 * 0x20 + (uStack_a0 & 0xffffffffffff))) {
        uRam00000001808793b8 = 0;
        uRam00000001808793c0 = 0;
        piVar3 = (int *)0x1808793b8;
      }
      else {
        piVar3 = piVar3 + 4;
      }
      lVar7 = FUN_1805fb9b0(piVar3,&UNK_1807d7650);
      if (((*(byte *)(lVar7 + 0xe) >> 5 & 1) != 0) &&
         (lVar7 = FUN_1805fb9b0(piVar3,&UNK_1807e7128), (*(byte *)(lVar7 + 0xe) >> 5 & 1) != 0)) {
        puVar8 = (undefined4 *)FUN_1805fb9b0(piVar3,&UNK_1807d7650);
        *param_4 = *puVar8;
        puVar8 = (undefined4 *)FUN_1805fb9b0(piVar3,&UNK_1807e7128);
        param_5[0x11] = *puVar8;
        *param_5 = *param_4;
        _snprintf(param_5 + 1,0x3f,&UNK_1807e7168);
        plVar6 = plStack_90;
        if (plStack_90 != (longlong *)0x0) {
          if (*plStack_90 == 0) {
code_r0x0001806627a0:
            lVar7 = *plVar6;
            if ((lVar7 != 0) && (lVar7 == plVar6[2])) {
              *(undefined8 *)(lVar7 + 8) = 0;
            }
          }
          else {
            do {
              if (*plVar6 == plVar6[2]) goto code_r0x0001806627a0;
              lVar7 = *(longlong *)(*plVar6 + 0x10);
              free(*plVar6);
              *plVar6 = lVar7;
            } while (lVar7 != 0);
          }
          __3_YAXPEAX_Z(plVar6[4]);
          __3_YAXPEAX_Z(plVar6);
        }
        free(uStack_78);
        __3_YAXPEAX_Z(uStack_80);
        goto code_r0x00018066288e;
      }
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_148 = 0x32;
        uStack_140 = param_2;
        FUN_18057a4b0(uVar4,4,&UNK_1807e7138,&UNK_1807e70a0);
      }
      plVar6 = plStack_90;
      if (plStack_90 != (longlong *)0x0) {
        if (*plStack_90 == 0) goto code_r0x000180662850;
        do {
          if (*plVar6 == plVar6[2]) goto code_r0x000180662850;
          lVar7 = *(longlong *)(*plVar6 + 0x10);
          free(*plVar6);
          *plVar6 = lVar7;
        } while (lVar7 != 0);
        goto code_r0x000180662862;
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_148 = 0x23;
      FUN_18057a4b0(uVar4,4,&UNK_1807e70c0,&UNK_1807e70a0);
    }
    plVar6 = plStack_90;
    if (plStack_90 != (longlong *)0x0) {
      if (*plStack_90 == 0) {
code_r0x000180662850:
        lVar7 = *plVar6;
        if ((lVar7 != 0) && (lVar7 == plVar6[2])) {
          *(undefined8 *)(lVar7 + 8) = 0;
        }
      }
      else {
        do {
          if (*plVar6 == plVar6[2]) goto code_r0x000180662850;
          lVar7 = *(longlong *)(*plVar6 + 0x10);
          free(*plVar6);
          *plVar6 = lVar7;
        } while (lVar7 != 0);
      }
code_r0x000180662862:
      __3_YAXPEAX_Z(plVar6[4]);
      __3_YAXPEAX_Z(plVar6);
    }
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x00018066288e:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_168);
  return;
}

