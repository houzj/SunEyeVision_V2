
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801aade0(longlong *param_1,undefined8 param_2,ulonglong *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  void **ppvVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 *puVar7;
  bool bVar8;
  undefined1 auStack_148 [32];
  undefined4 local_128;
  undefined8 local_120;
  int local_118;
  int iStack_114;
  int iStack_110;
  int iStack_10c;
  int local_108;
  int iStack_104;
  int iStack_100;
  int iStack_fc;
  int local_f8;
  int iStack_f4;
  int iStack_f0;
  int iStack_ec;
  undefined4 local_e8 [2];
  undefined8 local_e0;
  undefined8 uStack_d8;
  undefined8 local_d0;
  undefined8 uStack_c8;
  undefined8 local_c0;
  int local_b8 [2];
  void *local_b0;
  void *local_90;
  undefined1 local_88 [16];
  void *local_78;
  undefined8 uStack_70;
  undefined8 local_68;
  ulonglong uStack_60;
  undefined8 local_58;
  undefined8 uStack_50;
  ulonglong local_48;
  
  local_120 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  puVar7 = (undefined8 *)0x0;
  local_128 = 0;
  lVar2 = (**(code **)(*param_1 + 0x80))();
  FUN_1801ae370(lVar2,local_b8,param_2);
  if (*(char *)(lVar2 + 0xc) == '\0') {
    local_78 = (void *)0x0;
    uStack_60 = 0;
    local_e8[0] = 2;
    local_e0 = 0;
    uStack_d8 = uStack_70;
    local_d0 = local_68;
    uStack_c8 = 0;
    local_c0 = 0;
    ppvVar3 = (void **)local_e8;
  }
  else {
    local_78 = (void *)CONCAT44(local_78._4_4_,1);
    uStack_70 = 0;
    local_58 = 0;
    uStack_50 = **(undefined8 **)(lVar2 + 0x10);
    ppvVar3 = &local_78;
  }
  local_118 = *(int *)ppvVar3;
  iStack_114 = *(int *)((longlong)ppvVar3 + 4);
  iStack_110 = *(int *)(ppvVar3 + 1);
  iStack_10c = *(int *)((longlong)ppvVar3 + 0xc);
  local_108 = *(int *)(ppvVar3 + 2);
  iStack_104 = *(int *)((longlong)ppvVar3 + 0x14);
  iStack_100 = *(int *)(ppvVar3 + 3);
  iStack_fc = *(int *)((longlong)ppvVar3 + 0x1c);
  local_f8 = *(int *)(ppvVar3 + 4);
  iStack_f4 = *(int *)((longlong)ppvVar3 + 0x24);
  iStack_f0 = *(int *)(ppvVar3 + 5);
  iStack_ec = *(int *)((longlong)ppvVar3 + 0x2c);
  if (local_b8[0] != local_118) {
LAB_1801ab058:
    if (local_b8[0] == 1) {
      lVar2 = *(longlong *)((longlong)local_90 + 0x20);
    }
    else {
      lVar2 = *(longlong *)((longlong)local_b0 + 0x10);
    }
    *(undefined4 *)(param_3 + 1) = *(undefined4 *)(lVar2 + 0x18);
    uVar1 = *(ulonglong *)(lVar2 + 0x10);
    *param_3 = uVar1;
    return uVar1 & 0xffffffffffffff00;
  }
  if (local_b8[0] != 0) {
    if (local_b8[0] == 1) {
      bVar8 = local_90 == ppvVar3[5];
    }
    else {
      bVar8 = local_b0 == ppvVar3[1];
    }
    if (!bVar8) goto LAB_1801ab058;
  }
  if (*(char *)(lVar2 + 0xc) == '\0') {
    plVar4 = (longlong *)FUN_1801a88c0(*(undefined8 *)(lVar2 + 0x10),param_2);
  }
  else {
    plVar4 = (longlong *)FUN_1801a87f0();
  }
  if (*plVar4 == 0) {
    lVar2 = FUN_1801a9170(lVar2,param_2);
    *plVar4 = lVar2;
  }
  lVar2 = *plVar4;
  uStack_60 = 0xf;
  local_68 = 0;
  local_78 = (void *)((ulonglong)local_78 & 0xffffffffffffff00);
  FUN_180006300(&local_78,"value",5);
  puVar5 = (undefined8 *)
           (**(code **)(*(longlong *)param_1[10] + 0xb0))((longlong *)param_1[10],local_88);
  lVar6 = FUN_1801837b0(*puVar5,&local_78);
  if (0xf < uStack_60) {
    operator_delete(local_78);
  }
  uStack_60 = 0xf;
  local_68 = 0;
  local_78 = (void *)((ulonglong)local_78 & 0xffffffffffffff00);
  *(undefined4 *)(lVar2 + 0x18) =
       *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar6 + 0x3c) * 4);
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar6 + 0x3c) * 4)) {
  case 1:
  case 3:
  case 6:
  case 8:
    puVar5 = operator_new(4);
    if (puVar5 != (undefined8 *)0x0) {
      *(undefined4 *)puVar5 = 0;
      puVar7 = puVar5;
    }
    break;
  case 2:
  case 4:
  case 5:
    puVar5 = operator_new(8);
    if (puVar5 != (undefined8 *)0x0) {
      *puVar5 = 0;
      puVar7 = puVar5;
    }
    break;
  case 7:
    puVar5 = operator_new(1);
    if (puVar5 != (undefined8 *)0x0) {
      *(undefined1 *)puVar5 = 0;
      puVar7 = puVar5;
    }
    break;
  case 9:
    puVar5 = operator_new(0x20);
    if (puVar5 != (undefined8 *)0x0) {
      puVar5[3] = 0xf;
      puVar5[2] = 0;
      *(undefined1 *)puVar5 = 0;
      puVar7 = puVar5;
    }
    break;
  case 10:
    plVar4 = (longlong *)(**(code **)(*(longlong *)param_1[10] + 0xa8))();
    plVar4 = (longlong *)(**(code **)(*plVar4 + 0xd0))(plVar4,param_1[10],lVar6,0);
    puVar7 = (undefined8 *)(**(code **)(*plVar4 + 0x18))(plVar4);
    break;
  default:
    goto switchD_1801aafb2_default;
  }
  *(undefined8 **)(lVar2 + 0x10) = puVar7;
switchD_1801aafb2_default:
  *(undefined4 *)(param_3 + 1) = *(undefined4 *)(lVar2 + 0x18);
  uVar1 = *(ulonglong *)(lVar2 + 0x10);
  *param_3 = uVar1;
  return CONCAT71((int7)(uVar1 >> 8),1);
}

