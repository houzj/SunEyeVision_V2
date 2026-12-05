
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016b6d0(int *param_1,int param_2)

{
  int iVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  int *piVar4;
  undefined8 uVar5;
  longlong *plVar6;
  int *piVar7;
  undefined8 *puVar8;
  longlong lVar9;
  ulonglong uVar10;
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
  lVar9 = 0;
  if (param_1[1] < param_2) {
    plVar2 = *(longlong **)(param_1 + 2);
    if (plVar2 != (longlong *)0x0) {
      lVar9 = *plVar2;
    }
    local_84 = param_1[1] * 2;
    piVar7 = local_80;
    if (param_2 <= local_84) {
      piVar7 = &local_84;
    }
    piVar4 = &DAT_1802084d0;
    if (4 < *piVar7) {
      piVar4 = piVar7;
    }
    iVar1 = *piVar4;
    uVar10 = (ulonglong)iVar1;
    if (0x1ffffffffffffffe < uVar10) {
      local_88[0] = 0;
      uVar5 = FUN_180193b80(local_70,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/repeated_field.h",
                            0x4f2);
      local_84 = 1;
      uVar5 = FUN_180193d70(uVar5,
                            "CHECK failed: (static_cast<size_t>(new_size)) <= ((std::numeric_limits<size_t>::max() - kRepHeaderSize) / sizeof(Element)): "
                           );
      uVar5 = FUN_180193d70(uVar5,"Requested size is too large to fit into size_t.");
      FUN_180193ca0(local_88,uVar5);
      FUN_180193c40(local_70);
    }
    if (lVar9 == 0) {
      plVar6 = operator_new(uVar10 * 8 + 8);
    }
    else {
      plVar6 = (longlong *)FUN_18000f3a0(lVar9,uVar10 * 8 + 8);
    }
    *(longlong **)(param_1 + 2) = plVar6;
    *plVar6 = lVar9;
    param_1[1] = iVar1;
    puVar3 = *(undefined8 **)(param_1 + 2);
    puVar8 = puVar3 + uVar10 + 1;
    while (puVar3 = puVar3 + 1, puVar3 < puVar8) {
      if (puVar3 != (undefined8 *)0x0) {
        *puVar3 = 0;
      }
    }
    if (0 < *param_1) {
      memmove((void *)(*(longlong *)(param_1 + 2) + 8),plVar2 + 1,(longlong)*param_1 << 3);
    }
    if ((plVar2 != (longlong *)0x0) && (*plVar2 == 0)) {
      operator_delete__(plVar2);
    }
  }
  return;
}

