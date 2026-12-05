
undefined8 FUN_1800f0090(longlong param_1,undefined4 param_2,int param_3)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  code *pcVar4;
  int iVar5;
  int iVar6;
  int *piVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *local_res8;
  undefined4 local_res10 [2];
  int local_res18 [2];
  longlong local_res20;
  longlong **pplVar12;
  longlong *local_40 [4];
  
  local_res18[0] = param_3;
  piVar7 = local_res18;
  if (param_3 <= DAT_1802a6688) {
    piVar7 = &DAT_1802a6688;
  }
  iVar6 = *piVar7;
  local_res10[0] = param_2;
  piVar7 = (int *)FUN_1800f0e80(param_1 + 0x148,local_res10);
  *piVar7 = iVar6;
  lVar1 = param_1 + 400;
  local_res20 = lVar1;
  iVar5 = _Mtx_lock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  plVar11 = (longlong *)(param_1 + 0x108);
  plVar2 = (longlong *)*plVar11;
  FUN_18009ac40(plVar11,&local_res8,local_res10);
  if (local_res8 != plVar2) {
    FUN_18009ac40(plVar11,&local_res8,local_res10);
    plVar10 = local_res8;
    if (local_res8 == plVar2) {
      local_res8 = (longlong *)local_res10;
      lVar3 = *plVar2;
      pplVar12 = &local_res8;
      lVar8 = FUN_1800f3980();
      if (*(longlong *)(param_1 + 0x110) == 0x555555555555554) {
        std::_Xlength_error("list<T> too long");
        pcVar4 = (code *)swi(3);
        uVar9 = (*pcVar4)();
        return uVar9;
      }
      *(longlong *)(param_1 + 0x110) = *(longlong *)(param_1 + 0x110) + 1;
      *(longlong *)(lVar3 + 8) = lVar8;
      **(longlong **)(lVar8 + 8) = lVar8;
      FUN_1800f1fa0(plVar11,local_40,*(longlong *)*plVar11 + 0x10,*(longlong *)*plVar11,pplVar12);
      plVar10 = local_40[0];
    }
    *(int *)(plVar10 + 3) = iVar6;
  }
  iVar6 = _Mtx_unlock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  return 0;
}

