
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1801da240(longlong param_1,longlong param_2,longlong *param_3)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined1 auStack_98 [32];
  undefined1 local_78 [4];
  undefined4 local_74;
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_74 = 0;
  plVar4 = (longlong *)FUN_1801db540();
  lVar2 = *plVar4;
  piVar3 = *(int **)(lVar2 + 0x10);
  if (piVar3 != (int *)0x0) {
    iVar1 = *(int *)(lVar2 + 8);
    if (iVar1 < *piVar3) {
      lVar7 = *(longlong *)(piVar3 + (longlong)iVar1 * 2 + 2);
      *(int *)(lVar2 + 8) = iVar1 + 1;
      if (lVar7 != 0) {
        return lVar7;
      }
    }
  }
  if (*(int *)(*plVar4 + 8) == 0) {
    plVar5 = (longlong *)(**(code **)(*param_3 + 8))(param_3,*(undefined8 *)(param_2 + 0x68));
    if (plVar5 == (longlong *)0x0) {
      local_78[0] = 0;
      uVar6 = FUN_180193b80(local_68,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set_heavy.cc"
                            ,0x109);
      local_74 = 1;
      uVar6 = FUN_180193d70(uVar6,"CHECK failed: prototype != NULL: ");
      FUN_180193ca0(local_78,uVar6);
      FUN_180193c40(local_68);
    }
  }
  else {
    plVar5 = *(longlong **)(*(longlong *)(*plVar4 + 0x10) + 8);
  }
  lVar7 = (**(code **)(*plVar5 + 0x10))(plVar5,*(undefined8 *)(param_1 + 0x10));
  lVar2 = *plVar4;
  piVar3 = *(int **)(lVar2 + 0x10);
  if (piVar3 != (int *)0x0) {
    iVar1 = *piVar3;
    if (iVar1 < *(int *)(lVar2 + 0xc)) {
      if (*(int *)(lVar2 + 8) < iVar1) {
        *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar3 + (longlong)*(int *)(lVar2 + 8) * 2 + 2);
      }
      *(longlong *)(piVar3 + (longlong)*(int *)(lVar2 + 8) * 2 + 2) = lVar7;
      *(int *)(lVar2 + 8) = *(int *)(lVar2 + 8) + 1;
      **(int **)(lVar2 + 0x10) = **(int **)(lVar2 + 0x10) + 1;
      return lVar7;
    }
  }
  FUN_1801687d0(lVar2,lVar7);
  return lVar7;
}

