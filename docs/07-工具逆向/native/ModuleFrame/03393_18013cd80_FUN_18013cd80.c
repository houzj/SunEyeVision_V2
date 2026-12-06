
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18013cd80(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  int *piVar4;
  ulonglong *puVar5;
  ulonglong uVar6;
  char *pcVar7;
  ulonglong uVar8;
  longlong *plVar9;
  undefined1 auStack_158 [32];
  ulonglong *local_138;
  undefined8 *local_130;
  undefined8 *local_128;
  undefined8 local_118;
  void *local_110;
  void *local_108;
  undefined8 uStack_100;
  undefined8 local_f8;
  undefined8 local_f0;
  undefined4 local_e8;
  undefined8 local_e0;
  undefined4 local_d8;
  undefined8 local_c8;
  undefined1 local_c0 [16];
  undefined8 *local_b0;
  ulonglong local_a8;
  ulonglong uStack_a0;
  longlong *local_98;
  longlong *plStack_90;
  undefined8 local_88;
  void *pvStack_80;
  void *local_78;
  ulonglong *puStack_70;
  undefined8 local_68;
  undefined8 local_60;
  int local_58;
  int iStack_54;
  undefined8 uStack_50;
  ulonglong local_48;
  
  local_c8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  plVar9 = (longlong *)0xffffffffffffffff;
  local_b0 = param_1;
  if (param_2 != param_1) {
    FUN_180006470(param_2,param_1,0,0xffffffffffffffff);
  }
  FUN_180006300(param_3,&DAT_18021cf35,0);
  local_a8 = 0;
  uStack_a0 = 0;
  local_98 = (longlong *)0x0;
  plStack_90 = (longlong *)0x0;
  local_88 = 0;
  pvStack_80 = (void *)0x0;
  local_78 = (void *)0x0;
  puStack_70 = (ulonglong *)0x0;
  local_68 = 0;
  local_60 = 0x400;
  local_58 = 0;
  uStack_50 = 0;
  plVar3 = operator_new(0x28);
  local_98 = (longlong *)0x0;
  if (plVar3 != (longlong *)0x0) {
    *plVar3 = 0;
    plVar3[1] = 0x10000;
    plVar3[2] = 0;
    plVar3[3] = 0;
    plVar3[4] = 0;
    local_98 = plVar3;
  }
  local_130 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    local_130 = (undefined8 *)*param_1;
  }
  local_118 = local_88;
  local_110 = (void *)0x0;
  local_108 = (void *)0x0;
  uStack_100 = 0;
  local_f8 = 0;
  local_f0 = 0x100;
  local_e8 = 0;
  local_e0 = 0;
  local_d8 = 2;
  local_138 = &local_a8;
  local_128 = local_130;
  plStack_90 = local_98;
  piVar4 = (int *)FUN_180075290(&local_118,local_c0,&local_130,&local_a8);
  local_58 = *piVar4;
  iStack_54 = piVar4[1];
  uStack_50 = *(undefined8 *)(piVar4 + 2);
  puVar5 = puStack_70;
  if ((local_58 == 0) && (puVar5 = puStack_70 + -2, &local_a8 != puVar5)) {
    local_a8 = *puVar5;
    uStack_a0 = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar5;
  FUN_180074f60(&local_a8);
  free(local_108);
  operator_delete(local_110);
  uVar8 = local_a8 & 0xffffffff;
  uVar6 = uStack_a0 & 0xffffffffffff;
  plVar3 = (longlong *)FUN_18006f2d0(&local_a8,&local_138,"attachmentDir");
  if (*plVar3 != uVar8 * 0x20 + uVar6) {
    pcVar7 = (char *)FUN_180071770(&local_a8,"attachmentDir");
    if ((*(ushort *)(pcVar7 + 0xe) & 0x1000) == 0) {
      pcVar7 = (char *)(*(ulonglong *)(pcVar7 + 8) & 0xffffffffffff);
    }
    cVar1 = *pcVar7;
    plVar3 = (longlong *)0x0;
    while (cVar1 != '\0') {
      plVar9 = (longlong *)((longlong)plVar9 + 1);
      plVar3 = plVar9;
      cVar1 = pcVar7[(longlong)plVar9];
    }
    FUN_180006300(param_3,pcVar7,plVar3);
  }
  plVar9 = plStack_90;
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
LAB_18013cfc0:
      lVar2 = *plVar9;
      if ((lVar2 != 0) && (lVar2 == plVar9[2])) {
        *(undefined8 *)(lVar2 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar9 == plVar9[2]) goto LAB_18013cfc0;
        lVar2 = *(longlong *)(*plVar9 + 0x10);
        free((void *)*plVar9);
        *plVar9 = lVar2;
      } while (lVar2 != 0);
    }
    operator_delete((void *)plVar9[4]);
    operator_delete(plVar9);
  }
  free(local_78);
  operator_delete(pvStack_80);
  if (0xf < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  return;
}

