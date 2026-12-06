
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000efb0(int *param_1,int param_2)

{
  undefined8 *puVar1;
  int iVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  int *piVar5;
  undefined8 uVar6;
  longlong *plVar7;
  int *piVar8;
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
    plVar3 = *(longlong **)(param_1 + 2);
    if (plVar3 != (longlong *)0x0) {
      lVar9 = *plVar3;
    }
    local_84 = param_1[1] * 2;
    piVar8 = local_80;
    if (param_2 <= local_84) {
      piVar8 = &local_84;
    }
    piVar5 = &DAT_18021a9a4;
    if (4 < *piVar8) {
      piVar5 = piVar8;
    }
    iVar2 = *piVar5;
    uVar10 = (ulonglong)iVar2;
    if (0x1ffffffffffffffe < uVar10) {
      local_88[0] = 0;
      uVar6 = FUN_180193b80(local_70,3,
                            "D:\\Code\\vm441weihu\\Framework\\public\\include\\AlgorithmPlatformProto\\google/protobuf/repeated_field.h"
                            ,0x4f5);
      local_84 = 1;
      uVar6 = FUN_180193d70(uVar6,
                            "CHECK failed: (static_cast<size_t>(new_size)) <= ((std::numeric_limits<size_t>::max() - kRepHeaderSize) / sizeof(Element)): "
                           );
      uVar6 = FUN_180193d70(uVar6,"Requested size is too large to fit into size_t.");
      FUN_180193ca0(local_88,uVar6);
      FUN_180193c40(local_70);
    }
    if (lVar9 == 0) {
      plVar7 = operator_new(uVar10 * 8 + 8);
    }
    else {
      plVar7 = (longlong *)FUN_18000f3a0(lVar9,uVar10 * 8 + 8);
    }
    *(longlong **)(param_1 + 2) = plVar7;
    *plVar7 = lVar9;
    param_1[1] = iVar2;
    puVar4 = *(undefined8 **)(param_1 + 2);
    puVar1 = puVar4 + uVar10 + 1;
    while (puVar4 = puVar4 + 1, puVar4 < puVar1) {
      if (puVar4 != (undefined8 *)0x0) {
        *puVar4 = 0;
      }
    }
    if (0 < *param_1) {
      memcpy((void *)(*(longlong *)(param_1 + 2) + 8),plVar3 + 1,(longlong)*param_1 << 3);
    }
    if ((plVar3 != (longlong *)0x0) && (*plVar3 == 0)) {
      operator_delete__(plVar3);
    }
  }
  return;
}

