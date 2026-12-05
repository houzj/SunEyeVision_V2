
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1801a3d40(longlong *param_1,int param_2)

{
  int iVar1;
  int *piVar2;
  longlong lVar3;
  int *piVar4;
  undefined8 uVar5;
  void *pvVar6;
  int *piVar7;
  ulonglong uVar8;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  int local_84;
  int local_80 [2];
  undefined8 local_78;
  undefined1 local_70 [56];
  ulonglong local_38;
  
  local_78 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  iVar1 = (int)param_1[1];
  local_80[0] = iVar1 + param_2;
  if (*(int *)((longlong)param_1 + 0xc) < local_80[0]) {
    piVar2 = (int *)param_1[2];
    lVar3 = *param_1;
    local_84 = *(int *)((longlong)param_1 + 0xc) * 2;
    piVar7 = local_80;
    if (local_80[0] <= local_84) {
      piVar7 = &local_84;
    }
    piVar4 = &DAT_180210d18;
    if (4 < *piVar7) {
      piVar4 = piVar7;
    }
    iVar1 = *piVar4;
    uVar8 = (ulonglong)iVar1;
    if (0x1ffffffffffffffe < uVar8) {
      local_88[0] = 0;
      uVar5 = FUN_180193b80(local_70,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\repeated_field.cc"
                            ,0x3b);
      local_84 = 1;
      uVar5 = FUN_180193d70(uVar5,
                            "CHECK failed: (new_size) <= ((std::numeric_limits<size_t>::max() - kRepHeaderSize) / sizeof(old_rep->elements[0])): "
                           );
      uVar5 = FUN_180193d70(uVar5,"Requested size is too large to fit into size_t.");
      FUN_180193ca0(local_88,uVar5);
      FUN_180193c40(local_70);
    }
    if (lVar3 == 0) {
      pvVar6 = operator_new(uVar8 * 8 + 8);
    }
    else {
      pvVar6 = (void *)FUN_18000f3a0(lVar3,uVar8 * 8 + 8);
    }
    param_1[2] = (longlong)pvVar6;
    *(int *)((longlong)param_1 + 0xc) = iVar1;
    if ((piVar2 == (int *)0x0) || (*piVar2 < 1)) {
      *(undefined4 *)param_1[2] = 0;
    }
    else {
      memcpy((void *)(param_1[2] + 8),piVar2 + 2,(longlong)*piVar2 << 3);
      *(int *)param_1[2] = *piVar2;
    }
    if (lVar3 == 0) {
      operator_delete__(piVar2);
    }
    iVar1 = (int)param_1[1];
  }
  return param_1[2] + (longlong)iVar1 * 8 + 8;
}

