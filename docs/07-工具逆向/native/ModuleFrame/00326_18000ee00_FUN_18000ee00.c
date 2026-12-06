
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000ee00(int *param_1,int param_2)

{
  __uint64 _Var1;
  int iVar2;
  longlong *plVar3;
  int *piVar4;
  undefined8 uVar5;
  longlong *plVar6;
  undefined4 *puVar7;
  int *piVar8;
  longlong lVar9;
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
    plVar3 = *(longlong **)(param_1 + 2);
    lVar9 = 0;
    if (plVar3 != (longlong *)0x0) {
      lVar9 = *plVar3;
    }
    local_84 = param_1[1] * 2;
    piVar8 = local_80;
    if (param_2 <= local_84) {
      piVar8 = &local_84;
    }
    piVar4 = &DAT_18021a9a4;
    if (4 < *piVar8) {
      piVar4 = piVar8;
    }
    iVar2 = *piVar4;
    if (0x3ffffffffffffffd < (ulonglong)(longlong)iVar2) {
      local_88[0] = 0;
      uVar5 = FUN_180193b80(local_70,3,
                            "D:\\Code\\vm441weihu\\Framework\\public\\include\\AlgorithmPlatformProto\\google/protobuf/repeated_field.h"
                            ,0x4f5);
      local_84 = 1;
      uVar5 = FUN_180193d70(uVar5,
                            "CHECK failed: (static_cast<size_t>(new_size)) <= ((std::numeric_limits<size_t>::max() - kRepHeaderSize) / sizeof(Element)): "
                           );
      uVar5 = FUN_180193d70(uVar5,"Requested size is too large to fit into size_t.");
      FUN_180193ca0(local_88,uVar5);
      FUN_180193c40(local_70);
    }
    _Var1 = (longlong)iVar2 * 4 + 8;
    if (lVar9 == 0) {
      plVar6 = operator_new(_Var1);
    }
    else {
      plVar6 = (longlong *)FUN_18000f3a0(lVar9,_Var1);
    }
    *(longlong **)(param_1 + 2) = plVar6;
    *plVar6 = lVar9;
    param_1[1] = iVar2;
    lVar9 = *(longlong *)(param_1 + 2);
    for (puVar7 = (undefined4 *)(lVar9 + 8); puVar7 < (undefined4 *)(_Var1 + lVar9);
        puVar7 = puVar7 + 1) {
      if (puVar7 != (undefined4 *)0x0) {
        *puVar7 = 0;
      }
    }
    if (0 < *param_1) {
      memcpy((void *)(*(longlong *)(param_1 + 2) + 8),plVar3 + 1,(longlong)*param_1 << 2);
    }
    if ((plVar3 != (longlong *)0x0) && (*plVar3 == 0)) {
      operator_delete__(plVar3);
    }
  }
  return;
}

