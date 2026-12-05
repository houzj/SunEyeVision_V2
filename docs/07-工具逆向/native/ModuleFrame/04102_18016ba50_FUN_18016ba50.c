
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016ba50(int *param_1,int param_2)

{
  int iVar1;
  longlong *plVar2;
  int *piVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  int *piVar7;
  longlong lVar8;
  ulonglong uVar9;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  int local_84;
  int local_80 [2];
  undefined8 local_78;
  undefined1 local_70 [56];
  ulonglong local_38;
  
  local_78 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_80[0] = param_2;
  if (param_1[1] < param_2) {
    plVar2 = *(longlong **)(param_1 + 2);
    lVar8 = 0;
    if (plVar2 != (longlong *)0x0) {
      lVar8 = *plVar2;
    }
    local_84 = param_1[1] * 2;
    piVar7 = local_80;
    if (param_2 <= local_84) {
      piVar7 = &local_84;
    }
    piVar3 = &DAT_1802084d0;
    if (4 < *piVar7) {
      piVar3 = piVar7;
    }
    iVar1 = *piVar3;
    uVar9 = (ulonglong)iVar1;
    if (0xfffffffffffffff7 < uVar9) {
      local_88[0] = 0;
      uVar4 = FUN_180193b80(local_70,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/repeated_field.h",
                            0x4f2);
      local_84 = 1;
      uVar4 = FUN_180193d70(uVar4,
                            "CHECK failed: (static_cast<size_t>(new_size)) <= ((std::numeric_limits<size_t>::max() - kRepHeaderSize) / sizeof(Element)): "
                           );
      uVar4 = FUN_180193d70(uVar4,"Requested size is too large to fit into size_t.");
      FUN_180193ca0(local_88,uVar4);
      FUN_180193c40(local_70);
    }
    if (lVar8 == 0) {
      plVar5 = operator_new(uVar9 + 8);
    }
    else {
      plVar5 = (longlong *)FUN_18000f3a0(lVar8,uVar9 + 8);
    }
    *(longlong **)(param_1 + 2) = plVar5;
    *plVar5 = lVar8;
    param_1[1] = iVar1;
    lVar8 = *(longlong *)(param_1 + 2);
    for (puVar6 = (undefined1 *)(lVar8 + 8); puVar6 < (undefined1 *)(lVar8 + 8 + uVar9);
        puVar6 = puVar6 + 1) {
      if (puVar6 != (undefined1 *)0x0) {
        *puVar6 = 0;
      }
    }
    if (0 < *param_1) {
      memcpy((void *)(*(longlong *)(param_1 + 2) + 8),plVar2 + 1,(longlong)*param_1);
    }
    if ((plVar2 != (longlong *)0x0) && (*plVar2 == 0)) {
      operator_delete__(plVar2);
    }
  }
  return;
}

